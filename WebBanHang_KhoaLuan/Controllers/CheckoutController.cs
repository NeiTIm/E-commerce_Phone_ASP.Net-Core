using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Repository;
using WebBanHang_KhoaLuan.Service.Emails;
using Microsoft.EntityFrameworkCore;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly UserManager<AppUserModel> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly AppDbContext _dataContext;
        private readonly IEmailSender _emailSender;

        public CheckoutController(AppDbContext dataContext, UserManager<AppUserModel> userManager,
            IWebHostEnvironment webHostEnvironment, IEmailSender emailSender)
        {
            _dataContext = dataContext;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
            _emailSender = emailSender;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(string OrderId, string phoneNumber, string address)
        {
            // Xử lý thông tin cơ bản
            var userInfo = await ProcessUserInput(phoneNumber, address);
            if (userInfo.UserEmail == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Tạo mã đơn hàng
            string orderCode = GenerateOrderCode();

            // Lấy và xử lý giỏ hàng
            var cartItems = GetCartItems();
            if (!cartItems.Any())
            {
                TempData["error"] = "Giỏ hàng trống.";
                return RedirectToAction("Index");
            }

            // Tính toán tổng tiền
            var orderTotals = CalculateOrderTotals(cartItems);

            // Tạo và lưu đơn hàng
            var orderItem = CreateOrderModel(orderCode, userInfo, orderTotals, OrderId);
            await SaveOrder(orderItem);
            // Cập nhật lượt quay cho người dùng
            await UpdateUserSpinTickets(userInfo.User);

            // Xử lý chi tiết đơn hàng và bảo hành
            await ProcessOrderDetails(orderItem, cartItems, userInfo.User);

            // Xóa giỏ hàng và gửi email xác nhận
            ClearCart();
            await SendConfirmationEmail(orderItem, userInfo, cartItems);

            TempData["success"] = "Đơn hàng đã được tạo, vui lòng chờ duyệt đơn hàng";
            return RedirectToAction("History", "Account");
        }

        private async Task<(string UserEmail, string UserName, AppUserModel User)> ProcessUserInput(string phoneNumber, string address)
        {
            if (string.IsNullOrEmpty(phoneNumber)) phoneNumber = "Chưa cung cấp";
            if (string.IsNullOrEmpty(address)) address = "Chưa cung cấp";

            HttpContext.Session.SetString("PhoneNumber", phoneNumber);
            address = Request.Form["address"];

            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            var userName = User.FindFirstValue(ClaimTypes.Name);

            var user = await _userManager.FindByEmailAsync(userEmail ?? "");
            if (user != null)
            {
                phoneNumber = user.PhoneNumber ?? phoneNumber;
                //address = user.Address ?? address; // Bỏ ghi chú nếu muốn sử dụng địa chỉ của người dùng
            }

            return (userEmail, userName, user);
        }

        private string GenerateOrderCode()
        {
            var lastOrder = _dataContext.Orders.OrderByDescending(o => o.OrderCode).FirstOrDefault();
            return lastOrder == null ? "DH0001" : $"DH{(int.Parse(lastOrder.OrderCode.Substring(2)) + 1).ToString("D4")}";
        }

        private List<CartItemModel> GetCartItems()
        {
            return HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
        }

        private (decimal TotalAmount, decimal TotalDiscount, decimal ShippingCost) CalculateOrderTotals(List<CartItemModel> cartItems)
        {
            decimal totalAmount = 0;
            decimal totalDiscount = 0;
            foreach (var item in cartItems)
            {
                decimal itemTotalPrice = item.Price * item.Quantity;
                decimal itemDiscount = item.Discount > 0 ? item.Discount : 0;

                totalAmount += itemTotalPrice;
                totalDiscount += itemDiscount;
            }

            decimal shippingCost = 0; // Giả sử không có phí vận chuyển, có thể điều chỉnh logic
            totalAmount = totalAmount - totalDiscount + shippingCost;

            return (totalAmount, totalDiscount, shippingCost);
        }

        private OrderModel CreateOrderModel(string orderCode, (string UserEmail, string UserName, AppUserModel User) userInfo,
             (decimal TotalAmount, decimal TotalDiscount, decimal ShippingCost) totals, string orderId)
        {
            return new OrderModel
            {
                OrderCode = orderCode,
                VoucherCode = Request.Cookies["VoucherCode"],
                UserName = userInfo.UserName,
                UserEmail = userInfo.UserEmail,
                PhoneNumber = userInfo.User?.PhoneNumber ?? "Chưa cung cấp",
                Address = Request.Form["address"].ToString() ?? "Chưa cung cấp",
                PaymentMethod = string.IsNullOrEmpty(orderId) ? "COD" : orderId,
                Status = 1,
                CreatedDate = DateTime.Now,
                TotalAmount = totals.TotalAmount,
                ShippingCost = totals.ShippingCost,
                StatusDescription = "Đang chờ duyệt",
                EstimatedDeliveryDate = DateTime.Now.AddDays(3),
                DiscountAmount = totals.TotalDiscount
            };
        }

        private async Task SaveOrder(OrderModel orderItem)
        {
            _dataContext.Add(orderItem);
            await _dataContext.SaveChangesAsync();
        }

        private async Task UpdateUserSpinTickets(AppUserModel user)
        {
            var spinTicket = await _dataContext.UserSpinTickets.FirstOrDefaultAsync(u => u.UserID == user.Id);
            if (spinTicket != null)
            {
                spinTicket.Tickets += 3;
                _dataContext.UserSpinTickets.Update(spinTicket);
            }
            else
            {
                spinTicket = new UserSpinTicketModel
                {
                    UserID = user.Id,
                    Tickets = 3,
                    LastLoginDate = DateTime.Now
                };
                await _dataContext.UserSpinTickets.AddAsync(spinTicket);
            }
            await _dataContext.SaveChangesAsync();
        }

        private async Task ProcessOrderDetails(OrderModel orderItem, List<CartItemModel> cartItems, AppUserModel user)
        {
            foreach (var cart in cartItems)
            {
                int? variantId = cart.VariantId > 0 ? cart.VariantId : null;

                if (variantId.HasValue)
                {
                    var variant = await _dataContext.ProductVariants
                                                    .Include(v => v.Product)
                                                    .FirstOrDefaultAsync(v => v.VariantID == variantId.Value);

                    if (variant == null)
                    {
                        throw new Exception($"Biến thể sản phẩm với ID = {variantId.Value} không tồn tại.");
                    }

                    var orderDetail = new OrderDetailModel
                    {
                        OrderCode = orderItem.OrderCode,
                        ProductId = variant.ProductID,
                        ProductVariantId = variant.VariantID,
                        Price = variant.VariantPrice,
                        Quantity = cart.Quantity,
                        Discount = cart.Discount > 0 ? cart.Discount : null,
                        UserId = user.Id
                    };

                    if (variant.StockQuantity.HasValue)
                    {
                        variant.StockQuantity -= cart.Quantity;
                    }

                    _dataContext.Update(variant);
                    _dataContext.Add(orderDetail);
                    await _dataContext.SaveChangesAsync();

                    var warranty = new WarrantyModel
                    {
                        UserID = user.Id,
                        OrderDetailID = orderDetail.OrderDetailId,
                        ProductID = variant.ProductID,
                        ProductVariantID = variant.VariantID,
                        WarrantyStartDate = orderItem.CreatedDate,
                        WarrantyEndDate = orderItem.CreatedDate.AddMonths(variant.Product.WarrantyPeriod ?? 12),
                        WarrantyStatus = 0,
                        CreatedDate = DateTime.Now,
                        UpdatedDate = DateTime.Now
                    };

                    _dataContext.Add(warranty);
                }
                else
                {
                    var product = await _dataContext.Products
                                                    .FirstOrDefaultAsync(p => p.ProductID == cart.ProductId);

                    if (product == null)
                    {
                        throw new Exception($"Sản phẩm với ID = {cart.ProductId} không tồn tại.");
                    }

                    var orderDetail = new OrderDetailModel
                    {
                        OrderCode = orderItem.OrderCode,
                        ProductId = product.ProductID,
                        ProductVariantId = null,
                        Price = cart.Price,
                        Quantity = cart.Quantity,
                        Discount = cart.Discount > 0 ? cart.Discount : null,
                        UserId = user.Id
                    };

                    product.Quantity -= cart.Quantity;
                    product.SoldQuantity += cart.Quantity;

                    _dataContext.Update(product);
                    _dataContext.Add(orderDetail);
                    await _dataContext.SaveChangesAsync();

                    var warranty = new WarrantyModel
                    {
                        UserID = user.Id,
                        OrderDetailID = orderDetail.OrderDetailId,
                        ProductID = product.ProductID,
                        ProductVariantID = null,
                        WarrantyStartDate = orderItem.CreatedDate,
                        WarrantyEndDate = orderItem.CreatedDate.AddMonths(product.WarrantyPeriod ?? 12),
                        WarrantyStatus = 0,
                        CreatedDate = DateTime.Now,
                        UpdatedDate = DateTime.Now
                    };

                    _dataContext.Add(warranty);
                }

                await _dataContext.SaveChangesAsync();
            }
        }

        private void ClearCart()
        {
            HttpContext.Session.Remove("Cart");
        }

        private async Task SendConfirmationEmail(OrderModel orderItem, (string UserEmail, string UserName, AppUserModel User) userInfo, List<CartItemModel> cartItems)
        {
            var templatePath = Path.Combine(_webHostEnvironment.ContentRootPath, "template", "FormMail.cshtml");
            var templateContent = await System.IO.File.ReadAllTextAsync(templatePath);

            templateContent = templateContent.Replace("{{UserName}}", userInfo.UserName)
                                             .Replace("{{OrderCode}}", orderItem.OrderCode)
                                             .Replace("{{TotalAmount}}", orderItem.TotalAmount.ToString("N0"))
                                             .Replace("{{PhoneNumber}}", orderItem.PhoneNumber)
                                             .Replace("{{Address}}", orderItem.Address);

            var cartItemsHtml = string.Join("", cartItems.Select(cart =>
                $"<tr><td>{cart.ProductName}</td><td>{cart.Quantity}</td><td>{cart.Price:N0} VND</td></tr>"));

            templateContent = templateContent.Replace("{{CartItems}}", cartItemsHtml);

            await _emailSender.SendEmailAsync(userInfo.UserEmail, "Đặt hàng thành công", templateContent);
        }
    }
}