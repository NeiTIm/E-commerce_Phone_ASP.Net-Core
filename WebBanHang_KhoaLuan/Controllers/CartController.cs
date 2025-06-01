using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.ViewModel;
using System.Linq;
using WebBanHang_KhoaLuan.Models.Repository;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _dataContext;
        private readonly UserManager<AppUserModel> _userManager;

        public CartController(AppDbContext _context, UserManager<AppUserModel> userManager)
        {
            _userManager = userManager;
            _dataContext = _context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);

            string phoneNumber = string.Empty;
            string address = string.Empty;

            if (user != null)
            {
                phoneNumber = user.PhoneNumber;
                address = user.Address;
            }

            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            int cartItemCount = cartItems.Sum(x => x.Quantity);
            ViewBag.CartItemCount = cartItemCount;

            var shippingPriceCookie = Request.Cookies["ShippingPrice"];
            decimal shippingPrice = 0;

            if (shippingPriceCookie != null)
            {
                try
                {
                    shippingPrice = JsonConvert.DeserializeObject<decimal>(shippingPriceCookie);
                }
                catch (Exception)
                {
                    shippingPrice = 0; // Default to 0 if deserialization fails
                    Response.Cookies.Delete("ShippingPrice"); // Clean up invalid cookie
                }
            }

            var coupon_code = Request.Cookies["CouponTitle"];
            decimal grandTotal = cartItems.Sum(x => x.Quantity * x.Price);
            decimal discountAmount = 0;
            VoucherModel appliedVoucher = HttpContext.Session.GetJson<VoucherModel>("AppliedVoucher");

            // If no voucher is in session but coupon_code exists, fetch from database
            if (appliedVoucher == null && !string.IsNullOrEmpty(coupon_code))
            {
                appliedVoucher = await _dataContext.Vouchers
                    .FirstOrDefaultAsync(v => v.Code == coupon_code && v.Status &&
                                             v.Quantity > 0 && // Check remaining quantity
                                             v.StartDate <= DateTime.Now && v.EndDate >= DateTime.Now); // Check date range

                // Verify if the user has a valid, unused voucher in UserVoucherModel
                if (appliedVoucher != null && userId != null)
                {
                    var userVoucher = await _dataContext.UserVouchers
                        .FirstOrDefaultAsync(uv => uv.UserID == userId &&
                                                  uv.VoucherID == appliedVoucher.VoucherID &&
                                                  uv.Status == "Chưa sử dụng");

                    if (userVoucher == null)
                    {
                        appliedVoucher = null; // Discard voucher if no valid UserVoucherModel entry exists
                    }
                }
            }
            // If voucher is already in session, verify UserVoucherModel
            else if (appliedVoucher != null && userId != null)
            {
                var userVoucher = await _dataContext.UserVouchers
                    .FirstOrDefaultAsync(uv => uv.UserID == userId &&
                                              uv.VoucherID == appliedVoucher.VoucherID &&
                                              uv.Status == "Chưa sử dụng");

                if (userVoucher == null)
                {
                    appliedVoucher = null; // Discard voucher if no valid UserVoucherModel entry exists
                    HttpContext.Session.Remove("AppliedVoucher");
                    HttpContext.Session.Remove("AppliedVoucherProducts");
                    Response.Cookies.Delete("CouponTitle");
                }
            }

            var appliedVoucherProducts = HttpContext.Session.GetJson<List<VoucherProductModel>>("AppliedVoucherProducts");

            if (appliedVoucher != null)
            {
                if (appliedVoucher.ApplyScope == "All")
                {
                    if (appliedVoucher.DiscountType == "percentage")
                    {
                        discountAmount = grandTotal * (appliedVoucher.DiscountValue / 100);
                    }
                    else
                    {
                        discountAmount = Math.Min(appliedVoucher.DiscountValue, grandTotal); // Ensure discount doesn't exceed grandTotal
                    }
                    grandTotal -= discountAmount;
                }
                else if (appliedVoucher.ApplyScope == "Product" || appliedVoucher.ApplyScope == "ProductList")
                {
                    if (appliedVoucherProducts != null && appliedVoucherProducts.Any())
                    {
                        foreach (var item in cartItems)
                        {
                            if (appliedVoucherProducts.Any(vp => vp.ProductID == item.ProductId))
                            {
                                decimal itemTotal = item.Price * item.Quantity;
                                decimal itemDiscount = 0;

                                if (appliedVoucher.DiscountType == "percentage")
                                {
                                    itemDiscount = itemTotal * (appliedVoucher.DiscountValue / 100);
                                }
                                else
                                {
                                    // Distribute fixed discount only among applicable cart items
                                    int applicableItemsCount = cartItems.Count(ci => appliedVoucherProducts.Any(vp => vp.ProductID == ci.ProductId));
                                    itemDiscount = appliedVoucher.DiscountValue / applicableItemsCount;
                                }

                                itemDiscount = Math.Min(itemDiscount, itemTotal); // Ensure discount doesn't exceed item total
                                discountAmount += itemDiscount;
                            }
                        }
                        grandTotal -= discountAmount;
                    }
                }
                grandTotal = grandTotal < 0 ? 0 : grandTotal;
            }

            grandTotal += shippingPrice;

            CartItemViewModel cartVM = new()
            {
                PhoneNumber = phoneNumber,
                Address = address,
                CartItems = cartItems,
                GrandTotal = grandTotal,
                ShippingCost = shippingPrice,
                CouponCode = coupon_code,
                DiscountAmount = discountAmount,
                AppliedVoucher = appliedVoucher
            };

            return View(cartVM);
        }

        public async Task<IActionResult> Add(int id, int? variantId = null, int quantity = 1)
        {
            if (variantId == null)
            {
                ProductModel product = await _dataContext.Products.FindAsync(id);
                if (product == null)
                {
                    TempData["error"] = "Sản phẩm không tồn tại!";
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
                CartItemModel cartItem = cart.FirstOrDefault(c => c.ProductId == id);
                if (cartItem == null)
                {
                    cart.Add(new CartItemModel(product, _dataContext)); // Truyền _dataContext
                }
                else
                {
                    cartItem.Quantity += quantity;
                }

                HttpContext.Session.SetJson("Cart", cart);
                TempData["success"] = "Thêm sản phẩm vào giỏ hàng thành công!";
            }
            else
            {
                var variant = await _dataContext.ProductVariants
                                                .Include(v => v.Product)
                                                .FirstOrDefaultAsync(v => v.VariantID == variantId);
                if (variant == null)
                {
                    TempData["error"] = "Biến thể sản phẩm không tồn tại!";
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
                var cartItem = cart.FirstOrDefault(c => c.VariantId == variantId);
                if (cartItem == null)
                {
                    cart.Add(new CartItemModel(variant, _dataContext)); // Đã đúng, giữ nguyên
                }
                else
                {
                    cartItem.Quantity += quantity;
                }

                HttpContext.Session.SetJson("Cart", cart);
                TempData["success"] = "Biến thể sản phẩm đã được thêm vào giỏ hàng!";
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        public async Task<IActionResult> Decrease(int id, int? variantId = null)
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            if (variantId.HasValue)
            {
                var cartItem = cart.FirstOrDefault(c => c.VariantId == variantId);
                if (cartItem != null && cartItem.Quantity > 1)
                {
                    cartItem.Quantity--;
                }
                else
                {
                    cart.RemoveAll(p => p.VariantId == variantId);
                }
            }
            else
            {
                var cartItem = cart.FirstOrDefault(c => c.ProductId == id);
                if (cartItem != null && cartItem.Quantity > 1)
                {
                    cartItem.Quantity--;
                }
                else
                {
                    cart.RemoveAll(p => p.ProductId == id);
                }
            }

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

        public async Task<IActionResult> Increase(int id, int? variantId = null)
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            if (variantId.HasValue)
            {
                var cartItem = cart.FirstOrDefault(c => c.VariantId == variantId);
                if (cartItem != null)
                {
                    cartItem.Quantity++;
                }
            }
            else
            {
                var cartItem = cart.FirstOrDefault(c => c.ProductId == id);
                if (cartItem != null)
                {
                    cartItem.Quantity++;
                }
            }

            HttpContext.Session.SetJson("Cart", cart);
            TempData["success"] = "Tăng số lượng sản phẩm thành công";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Remove(int id, int? variantId = null)
        {
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            if (variantId.HasValue)
            {
                var cartItem = cart.FirstOrDefault(p => p.ProductId == id && p.VariantId == variantId);
                if (cartItem != null)
                {
                    cart.Remove(cartItem);
                }
            }
            else
            {
                var cartItem = cart.FirstOrDefault(p => p.ProductId == id && p.VariantId == null);
                if (cartItem != null)
                {
                    cart.Remove(cartItem);
                }
            }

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

        public async Task<IActionResult> Clear()
        {
            HttpContext.Session.Remove("Cart");
            HttpContext.Session.Remove("AppliedVoucher");
            HttpContext.Session.Remove("AppliedVoucherProducts");
            TempData["success"] = "Đã xóa toàn bộ giỏ hàng";
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("Cart/DeleteShipping")]
        public IActionResult DeleteShipping()
        {
            Response.Cookies.Delete("ShippingPrice");
            return RedirectToAction("Index", "Cart");
        }

        [HttpPost]
        public async Task<IActionResult> GetCoupon(string coupon_value)
        {
            if (string.IsNullOrEmpty(coupon_value))
            {
                return Json(new { success = false, message = "Vui lòng nhập mã Voucher." });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Bạn cần đăng nhập để sử dụng mã Voucher." });
            }

            var voucher = await _dataContext.Vouchers
                .FirstOrDefaultAsync(v => v.Code == coupon_value && v.Status);

            if (voucher == null)
            {
                return Json(new { success = false, message = "Mã Voucher không tồn tại hoặc không hoạt động." });
            }

            // Verify if the user has a valid, unused voucher in UserVoucherModel
            var userVoucher = await _dataContext.UserVouchers
                .FirstOrDefaultAsync(uv => uv.UserID == userId &&
                                          uv.VoucherID == voucher.VoucherID &&
                                          uv.Status == "Chưa sử dụng");

            if (userVoucher == null)
            {
                return Json(new { success = false, message = "Bạn không có mã Voucher này hoặc mã đã được sử dụng." });
            }

            var currentDate = DateTime.Now;
            if (currentDate < voucher.StartDate || currentDate > voucher.EndDate)
            {
                return Json(new { success = false, message = "Mã Voucher đã hết hạn hoặc chưa có hiệu lực." });
            }

            if (voucher.Quantity <= 0)
            {
                return Json(new { success = false, message = "Mã Voucher đã hết số lượng." });
            }

            var userVoucherUsage = await _dataContext.UserVouchers
                .Where(uv => uv.UserID == userId && uv.VoucherID == voucher.VoucherID && uv.Status == "Đã sử dụng")
                .CountAsync();

            if (userVoucherUsage >= voucher.MaxUsagePerUser)
            {
                return Json(new { success = false, message = "Bạn đã sử dụng tối đa số lần cho mã Voucher này." });
            }

            var cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
            decimal cartTotal = cartItems.Sum(item => item.Price * item.Quantity);
            if (cartTotal < voucher.MinOrderValue)
            {
                return Json(new { success = false, message = $"Đơn hàng cần tối thiểu {voucher.MinOrderValue:#,##0 VNĐ} để áp dụng mã này." });
            }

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

            HttpContext.Session.SetJson("AppliedVoucher", voucher);
            if (applicableProducts != null)
            {
                HttpContext.Session.SetJson("AppliedVoucherProducts", applicableProducts);
            }

            voucher.Quantity -= 1;
            _dataContext.Vouchers.Update(voucher);
            await _dataContext.SaveChangesAsync();

            var shippingPriceCookie = Request.Cookies["ShippingPrice"];
            decimal shippingPrice = shippingPriceCookie != null ? JsonConvert.DeserializeObject<decimal>(shippingPriceCookie) : 0;

            decimal grandTotal = cartItems.Sum(x => x.Quantity * x.Price) + shippingPrice;
            decimal discountAmount = 0;

            if (voucher.ApplyScope == "All")
            {
                if (voucher.DiscountType == "percentage")
                {
                    discountAmount = grandTotal * (voucher.DiscountValue / 100);
                }
                else
                {
                    discountAmount = voucher.DiscountValue;
                }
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
                            if (voucher.DiscountType == "percentage")
                            {
                                discountAmount += itemTotal * (voucher.DiscountValue / 100);
                            }
                            else
                            {
                                discountAmount += voucher.DiscountValue / applicableProducts.Count;
                            }
                        }
                    }
                    grandTotal -= discountAmount;
                }
            }

            grandTotal = grandTotal < 0 ? 0 : grandTotal;
            Response.Cookies.Append("CouponTitle", voucher.Code); // Lưu mã voucher vào cookie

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