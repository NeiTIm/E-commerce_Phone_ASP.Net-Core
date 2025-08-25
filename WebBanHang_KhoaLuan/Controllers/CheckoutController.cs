using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Repository;
using WebBanHang_KhoaLuan.Service.Emails;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models.Reponsitory;
using WebBanHang_KhoaLuan.Service.VnPay;
using System.Net;
using WebBanHang_KhoaLuan.Service.Momo;
using WebBanHang_KhoaLuan.Models.Momo;
using WebBanHang_KhoaLuan.Migrations;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly UserManager<AppUserModel> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly AppDbContext _dataContext;
        private readonly IEmailSender _emailSender;
        private readonly IVnPayService _vnPayService;
        private readonly IMomoService _momoService;
        public CheckoutController(AppDbContext dataContext, UserManager<AppUserModel> userManager,
            IWebHostEnvironment webHostEnvironment, IEmailSender emailSender, IVnPayService vnPayService, IMomoService momoService)
        {
            _dataContext = dataContext;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
            _emailSender = emailSender;
            _vnPayService = vnPayService;
            _momoService = momoService;
        }

        // Action mới cho chuyển khoản ngân hàng
        [HttpPost]
        public async Task<IActionResult> BankTransferCheckout(string phoneNumber, string address, string fullAddress)
        {
            // Tạo OrderId mới
            // Tạo mã đơn hàng
            string orderCode = GenerateOrderCode();
            string orderId = orderCode;
            address = fullAddress;
            string paymentMethod = "Chuyển khoản";

            // Gọi hành động Checkout với phương thức "Chuyển khoản"
            return await Checkout(orderId, phoneNumber, address, paymentMethod);
        }

        public async Task<IActionResult> PaymentCallBack(MomoInfoModel model)
        {
            var response = _momoService.PaymentExecuteAsync(HttpContext.Request.Query);
            var requestQuery = HttpContext.Request.Query;

            if (requestQuery["resultCode"] == "0") // Kiểm tra thanh toán thành công
            {
                // Lưu thông tin thanh toán MoMo
                var newMomoInsert = new MomoInfoModel
                {
                    OrderId = requestQuery["orderId"],
                    FullName = User.FindFirstValue(ClaimTypes.Email),
                    Amount = double.Parse(requestQuery["amount"]),
                    OrderInfo = requestQuery["orderInfo"],
                    DatePaid = DateTime.Now
                };

                _dataContext.Add(newMomoInsert);
                await _dataContext.SaveChangesAsync();

                string orderId = requestQuery["orderId"];
                string extraDataEncoded = requestQuery["extraData"];
                string phoneNumber = null;
                string address = null;

                if (!string.IsNullOrEmpty(extraDataEncoded))
                {
                    var decoded = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(extraDataEncoded));
                    var extra = JsonConvert.DeserializeObject<dynamic>(decoded);
                    phoneNumber = extra.phone;
                    address = extra.address;
                }

                string paymentMethod = "Momo";
                return await Checkout(orderId, phoneNumber, address, paymentMethod);
            }
            else
            {
                TempData["error"] = "Giao dịch MoMo không thành công.";
                return RedirectToAction("Index", "Cart");
            }
        }

        [HttpGet]
        public async Task<IActionResult> PaymentCallbackVnpay()
        {
            var response = _vnPayService.PaymentExecute(Request.Query);

            if (response.VnPayResponseCode == "00")
            {
                string orderCode = GenerateOrderCode();
                var newVnpayInsert = new VnPayModel
                {
                    OrderId = orderCode,
                    PaymentMethod = response.PaymentMethod,
                    OrderDescription = response.OrderDescription,
                    TransactionId = response.TransactionId,
                    PaymentId = response.PaymentId,
                    CreatedDate = DateTime.Now,
                };

                _dataContext.Add(newVnpayInsert);
                await _dataContext.SaveChangesAsync();

                var phoneNumber = HttpContext.Session.GetString("PhoneNumber") ?? "Chưa cung cấp";
                var address = HttpContext.Session.GetString("Address") ?? "Chưa cung cấp";

                var paymentMethod = response.PaymentMethod;
                await Checkout(response.OrderId, phoneNumber, address, paymentMethod);
            }
            else
            {
                TempData["success"] = "Giao dịch Vnpay không thành công.";
                return RedirectToAction("Index", "Cart");
            }

            return View(response);
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(string OrderId, string phoneNumber, string address, string paymentMethod)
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

            // Lấy voucher từ session
            var appliedVoucher = HttpContext.Session.GetJson<VoucherModel>("AppliedVoucher");
            var appliedVoucherProducts = HttpContext.Session.GetJson<List<VoucherProductModel>>("AppliedVoucherProducts");

            // Tính toán tổng tiền và áp dụng voucher
            var orderTotals = CalculateOrderTotals(cartItems, appliedVoucher, appliedVoucherProducts);

            // Tạo và lưu đơn hàng
            var orderItem = CreateOrderModel(orderCode, userInfo, orderTotals, OrderId, appliedVoucher, paymentMethod, address);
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
            HttpContext.Session.SetString("PhoneNumber", phoneNumber ?? "");
            HttpContext.Session.SetString("Address", address ?? "");

            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            var userName = User.FindFirstValue(ClaimTypes.Name);

            var user = await _userManager.FindByEmailAsync(userEmail ?? "");
            if (user != null)
            {
                phoneNumber = user.PhoneNumber ?? phoneNumber;
                address = user.Address ?? address;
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

        private (decimal TotalAmount, decimal TotalDiscount, decimal ShippingCost) CalculateOrderTotals(List<CartItemModel> cartItems, VoucherModel appliedVoucher, List<VoucherProductModel> appliedVoucherProducts)
        {
            decimal totalAmount = 0;
            decimal totalDiscount = 0;
            decimal shippingCost = 0;

            foreach (var item in cartItems)
            {
                decimal itemTotalPrice = item.Price * item.Quantity;
                decimal itemDiscount = 0;

                if (appliedVoucher != null)
                {
                    if (appliedVoucher.ApplyScope == "All")
                    {
                        if (appliedVoucher.DiscountType == "percentage")
                        {
                            itemDiscount = itemTotalPrice * (appliedVoucher.DiscountValue / 100);
                        }
                        else
                        {
                            itemDiscount = appliedVoucher.DiscountValue / cartItems.Count;
                        }
                    }
                    else if ((appliedVoucher.ApplyScope == "Product" || appliedVoucher.ApplyScope == "ProductList") && appliedVoucherProducts != null)
                    {
                        if (appliedVoucherProducts.Any(vp => vp.ProductID == item.ProductId))
                        {
                            if (appliedVoucher.DiscountType == "percentage")
                            {
                                itemDiscount = itemTotalPrice * (appliedVoucher.DiscountValue / 100);
                            }
                            else
                            {
                                itemDiscount = appliedVoucher.DiscountValue / appliedVoucherProducts.Count;
                            }
                        }
                    }

                    itemDiscount = itemDiscount > itemTotalPrice ? itemTotalPrice : itemDiscount;
                }

                totalAmount += itemTotalPrice;
                totalDiscount += itemDiscount;
            }

            totalAmount = totalAmount - totalDiscount + shippingCost;
            return (totalAmount, totalDiscount, shippingCost);
        }

        private OrderModel CreateOrderModel(string orderCode, (string UserEmail, string UserName, AppUserModel User) userInfo,
            (decimal TotalAmount, decimal TotalDiscount, decimal ShippingCost) totals, string orderId, VoucherModel appliedVoucher, string paymentMethod, string address)
        {
            return new OrderModel
            {
                OrderCode = orderCode,
                VoucherCode = appliedVoucher?.Code,
                UserName = userInfo.UserName,
                UserEmail = userInfo.UserEmail,
                PhoneNumber = userInfo.User?.PhoneNumber ?? "Chưa cung cấp",
                Address = string.IsNullOrWhiteSpace(address) ? "Chưa cung cấp" : address,
                PaymentMethod = paymentMethod switch
                {
                    "VnPay" => $"VnPay",
                    "Momo" => $"Momo",
                    "Chuyển khoản" => $"Chuyển khoản",
                    _ => $"COD"
                } + $" - {orderCode}", // Chỉ lấy 10 ký tự đầu của orderCode
                UserId = userInfo.User?.Id,
                Status = paymentMethod == "Chuyển khoản" ? 2 : 1, // Chuyển khoản: chờ xác nhận, COD: đang chờ duyệt
                CreatedDate = DateTime.Now,
                TotalAmount = totals.TotalAmount,
                ShippingCost = totals.ShippingCost,
                StatusDescription = paymentMethod == "Chuyển khoản" ? "Chờ xác nhận thanh toán" : "Đang chờ duyệt",
                EstimatedDeliveryDate = DateTime.Now.AddDays(3),
                DiscountAmount = totals.TotalDiscount,
                VoucherId = appliedVoucher?.VoucherID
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

                    int warrantyPeriod = variant.Product?.WarrantyPeriod ?? 12;

                    var warranty = new WarrantyModel
                    {
                        UserID = user.Id,
                        OrderDetailID = orderDetail.OrderDetailId,
                        ProductID = variant.ProductID,
                        ProductVariantID = variant.VariantID,
                        WarrantyStartDate = orderItem.CreatedDate,
                        WarrantyEndDate = orderItem.CreatedDate.AddMonths(warrantyPeriod),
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

                    int warrantyPeriod = product.WarrantyPeriod ?? 12;

                    var warranty = new WarrantyModel
                    {
                        UserID = user.Id,
                        OrderDetailID = orderDetail.OrderDetailId,
                        ProductID = product.ProductID,
                        ProductVariantID = null,
                        WarrantyStartDate = orderItem.CreatedDate,
                        WarrantyEndDate = orderItem.CreatedDate.AddMonths(warrantyPeriod),
                        WarrantyStatus = 0,
                        CreatedDate = DateTime.Now,
                        UpdatedDate = DateTime.Now
                    };

                    _dataContext.Add(warranty);
                }

                await _dataContext.SaveChangesAsync();
            }

            if (orderItem.VoucherId.HasValue)
            {
                var userVoucher = await _dataContext.UserVouchers
                    .Where(uv => uv.UserID == user.Id
                              && uv.VoucherID == orderItem.VoucherId
                              && uv.Status == "Chưa sử dụng")
                    .OrderBy(uv => uv.ReceivedDate)
                    .FirstOrDefaultAsync();

                if (userVoucher != null)
                {
                    userVoucher.Status = "Đã sử dụng";
                    _dataContext.Update(userVoucher);
                    await _dataContext.SaveChangesAsync();
                }
            }
        }

        private void ClearCart()
        {
            HttpContext.Session.Remove("Cart");
            HttpContext.Session.Remove("AppliedVoucher");
            HttpContext.Session.Remove("AppliedVoucherProducts");
            Response.Cookies.Delete("VoucherCode");
        }

        private async Task SendConfirmationEmail(OrderModel orderItem, (string UserEmail, string UserName, AppUserModel User) userInfo, List<CartItemModel> cartItems)
        {
            var templatePath = Path.Combine(_webHostEnvironment.ContentRootPath, "template", "FormMail.cshtml");
            var templateContent = await System.IO.File.ReadAllTextAsync(templatePath);

            templateContent = templateContent.Replace("{{UserName}}", userInfo.UserName)
                                             .Replace("{{OrderCode}}", orderItem.OrderCode)
                                             .Replace("{{TotalAmount}}", orderItem.TotalAmount.ToString("N0"))
                                             .Replace("{{PhoneNumber}}", orderItem.PhoneNumber)
                                             .Replace("{{Address}}", orderItem.Address)
                                             .Replace("{{VoucherCode}}", orderItem.VoucherCode ?? "Không áp dụng");

            var cartItemsHtml = string.Join("", cartItems.Select(cart =>
                $"<tr><td>{cart.ProductName}</td><td>{cart.Quantity}</td><td>{cart.Price:N0} VND</td></tr>"));

            templateContent = templateContent.Replace("{{CartItems}}", cartItemsHtml);

            await _emailSender.SendEmailAsync(userInfo.UserEmail, "Đặt hàng thành công", templateContent);
        }

        [HttpGet]
        public async Task<IActionResult> GenerateVietQr(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return Json(new { success = false, message = "OrderId không hợp lệ." });

            var order = await _dataContext.Orders
                .FirstOrDefaultAsync(o => o.OrderCode == orderId);

            if (order == null)
                return Json(new { success = false, message = "Đơn hàng không tồn tại." });

            // Tính tổng tiền sản phẩm
            var orderDetails = await _dataContext.OrderDetails
                .Where(od => od.OrderCode == order.OrderCode)
                .ToListAsync();

            decimal productsTotal = orderDetails.Sum(item => (item.Price * item.Quantity) - (item.Discount ?? 0));

            // Tổng tiền cuối cùng = tổng sản phẩm + phí vận chuyển - voucher
            decimal totalAmount = productsTotal + (order.ShippingCost ?? 0) - (order.DiscountAmount ?? 0);
            totalAmount = totalAmount < 0 ? 0 : totalAmount; // Không để âm

            // Thông tin ngân hàng
            string bankCode = "VCB";
            string accountNumber = "1031249530";
            string accountName = "VY TRUNG TIEN";

            // Tạo URL QR
            string qrUrl = $"https://img.vietqr.io/image/{bankCode}-{accountNumber}-compact.png" +
                           $"?amount={totalAmount}&addInfo=DonHang{order.OrderCode}&accountName={Uri.EscapeDataString(accountName)}";

            return Json(new { success = true, qrUrl });
        }



    }
}