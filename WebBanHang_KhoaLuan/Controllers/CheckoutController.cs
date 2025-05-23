using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Models.Repository;
using WebBanHang_KhoaLuan.Models.WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models;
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
        public CheckoutController(AppDbContext dataContext, UserManager<AppUserModel> userManager, IWebHostEnvironment webHostEnvironment, IEmailSender emailSender)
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
            // Kiểm tra nếu phoneNumber và address là null hoặc rỗng
            if (string.IsNullOrEmpty(phoneNumber))
            {
                phoneNumber = "Chưa cung cấp"; // Gán giá trị mặc định nếu không có
            }

            if (string.IsNullOrEmpty(address))
            {
                address = "Chưa cung cấp"; // Gán giá trị mặc định nếu không có
            }

            // Lưu phoneNumber  vào session
            HttpContext.Session.SetString("PhoneNumber", phoneNumber);

            // Lấy giá trị từ form, bao gồm địa chỉ (address)
            address = Request.Form["address"]; // Hoặc bạn có thể dùng model binding thay vì Request.Form
            var UserEmail = User.FindFirstValue(ClaimTypes.Email);
            var UserName = User.FindFirstValue(ClaimTypes.Name);

            if (UserEmail == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Lấy thông tin người dùng từ bảng AspNetUsers
            var user = await _userManager.FindByEmailAsync(UserEmail);  // Sử dụng _userManager để tìm người dùng theo email
            if (user != null)
            {
                phoneNumber = user.PhoneNumber ?? phoneNumber;  // Lấy số điện thoại từ AspNetUsers nếu có
                //address = user.Address ?? address;  // Lấy địa chỉ từ AspNetUsers nếu có
            }

            var lastOrder = _dataContext.Orders.OrderByDescending(o => o.OrderCode).FirstOrDefault();

            // Generate the order code based on the last order
            string orderCode;
            if (lastOrder == null)
            {
                orderCode = "DH0001"; // Start with DH0001 if no previous order exists
            }
            else
            {
                string lastOrderNumberString = lastOrder.OrderCode.Substring(2);
                if (int.TryParse(lastOrderNumberString, out int lastOrderNumber))
                {
                    orderCode = $"DH{(lastOrderNumber + 1).ToString("D4")}";
                }
                else
                {
                    orderCode = "DH0001";
                }
            }

            // Lấy giỏ hàng
            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            // Tính toán tổng tiền và giảm giá
            decimal totalAmount = 0;
            decimal totalDiscount = 0;
            foreach (var item in cartItems)
            {
                decimal itemTotalPrice = item.Price * item.Quantity;
                // If Discount is 0 or negative, set it to 0
                decimal itemDiscount = item.Discount > 0 ? item.Discount : 0;


                totalAmount += itemTotalPrice;
                totalDiscount += itemDiscount;
            }

            // Tính toán phí vận chuyển (ví dụ: phí vận chuyển cố định, hoặc tính theo khoảng cách)
            decimal shippingCost = 0; // Giả sử không có phí vận chuyển nếu không có logic cụ thể. Bạn có thể thay đổi nếu có.

            // Tính toán tổng tiền đơn hàng
            totalAmount = totalAmount - totalDiscount + shippingCost;

            // Tạo thông tin đơn hàng
            var orderItem = new OrderModel
            {
                OrderCode = orderCode,
                VoucherCode = Request.Cookies["VoucherCode"], // Mã giảm giá nếu có
                UserName = UserName,
                UserEmail = UserEmail,
                PhoneNumber = phoneNumber,
                Address = address,
                PaymentMethod = OrderId ?? "COD", // Nếu không có phương thức thanh toán thì mặc định là COD
                Status = 1,
                CreatedDate = DateTime.Now,
                TotalAmount = totalAmount,  // Tính tổng tiền
                ShippingCost = shippingCost,  // Tính phí vận chuyển
                StatusDescription = "Đang chờ duyệt", // Mô tả trạng thái
                EstimatedDeliveryDate = DateTime.Now.AddDays(3), // Dự kiến giao hàng sau 3 ngày
                DiscountAmount = totalDiscount, // Tổng giảm giá
            };

            // Add the order to the database
            _dataContext.Add(orderItem);
            await _dataContext.SaveChangesAsync();

            // --- Bổ sung: cộng 3 lượt quay cho user ---
            var spinTicket = await _dataContext.UserSpinTickets
                .FirstOrDefaultAsync(u => u.UserID == user.Id);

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
            // --- Hết bổ sung ---

            foreach (var cart in cartItems)
            {
                int? variantId = cart.VariantId > 0 ? cart.VariantId : null;

                if (variantId.HasValue)
                {
                    // Kiểm tra biến thể tồn tại
                    var variant = await _dataContext.ProductVariants
                                                    .Include(v => v.Product)
                                                    .FirstOrDefaultAsync(v => v.VariantID == variantId.Value);

                    if (variant == null)
                    {
                        return BadRequest($"Biến thể sản phẩm với ID = {variantId.Value} không tồn tại.");
                    }

                    var orderDetail = new OrderDetailModel
                    {
                        UserName = UserName,
                        UserEmail = UserEmail,
                        OrderCode = orderCode,
                        ProductId = variant.ProductID,
                        ProductVariantId = variant.VariantID,
                        Price = variant.VariantPrice,
                        Quantity = cart.Quantity,
                        PhoneNumber = phoneNumber,
                        Address = address,
                        ProductName = variant.Product?.Name,
                        VariantDescription = $"{variant.VariantName}: {variant.VariantValue}",
                        ProductImage = cart.Image,
                        ProductVariantImage = variant.ImageURL, // Hình ảnh của biến thể
                    };

                    // Cập nhật tồn kho biến thể nếu bạn có cơ chế riêng
                    if (variant.StockQuantity.HasValue)
                    {
                        variant.StockQuantity -= cart.Quantity;
                    }

                    _dataContext.Update(variant);
                    _dataContext.Add(orderDetail);
                }
                else
                {
                    // Là sản phẩm chính
                    var product = await _dataContext.Products
                                                    .FirstOrDefaultAsync(p => p.ProductID == cart.ProductId);

                    if (product == null)
                    {
                        return BadRequest($"Sản phẩm với ID = {cart.ProductId} không tồn tại.");
                    }

                    var orderDetail = new OrderDetailModel
                    {
                        UserName = UserName,
                        UserEmail = UserEmail,
                        OrderCode = orderCode,
                        ProductId = product.ProductID,
                        ProductVariantId = null,
                        Price = cart.Price,
                        Quantity = cart.Quantity,
                        PhoneNumber = phoneNumber,
                        Address = address,
                        ProductName = product.Name,
                        ProductImage = product.Image,
                       

                    };

                    product.Quantity -= cart.Quantity;
                    product.SoldQuantity += cart.Quantity;

                    _dataContext.Update(product);
                    _dataContext.Add(orderDetail);
                }

                await _dataContext.SaveChangesAsync();
            }





            // Clear the cart after the order is placed
            HttpContext.Session.Remove("Cart");

            // Send the confirmation email
            var templatePath = Path.Combine(_webHostEnvironment.ContentRootPath, "template", "FormMail.cshtml");
            var templateContent = await System.IO.File.ReadAllTextAsync(templatePath);

            // Replace placeholders with actual values
            templateContent = templateContent.Replace("{{UserName}}", UserName)
                                             .Replace("{{OrderCode}}", orderCode)

                                              .Replace("{{TotalAmount}}", totalAmount.ToString("N0"))
                                             .Replace("{{PhoneNumber}}", phoneNumber) // Thêm số điện thoại vào email
                                             .Replace("{{Address}}", address); // Thêm địa chỉ vào email

            // Generate cart items HTML for the email
            var cartItemsHtml = string.Join("", cartItems.Select(cart =>
                $"<tr><td>{cart.ProductName}</td><td>{cart.Quantity}</td><td>{cart.Price:N0} VND</td></tr>"));

            // Replace cart items placeholder with actual HTML rows
            templateContent = templateContent.Replace("{{CartItems}}", cartItemsHtml);

            // Send the email
            await _emailSender.SendEmailAsync(UserEmail, "Đặt hàng thành công", templateContent);

            TempData["success"] = "Đơn hàng đã được tạo, vui lòng chờ duyệt đơn hàng";
            return RedirectToAction("History", "Account");
        }
    }
}
