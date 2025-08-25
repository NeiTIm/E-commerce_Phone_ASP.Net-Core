using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.ViewModel;
using System.Linq;
using WebBanHang_KhoaLuan.Models.Repository;
using WebBanHang_KhoaLuan.Models.Reponsitory;


namespace WebBanHang_KhoaLuan.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _dataContext; // Đối tượng truy cập cơ sở dữ liệu
        private readonly UserManager<AppUserModel> _userManager; // Quản lý thông tin người dùng

        // Constructor khởi tạo AppDbContext và UserManager để sử dụng trong controller
        public CartController(AppDbContext _context, UserManager<AppUserModel> userManager)
        {
            _userManager = userManager;
            _dataContext = _context;
        }

        [HttpGet]
        public IActionResult GetMiniCart()
        {
            var cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            var total = cartItems.Sum(x => x.Quantity * x.Price - x.Discount);
            var count = cartItems.Sum(x => x.Quantity);

            var items = cartItems.Select(x => new
            {
                productId = x.ProductId,
                variantId = x.VariantId,
                name = x.ProductName,
                quantity = x.Quantity,
                price = x.Price,
                discount = x.Discount,
                image = x.Image // nếu bạn lưu link ảnh trong model
            }).ToList();

            return Json(new
            {
                count,
                total,
                items
            });
        }







        // Hiển thị trang giỏ hàng, bao gồm thông tin sản phẩm, voucher, và chi phí vận chuyển
        public async Task<IActionResult> Index()
        {
            // Lấy ID người dùng từ Claims (nếu người dùng đã đăng nhập)
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);

            // Khởi tạo thông tin người dùng (số điện thoại, địa chỉ)
            string phoneNumber = user?.PhoneNumber ?? string.Empty;
            string address = user?.Address ?? string.Empty;

            // Lấy giỏ hàng từ session, nếu không có thì tạo mới
            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            // Tính tổng số lượng sản phẩm trong giỏ hàng
            int cartItemCount = cartItems.Sum(x => x.Quantity);
            ViewBag.CartItemCount = cartItemCount;

          

            // Lấy mã voucher từ cookie và tính tổng tiền giỏ hàng
            var coupon_code = Request.Cookies["CouponTitle"];
            decimal grandTotal = cartItems.Sum(x => x.Quantity * x.Price - x.Discount);
            decimal discountAmount = 0;
            VoucherModel appliedVoucher = HttpContext.Session.GetJson<VoucherModel>("AppliedVoucher");

            // Kiểm tra và áp dụng voucher nếu chưa có trong session
            if (appliedVoucher == null && !string.IsNullOrEmpty(coupon_code))
            {
                // Tìm voucher hợp lệ trong cơ sở dữ liệu
                appliedVoucher = await _dataContext.Vouchers
                    .FirstOrDefaultAsync(v => v.Code == coupon_code && v.Status &&
                                             v.Quantity > 0 &&
                                             v.StartDate <= DateTime.Now && v.EndDate >= DateTime.Now);

                // Xác minh voucher của người dùng trong bảng UserVouchers
                if (appliedVoucher != null && userId != null)
                {
                    var userVoucher = await _dataContext.UserVouchers
                        .FirstOrDefaultAsync(uv => uv.UserID == userId &&
                                                  uv.VoucherID == appliedVoucher.VoucherID &&
                                                  uv.Status == "Chưa sử dụng");
                    if (userVoucher == null)
                    {
                        appliedVoucher = null; // Hủy voucher nếu không hợp lệ
                    }
                }
            }
            // Kiểm tra lại voucher trong session (nếu có)
            else if (appliedVoucher != null && userId != null)
            {
                var userVoucher = await _dataContext.UserVouchers
                    .FirstOrDefaultAsync(uv => uv.UserID == userId &&
                                              uv.VoucherID == appliedVoucher.VoucherID &&
                                              uv.Status == "Chưa sử dụng");
                if (userVoucher == null)
                {
                    appliedVoucher = null; // Hủy voucher nếu không hợp lệ
                    HttpContext.Session.Remove("AppliedVoucher");
                    HttpContext.Session.Remove("AppliedVoucherProducts");
                    Response.Cookies.Delete("CouponTitle");
                }
            }

            // Lấy danh sách sản phẩm áp dụng cho voucher
            var appliedVoucherProducts = HttpContext.Session.GetJson<List<VoucherProductModel>>("AppliedVoucherProducts");

            // Tính toán giảm giá dựa trên loại voucher
            if (appliedVoucher != null)
            {
                if (appliedVoucher.ApplyScope == "All")
                {
                    // Áp dụng voucher cho toàn bộ giỏ hàng
                    discountAmount = appliedVoucher.DiscountType == "percentage"
                        ? grandTotal * (appliedVoucher.DiscountValue / 100)
                        : Math.Min(appliedVoucher.DiscountValue, grandTotal);
                    grandTotal -= discountAmount;
                }
                else if (appliedVoucher.ApplyScope == "Product" || appliedVoucher.ApplyScope == "ProductList")
                {
                    // Áp dụng voucher cho sản phẩm cụ thể
                    if (appliedVoucherProducts?.Any() == true)
                    {
                        foreach (var item in cartItems)
                        {
                            if (appliedVoucherProducts.Any(vp => vp.ProductID == item.ProductId))
                            {
                                decimal itemTotal = item.Price * item.Quantity;
                                decimal itemDiscount = appliedVoucher.DiscountType == "percentage"
                                    ? itemTotal * (appliedVoucher.DiscountValue / 100)
                                    : appliedVoucher.DiscountValue / cartItems.Count(ci => appliedVoucherProducts.Any(vp => vp.ProductID == ci.ProductId));

                                itemDiscount = Math.Min(itemDiscount, itemTotal);
                                discountAmount += itemDiscount;
                            }
                        }
                        grandTotal -= discountAmount;
                    }
                }
                grandTotal = grandTotal < 0 ? 0 : grandTotal; // Đảm bảo tổng tiền không âm
            }

          

            // Tạo ViewModel để truyền dữ liệu sang view
            CartItemViewModel cartVM = new()
            {
                PhoneNumber = phoneNumber,
                Address = address,
                CartItems = cartItems,
                GrandTotal = grandTotal,
                
                CouponCode = coupon_code,
                DiscountAmount = discountAmount,
                AppliedVoucher = appliedVoucher
            };

            return View(cartVM); // Trả về view giỏ hàng với dữ liệu
        }

        public async Task<IActionResult> Add(int id, int? variantId = null, int quantity = 1)
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            if (variantId == null)
            {
                // Thêm sản phẩm chính
                var product = await _dataContext.Products.FindAsync(id);
                if (product == null)
                {
                    TempData["error"] = "Sản phẩm không tồn tại!";
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                var cartItem = cart.FirstOrDefault(c => c.ProductId == id && c.VariantId == null);
                if (cartItem == null)
                {
                    cart.Add(new CartItemModel(product, _dataContext) { Quantity = quantity });
                }
                else
                {
                    cartItem.Quantity += quantity;
                }
                TempData["success"] = "Thêm sản phẩm vào giỏ hàng thành công!";
            }
            else
            {
                // Thêm biến thể sản phẩm
                var variant = await _dataContext.ProductVariants
                    .Include(v => v.Product)
                    .FirstOrDefaultAsync(v => v.VariantID == variantId);
                if (variant == null)
                {
                    TempData["error"] = "Biến thể sản phẩm không tồn tại!";
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                var cartItem = cart.FirstOrDefault(c => c.VariantId == variantId);
                if (cartItem == null)
                {
                    cart.Add(new CartItemModel(variant, _dataContext) { Quantity = quantity });
                }
                else
                {
                    cartItem.Quantity += quantity;
                }
                TempData["success"] = "Biến thể sản phẩm đã được thêm vào giỏ hàng!";
            }

            HttpContext.Session.SetJson("Cart", cart);
            // Log để kiểm tra
            Console.WriteLine($"Cart items count: {cart.Count}, Items: {JsonConvert.SerializeObject(cart)}");
            return Redirect(Request.Headers["Referer"].ToString());
        }

        // Giảm số lượng sản phẩm trong giỏ hàng
        public async Task<IActionResult> Decrease(int id, int? variantId = null)
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            var cartItem = variantId.HasValue
                ? cart.FirstOrDefault(c => c.VariantId == variantId)
                : cart.FirstOrDefault(c => c.ProductId == id && c.VariantId == null);

            if (cartItem != null)
            {
                if (cartItem.Quantity > 1)
                {
                    cartItem.Quantity--; // Giảm số lượng
                }
                else
                {
                    cart.Remove(cartItem); // Xóa sản phẩm nếu số lượng bằng 1
                }
            }

            // Cập nhật session
            if (cart.Count == 0)
            {
                HttpContext.Session.Remove("Cart");
            }
            else
            {
                HttpContext.Session.SetJson("Cart", cart);
            }

            TempData["success"] = "Giảm số lượng sản phẩm thành công";
            return RedirectToAction("Index");
        }

        // Tăng số lượng sản phẩm trong giỏ hàng
        public async Task<IActionResult> Increase(int id, int? variantId = null)
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            var cartItem = variantId.HasValue
                ? cart.FirstOrDefault(c => c.VariantId == variantId)
                : cart.FirstOrDefault(c => c.ProductId == id && c.VariantId == null);

            if (cartItem != null)
            {
                cartItem.Quantity++; // Tăng số lượng
            }

            HttpContext.Session.SetJson("Cart", cart); // Cập nhật session
            TempData["success"] = "Tăng số lượng sản phẩm thành công";
            return RedirectToAction("Index");
        }

        // Xóa sản phẩm khỏi giỏ hàng
        public async Task<IActionResult> Remove(int id, int? variantId = null)
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            var cartItem = variantId.HasValue
                ? cart.FirstOrDefault(p => p.ProductId == id && p.VariantId == variantId)
                : cart.FirstOrDefault(p => p.ProductId == id && p.VariantId == null);

            if (cartItem != null)
            {
                cart.Remove(cartItem); // Xóa sản phẩm
            }

            // Cập nhật session
            if (cart.Count == 0)
            {
                HttpContext.Session.Remove("Cart");
            }
            else
            {
                HttpContext.Session.SetJson("Cart", cart);
            }

            TempData["success"] = "Sản phẩm đã bị xóa khỏi giỏ hàng";
            return RedirectToAction("Index");
        }

        // Xóa toàn bộ giỏ hàng
        public async Task<IActionResult> Clear()
        {
            HttpContext.Session.Remove("Cart"); // Xóa giỏ hàng
            HttpContext.Session.Remove("AppliedVoucher"); // Xóa voucher
            HttpContext.Session.Remove("AppliedVoucherProducts"); // Xóa sản phẩm áp dụng voucher
            TempData["success"] = "Đã xóa toàn bộ giỏ hàng";
            return RedirectToAction("Index");
        }

      

        // Áp dụng mã voucher vào giỏ hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GetVoucher(string coupon_value)
        {
            // Kiểm tra mã voucher có hợp lệ không
            if (string.IsNullOrEmpty(coupon_value))
            {
                return Json(new { success = false, message = "Vui lòng nhập mã Voucher." });
            }

            // Lấy ID người dùng từ Claims
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Bạn cần đăng nhập để sử dụng mã Voucher." });
            }

            // Tìm voucher trong cơ sở dữ liệu
            var voucher = await _dataContext.Vouchers
                .FirstOrDefaultAsync(v => v.Code == coupon_value && v.Status);
            if (voucher == null)
            {
                return Json(new { success = false, message = "Mã Voucher không tồn tại hoặc không hoạt động." });
            }

            // Kiểm tra voucher của người dùng trong bảng UserVouchers
            var userVoucher = await _dataContext.UserVouchers
                .FirstOrDefaultAsync(uv => uv.UserID == userId &&
                                           uv.VoucherID == voucher.VoucherID &&
                                           uv.Status == "Chưa sử dụng");
            if (userVoucher == null)
            {
                return Json(new { success = false, message = "Bạn không có mã Voucher này hoặc mã đã được sử dụng." });
            }

            // Kiểm tra thời gian hiệu lực của voucher
            var currentDate = DateTime.Now;
            if (currentDate < voucher.StartDate || currentDate > voucher.EndDate)
            {
                return Json(new { success = false, message = "Mã Voucher đã hết hạn hoặc chưa có hiệu lực." });
            }

            // Kiểm tra số lượng voucher còn lại
            if (voucher.Quantity <= 0)
            {
                return Json(new { success = false, message = "Mã Voucher đã hết số lượng." });
            }

            // Kiểm tra số lần sử dụng tối đa của voucher
            var userVoucherUsage = await _dataContext.UserVouchers
                .Where(uv => uv.UserID == userId && uv.VoucherID == voucher.VoucherID && uv.Status == "Đã sử dụng")
                .CountAsync();
            if (userVoucherUsage >= voucher.MaxUsagePerUser)
            {
                return Json(new { success = false, message = "Bạn đã sử dụng tối đa số lần cho mã Voucher này." });
            }

            // Kiểm tra giá trị đơn hàng tối thiểu
            var cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
            decimal cartTotal = cartItems.Sum(item => item.Price * item.Quantity);
            if (cartTotal < voucher.MinOrderValue)
            {
                return Json(new { success = false, message = $"Đơn hàng cần tối thiểu {voucher.MinOrderValue:#,##0 VNĐ} để áp dụng mã này." });
            }

            // Kiểm tra sản phẩm áp dụng cho voucher
            List<VoucherProductModel> applicableProducts = null;
            if (voucher.ApplyScope == "Product" || voucher.ApplyScope == "ProductList")
            {
                applicableProducts = await _dataContext.VoucherProducts
                    .Where(vp => vp.VoucherID == voucher.VoucherID)
                    .ToListAsync();

                if (!applicableProducts.Any())
                {
                    return Json(new { success = false, message = "Không có sản phẩm nào phù hợp để áp dụng mã Voucher này." });
                }

                bool hasApplicableProduct = cartItems.Any(item => applicableProducts.Any(vp => vp.ProductID == item.ProductId));
                if (!hasApplicableProduct)
                {
                    return Json(new { success = false, message = "Giỏ hàng của bạn không chứa sản phẩm phù hợp để áp dụng mã Voucher này." });
                }
            }

            // Lưu voucher và sản phẩm áp dụng vào session
            // Tạo DTO lưu session
            var appliedVoucher = new
            {
                voucher.VoucherID,
                voucher.Code,
                voucher.DiscountType,
                voucher.DiscountValue,
                voucher.MinOrderValue,
                voucher.ApplyScope
            };

            // Lưu vào session
            HttpContext.Session.SetJson("AppliedVoucher", appliedVoucher);

            if (applicableProducts != null)
            {
                var appliedVoucherProducts = applicableProducts
                    .Select(p => new { p.ProductID, p.VoucherID })
                    .ToList();
                HttpContext.Session.SetJson("AppliedVoucherProducts", appliedVoucherProducts);
            }


            // Giảm số lượng voucher
            voucher.Quantity -= 1;
            _dataContext.Vouchers.Update(voucher);
            await _dataContext.SaveChangesAsync();

            // Tính toán lại tổng tiền sau khi áp dụng voucher
        
         
            decimal grandTotal = cartItems.Sum(x => x.Quantity * x.Price - x.Discount) ;
            decimal discountAmount = 0;

            if (voucher.ApplyScope == "All")
            {
                discountAmount = voucher.DiscountType == "percentage"
                    ? grandTotal * (voucher.DiscountValue / 100)
                    : voucher.DiscountValue;
                grandTotal -= discountAmount;
            }
            else if (voucher.ApplyScope == "Product" || voucher.ApplyScope == "ProductList")
            {
                if (applicableProducts != null)
                {
                    foreach (var item in cartItems)
                    {
                        if (applicableProducts.Any(vp => vp.ProductID == item.ProductId))
                        {
                            decimal itemTotal = item.Price * item.Quantity;
                            discountAmount += voucher.DiscountType == "percentage"
                                ? itemTotal * (voucher.DiscountValue / 100)
                                : voucher.DiscountValue / applicableProducts.Count;
                        }
                    }
                    grandTotal -= discountAmount;
                }
            }

            grandTotal = grandTotal < 0 ? 0 : grandTotal; // Đảm bảo tổng tiền không âm
            Response.Cookies.Append("VoucherTitle", voucher.Code); // Lưu mã voucher vào cookie

            // Trả về kết quả JSON với thông tin voucher đã áp dụng
            return Json(new
            {
                success = true,
                message = $"Áp dụng mã {voucher.Code} thành công! {(voucher.DiscountType == "percentage" ? $"Giảm {voucher.DiscountValue}%" : $"Giảm {voucher.DiscountValue:#,##0 VNĐ}")}. Tổng tiền mới: {grandTotal:#,##0 VNĐ}",
                newGrandTotal = grandTotal,
                discountAmount = discountAmount
            });
        }
    }
}