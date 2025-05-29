
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Security.Claims;
//using System.Threading.Tasks;
//using WebBanHang_KhoaLuan.Models;
//using WebBanHang_KhoaLuan.Models.Repository;
//using WebBanHang_KhoaLuan.Models.WebBanHang_KhoaLuan.Models;
//using WebBanHang_KhoaLuan.Service.Emails;

//namespace WebBanHang_KhoaLuan.Controllers
//{
//    public enum OrderStatus
//    {
//        Pending = 1,
//        Confirmed = 2,
//        Shipped = 3,
//        Delivered = 4,
//        Cancelled = 5
//    }

//    public enum VoucherStatus
//    {
//        Available = 1, // Có thể sử dụng
//        Used = 2,      // Đã sử dụng
//        Expired = 3    // Hết hạn
//    }

//    public enum DiscountType
//    {
//        Percentage,
//        Fixed
//    }

//    public enum ApplyScope
//    {
//        Product,
//        ProductList,
//        All
//    }

//    public class CheckoutController : Controller
//    {
//        private readonly AppDbContext _dataContext;
//        private readonly UserManager<AppUserModel> _userManager;
//        private readonly IWebHostEnvironment _webHostEnvironment;
//        private readonly IEmailSender _emailSender;
//        private readonly ILogger<CheckoutController> _logger;

//        public CheckoutController(
//            AppDbContext dataContext,
//            UserManager<AppUserModel> userManager,
//            IWebHostEnvironment webHostEnvironment,
//            IEmailSender emailSender,
//            ILogger<CheckoutController> logger)
//        {
//            _dataContext = dataContext;
//            _userManager = userManager;
//            _webHostEnvironment = webHostEnvironment;
//            _emailSender = emailSender;
//            _logger = logger;
//        }

//        public IActionResult Index()
//        {
//            var cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
//            if (!cartItems.Any())
//            {
//                TempData["error"] = "Giỏ hàng trống, vui lòng thêm sản phẩm.";
//                return RedirectToAction("Index", "Cart");
//            }
//            return View(cartItems);
//        }

//        [HttpPost]
//        public async Task<IActionResult> Checkout(string phoneNumber, string address, string voucherCode = null, string paymentMethod = "COD")
//        {
//            // Kiểm tra thông tin đầu vào
//            if (string.IsNullOrEmpty(phoneNumber) || string.IsNullOrEmpty(address))
//            {
//                TempData["error"] = "Vui lòng cung cấp số điện thoại và địa chỉ giao hàng.";
//                return RedirectToAction("Index");
//            }

//            // Lấy thông tin người dùng
//            var userEmail = User.FindFirstValue(ClaimTypes.Email);
//            var userName = User.FindFirstValue(ClaimTypes.Name);
//            if (string.IsNullOrEmpty(userEmail))
//            {
//                _logger.LogWarning("User not authenticated during checkout attempt.");
//                return RedirectToAction("Login", "Account");
//            }

//            var user = await _userManager.FindByEmailAsync(userEmail);
//            if (user == null)
//            {
//                _logger.LogError("User with email {UserEmail} not found.", userEmail);
//                TempData["error"] = "Không tìm thấy thông tin người dùng.";
//                return RedirectToAction("Index");
//            }

//            // Lấy giỏ hàng
//            var cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
//            if (!cartItems.Any())
//            {
//                TempData["error"] = "Giỏ hàng trống, vui lòng thêm sản phẩm.";
//                return RedirectToAction("Index", "Cart");
//            }

//            // Bắt đầu transaction
//            using var transaction = await _dataContext.Database.BeginTransactionAsync();
//            try
//            {
//                // Tạo mã đơn hàng
//                var lastOrder = await _dataContext.Orders
//                    .OrderByDescending(o => o.OrderCode)
//                    .FirstOrDefaultAsync();
//                string orderCode = lastOrder == null
//                    ? "DH0001"
//                    : $"DH{(int.Parse(lastOrder.OrderCode.Substring(2)) + 1).ToString("D4")}";

//                // Tính tổng tiền và giảm giá từ giỏ hàng
//                decimal totalAmount = 0;
//                decimal totalDiscount = 0;
//                foreach (var item in cartItems)
//                {
//                    totalAmount += item.Price * item.Quantity;
//                    totalDiscount += item.Discount > 0 ? item.Discount * item.Quantity : 0;
//                }

//                // Kiểm tra và áp dụng voucher
//                VoucherModel? voucher = null;
//                UserVoucherModel? appliedUserVoucher = null;
//                if (!string.IsNullOrEmpty(voucherCode))
//                {
//                    voucher = await _dataContext.Vouchers
//                        .FirstOrDefaultAsync(v => v.Code == voucherCode && v.Status && v.StartDate <= DateTime.Now && v.EndDate >= DateTime.Now);

//                    if (voucher == null)
//                    {
//                        TempData["error"] = "Voucher không hợp lệ hoặc đã hết hạn.";
//                    }
//                    else if (totalAmount < voucher.MinOrderValue)
//                    {
//                        TempData["error"] = $"Đơn hàng chưa đạt giá trị tối thiểu {voucher.MinOrderValue:N0} VND để sử dụng voucher.";
//                    }
//                    else if (voucher.Quantity <= 0)
//                    {
//                        TempData["error"] = "Voucher này đã hết số lượng.";
//                    }
//                    else
//                    {
//                        // Kiểm tra ApplyScope
//                        if (voucher.ApplyScope == ApplyScope.Product.ToString() || voucher.ApplyScope == ApplyScope.ProductList.ToString())
//                        {
//                            var applicableProducts = await _dataContext.VoucherProducts
//                                .Where(vp => vp.VoucherID == voucher.VoucherID)
//                                .Select(vp => vp.ProductID)
//                                .ToListAsync();
//                            if (!cartItems.Any(item => applicableProducts.Contains(item.ProductId)))
//                            {
//                                TempData["error"] = "Voucher này không áp dụng cho sản phẩm trong giỏ hàng.";
//                                return RedirectToAction("Index");
//                            }
//                        }

//                        // Kiểm tra số lần sử dụng voucher
//                        var userVouchers = await _dataContext.UserVouchers
//                            .Where(uv => uv.UserID == user.Id && uv.VoucherID == voucher.VoucherID)
//                            .ToListAsync();

//                        // Cập nhật trạng thái hết hạn
//                        foreach (var uv in userVouchers.Where(uv => uv.Status == VoucherStatus.Available.ToString()))
//                        {
//                            if (DateTime.Now > voucher.EndDate)
//                            {
//                                uv.Status = VoucherStatus.Expired.ToString();
//                                _dataContext.UserVouchers.Update(uv);
//                            }
//                        }

//                        int usedCount = userVouchers.Count(uv => uv.Status == VoucherStatus.Used.ToString());
//                        if (usedCount >= voucher.MaxUsagePerUser)
//                        {
//                            TempData["error"] = $"Bạn đã sử dụng voucher này {usedCount} lần, vượt quá giới hạn {voucher.MaxUsagePerUser} lần.";
//                        }
//                        else
//                        {
//                            // Tìm bản ghi UserVoucher có trạng thái "Có thể sử dụng" với ReceivedDate gần nhất
//                            appliedUserVoucher = userVouchers
//                                .Where(uv => uv.Status == VoucherStatus.Available.ToString())
//                                .OrderByDescending(uv => uv.ReceivedDate)
//                                .FirstOrDefault();

//                            if (appliedUserVoucher != null)
//                            {
//                                // Áp dụng voucher
//                                totalDiscount += voucher.DiscountType == DiscountType.Percentage.ToString()
//                                    ? totalAmount * voucher.DiscountValue / 100
//                                    : voucher.DiscountValue;
//                                appliedUserVoucher.Status = VoucherStatus.Used.ToString();
//                                _dataContext.UserVouchers.Update(appliedUserVoucher);

//                                // Giảm số lượng voucher
//                                voucher.Quantity -= 1;
//                                if (voucher.Quantity <= 0)
//                                    voucher.Status = false;
//                                _dataContext.Vouchers.Update(voucher);
//                            }
//                            else
//                            {
//                                // Tạo mới UserVoucher
//                                totalDiscount += voucher.DiscountType == DiscountType.Percentage.ToString()
//                                    ? totalAmount * voucher.DiscountValue / 100
//                                    : voucher.DiscountValue;
//                                appliedUserVoucher = new UserVoucherModel
//                                {
//                                    UserID = user.Id,
//                                    VoucherID = voucher.VoucherID,
//                                    Status = VoucherStatus.Used.ToString(),
//                                    ReceivedDate = DateTime.Now
//                                };
//                                _dataContext.UserVouchers.Add(appliedUserVoucher);

//                                // Giảm số lượng voucher
//                                voucher.Quantity -= 1;
//                                if (voucher.Quantity <= 0)
//                                    voucher.Status = false;
//                                _dataContext.Vouchers.Update(voucher);
//                            }
//                        }
//                    }
//                }

//                // Tính phí vận chuyển
//                decimal shippingCost = CalculateShippingCost(address);

//                // Tính tổng tiền cuối cùng
//                totalAmount = totalAmount - totalDiscount + shippingCost;

//                // Tạo đơn hàng
//                var order = new OrderModel
//                {
//                    OrderCode = orderCode,
//                    VoucherCode = voucherCode,
//                    UserName = userName ?? user.FullName,
//                    UserEmail = userEmail,
//                    PhoneNumber = phoneNumber,
//                    Address = address,
//                    PaymentMethod = paymentMethod,
//                    Status = (int)OrderStatus.Pending,
//                    CreatedDate = DateTime.Now,
//                    TotalAmount = totalAmount,
//                    ShippingCost = shippingCost,
//                    StatusDescription = OrderStatus.Pending.ToString(),
//                    EstimatedDeliveryDate = DateTime.Now.AddDays(3),
//                    DiscountAmount = totalDiscount
//                };
//                _dataContext.Orders.Add(order);

//                // Xử lý chi tiết đơn hàng và tồn kho
//                var orderDetails = new List<OrderDetailModel>();
//                var productIds = cartItems.Select(c => c.ProductId).Distinct().ToList();
//                var variantIds = cartItems.Where(c => c.VariantId > 0).Select(c => c.VariantId).ToList();
//                var products = await _dataContext.Products
//                    .Where(p => productIds.Contains(p.ProductID))
//                    .ToListAsync();
//                var variants = await _dataContext.ProductVariants
//                    .Include(v => v.Product)
//                    .Where(v => variantIds.Contains(v.VariantID))
//                    .ToListAsync();

//                foreach (var cart in cartItems)
//                {
//                    if (cart.VariantId > 0)
//                    {
//                        var variant = variants.FirstOrDefault(v => v.VariantID == cart.VariantId);
//                        if (variant == null)
//                        {
//                            throw new Exception($"Biến thể sản phẩm với ID = {cart.VariantId} không tồn tại.");
//                        }
//                        if (variant.StockQuantity.HasValue && variant.StockQuantity < cart.Quantity)
//                        {
//                            throw new Exception($"Sản phẩm {variant.Product.Name} ({variant.VariantName}) không đủ số lượng tồn kho.");
//                        }
//                        variant.StockQuantity -= cart.Quantity;
//                        _dataContext.ProductVariants.Update(variant);

//                        orderDetails.Add(new OrderDetailModel
//                        {
//                            UserName = userName ?? user.FullName,
//                            UserEmail = userEmail,
//                            OrderCode = orderCode,
//                            ProductId = variant.ProductID,
//                            ProductVariantId = variant.VariantID,
//                            Price = variant.VariantPrice,
//                            Quantity = cart.Quantity,
//                            PhoneNumber = phoneNumber,
//                            Address = address,
//                            ProductName = variant.Product?.Name,
//                            VariantDescription = $"{variant.VariantName}: {variant.VariantValue}",
//                            ProductImage = cart.Image,
//                            ProductVariantImage = variant.ImageURL
//                        });
//                    }
//                    else
//                    {
//                        var product = products.FirstOrDefault(p => p.ProductID == cart.ProductId);
//                        if (product == null)
//                        {
//                            throw new Exception($"Sản phẩm với ID = {cart.ProductId} không tồn tại.");
//                        }
//                        if (product.Quantity.HasValue && product.Quantity < cart.Quantity)
//                        {
//                            throw new Exception($"Sản phẩm {product.Name} không đủ số lượng tồn kho.");
//                        }
//                        product.Quantity -= cart.Quantity;
//                        product.SoldQuantity = (product.SoldQuantity ?? 0) + cart.Quantity;
//                        _dataContext.Products.Update(product);

//                        orderDetails.Add(new OrderDetailModel
//                        {
//                            UserName = userName ?? user.FullName,
//                            UserEmail = userEmail,
//                            OrderCode = orderCode,
//                            ProductId = product.ProductID,
//                            ProductVariantId = null,
//                            Price = cart.Price,
//                            Quantity = cart.Quantity,
//                            PhoneNumber = phoneNumber,
//                            Address = address,
//                            ProductName = product.Name,
//                            ProductImage = product.Image
//                        });
//                    }
//                }
//                _dataContext.OrderDetails.AddRange(orderDetails);

//                // Cộng vé quay
//                var spinTicket = await _dataContext.UserSpinTickets.FirstOrDefaultAsync(u => u.UserID == user.Id);
//                if (spinTicket != null)
//                {
//                    spinTicket.Tickets += 3;
//                    _dataContext.UserSpinTickets.Update(spinTicket);
//                }
//                else
//                {
//                    _dataContext.UserSpinTickets.Add(new UserSpinTicketModel
//                    {
//                        UserID = user.Id,
//                        Tickets = 3,
//                        LastLoginDate = DateTime.Now
//                    });
//                }

//                // Lưu tất cả thay đổi
//                await _dataContext.SaveChangesAsync();
//                await transaction.CommitAsync();

//                // Gửi email xác nhận với retry logic
//                bool emailSent = false;
//                for (int retry = 0; retry < 3 && !emailSent; retry++)
//                {
//                    try
//                    {
//                        var templatePath = Path.Combine(_webHostEnvironment.ContentRootPath, "template", "FormMail.cshtml");
//                        var templateContent = await System.IO.File.ReadAllTextAsync(templatePath);
//                        templateContent = templateContent
//                            .Replace("{{UserName}}", userName ?? user.FullName)
//                            .Replace("{{OrderCode}}", orderCode)
//                            .Replace("{{TotalAmount}}", totalAmount.ToString("N0"))
//                            .Replace("{{PhoneNumber}}", phoneNumber)
//                            .Replace("{{Address}}", address)
//                            .Replace("{{CartItems}}", string.Join("", cartItems.Select(cart =>
//                                $"<tr><td>{cart.ProductName}</td><td>{cart.Quantity}</td><td>{cart.Price:N0} VND</td></tr>")));

//                        await _emailSender.SendEmailAsync(userEmail, "Đặt hàng thành công", templateContent);
//                        emailSent = true;
//                    }
//                    catch (Exception ex)
//                    {
//                        _logger.LogWarning(ex, "Attempt {Retry} to send order confirmation email for order {OrderCode} failed.", retry + 1, orderCode);
//                        if (retry == 2)
//                        {
//                            _logger.LogError(ex, "Failed to send order confirmation email for order {OrderCode} after 3 attempts.", orderCode);
//                            TempData["warning"] = "Đơn hàng đã được tạo, nhưng gửi email xác nhận thất bại.";
//                        }
//                        await Task.Delay(1000 * (retry + 1)); // Delay tăng dần
//                    }
//                }

//                // Xóa giỏ hàng
//                HttpContext.Session.Remove("Cart");

//                TempData["success"] = "Đơn hàng đã được tạo, vui lòng chờ duyệt đơn hàng.";
//                return RedirectToAction("History", "Account");
//            }
//            catch (Exception ex)
//            {
//                await transaction.RollbackAsync();
//                _logger.LogError(ex, "Checkout failed for user {UserEmail}: {Message}", userEmail, ex.Message);
//                TempData["error"] = $"Đã xảy ra lỗi khi xử lý đơn hàng: {ex.Message}";
//                return RedirectToAction("Index");
//            }
//        }

//        private decimal CalculateShippingCost(string address)
//        {
//            // Giả định logic tính phí vận chuyển
//            return address.ToLower().Contains("hồ chí minh") ? 20000 : 30000;
//        }
//    }
//}


//// Cập nhật ProductVariant
//if (variant.StockQuantity.HasValue)
//{
//    variant.StockQuantity -= cart.Quantity; // Giảm số lượng tồn kho của biến thể
//    variant.SoldQuantity = (variant.SoldQuantity ?? 0) + cart.Quantity; // Tăng số lượng đã bán của biến thể
//}

//// Cập nhật Product (cha)
//if (variant.Product != null)
//{
//    variant.Product.Quantity = (variant.Product.Quantity ?? 0) - cart.Quantity; // Giảm số lượng tồn kho của sản phẩm
//    variant.Product.SoldQuantity = (variant.Product.SoldQuantity ?? 0) + cart.Quantity; // Tăng số lượng đã bán của sản phẩm
//}



//// Cập nhật Product
//product.Quantity = (product.Quantity ?? 0) - cart.Quantity; // Giảm số lượng tồn kho
//product.SoldQuantity = (product.SoldQuantity ?? 0) + cart.Quantity; // Tăng số lượng đã bán