using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Repository;

using WebBanHang_KhoaLuan.Models.ViewModel;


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
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);  // Lấy userId từ thông tin người dùng
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);  // Dùng userId để tìm người dùng

            // Nếu người dùng chưa đăng nhập, để trống phone và address
            string phoneNumber = string.Empty;
            string address = string.Empty;

            if (user != null)
            {
                // Nếu người dùng đã đăng nhập, gán thông tin phone và address
                phoneNumber = user.PhoneNumber;
                address = user.Address;
            }

            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
            // Tính tổng số lượng sản phẩm trong giỏ hàng
            int cartItemCount = cartItems.Sum(x => x.Quantity);

            // Lưu số lượng sản phẩm trong ViewBag để hiển thị trên giao diện
            ViewBag.CartItemCount = cartItemCount;
            // Nhận giá trị phí vận chuyển từ cookie
            var shippingPriceCookie = Request.Cookies["ShippingPrice"];
            decimal shippingPrice = 0;

            // Nhận Coupon Code từ cookie
            var coupon_code = Request.Cookies["CouponTitle"];

            if (shippingPriceCookie != null)
            {
                var shippingPriceJson = shippingPriceCookie;
                shippingPrice = JsonConvert.DeserializeObject<decimal>(shippingPriceJson); // Giải mã giá trị phí vận chuyển
            }

            // Tạo view model và trả về view
            CartItemViewModel cartVM = new()
            {
                PhoneNumber = phoneNumber, // Gán số điện thoại (hoặc trống nếu chưa đăng nhập)
                Address = address, // Gán địa chỉ (hoặc trống nếu chưa đăng nhập)
                CartItems = cartItems,
                GrandTotal = cartItems.Sum(x => x.Quantity * x.Price),
                ShippingCost = shippingPrice,
                CouponCode = coupon_code,
            };

            return View(cartVM);
        }

        public async Task<IActionResult> Add(int id, int? variantId = null, int quantity = 1)
        {
            // Kiểm tra xem người dùng có đang thêm sản phẩm chính hay biến thể
            if (variantId == null)
            {
                // Thêm sản phẩm chính vào giỏ hàng
                ProductModel product = await _dataContext.Products.FindAsync(id); // Tìm sản phẩm chính theo id
                if (product == null)
                {
                    TempData["error"] = "Sản phẩm không tồn tại!";
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>(); // Lấy giỏ hàng từ session (nếu chưa có giỏ hàng, khởi tạo danh sách mới)
                CartItemModel cartItem = cart.FirstOrDefault(c => c.ProductId == id); // Kiểm tra sản phẩm chính đã có trong giỏ hàng chưa
                if (cartItem == null)
                {
                    cart.Add(new CartItemModel(product)); // Thêm sản phẩm vào giỏ hàng nếu chưa có
                }
                else
                {
                    cartItem.Quantity += quantity; // Tăng số lượng sản phẩm nếu đã có trong giỏ hàng
                }

                HttpContext.Session.SetJson("Cart", cart);
                TempData["success"] = "Thêm sản phẩm vào giỏ hàng thành công!";
            }
            else
            {
                // Thêm biến thể vào giỏ hàng
                var variant = await _dataContext.ProductVariants
                                                .Include(v => v.Product)  // Eager loading để nạp sản phẩm
                                                .FirstOrDefaultAsync(v => v.VariantID == variantId);
                if (variant == null)
                {
                    TempData["error"] = "Biến thể sản phẩm không tồn tại!";
                    return Redirect(Request.Headers["Referer"].ToString());
                }

                // Lấy giỏ hàng từ session
                List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

                // Kiểm tra xem biến thể này đã có trong giỏ hàng chưa
                var cartItem = cart.FirstOrDefault(c => c.VariantId == variantId); // Kiểm tra biến thể đã có trong giỏ hàng chưa
                if (cartItem == null)
                {
                    // Nếu chưa có, thêm biến thể vào giỏ hàng
                    cart.Add(new CartItemModel(variant, _dataContext)); // Dùng constructor CartItemModel với biến thể
                }
                else
                {
                    // Nếu đã có trong giỏ hàng, chỉ cần tăng số lượng
                    cartItem.Quantity += quantity;
                }

                // Lưu lại giỏ hàng vào session
                HttpContext.Session.SetJson("Cart", cart);
                TempData["success"] = "Biến thể sản phẩm đã được thêm vào giỏ hàng!";
            }

            // Chuyển hướng người dùng về trang trước đó
            return Redirect(Request.Headers["Referer"].ToString());
        }


        //public async Task<IActionResult> Add(int id, int? variantId = null, int quantity = 1)
        //{
        //    // Kiểm tra xem người dùng có đang thêm sản phẩm chính hay biến thể
        //    if (variantId == null)
        //    {
        //        // Thêm sản phẩm chính vào giỏ hàng
        //        ProductModel product = await _dataContext.Products.FindAsync(id); // Tìm sản phẩm chính theo id
        //        if (product == null)
        //        {
        //            TempData["error"] = "Sản phẩm không tồn tại!";
        //            return Redirect(Request.Headers["Referer"].ToString());
        //        }

        //        List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>(); // Lấy giỏ hàng từ session (nếu chưa có giỏ hàng, khởi tạo danh sách mới)
        //        CartItemModel cartItem = cart.FirstOrDefault(c => c.ProductId == id); // Kiểm tra sản phẩm chính đã có trong giỏ hàng chưa
        //        if (cartItem == null)
        //        {
        //            cart.Add(new CartItemModel(product)); // Thêm sản phẩm vào giỏ hàng nếu chưa có
        //        }
        //        else
        //        {
        //            cartItem.Quantity += quantity; // Tăng số lượng sản phẩm nếu đã có trong giỏ hàng
        //        }

        //        HttpContext.Session.SetJson("Cart", cart);
        //        TempData["success"] = "Thêm sản phẩm vào giỏ hàng thành công!";
        //    }
        //    else
        //    {
        //        // Thêm biến thể vào giỏ hàng
        //        var variant = await _dataContext.ProductVariants.FirstOrDefaultAsync(v => v.VariantID == variantId);
        //        if (variant == null)
        //        {
        //            TempData["error"] = "Biến thể sản phẩm không tồn tại!";
        //            return Redirect(Request.Headers["Referer"].ToString());
        //        }

        //        // Lấy giỏ hàng từ session
        //        List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

        //        // Kiểm tra xem biến thể này đã có trong giỏ hàng chưa
        //        var cartItem = cart.FirstOrDefault(c => c.VariantId == variantId);
        //        if (cartItem == null)
        //        {
        //            // Nếu chưa có, thêm biến thể vào giỏ hàng
        //            cart.Add(new CartItemModel(variant, _dataContext)); // Dùng constructor CartItemModel với AppDBContext
        //        }
        //        else
        //        {
        //            // Nếu đã có trong giỏ hàng, chỉ cần tăng số lượng
        //            cartItem.Quantity += quantity;
        //        }

        //        // Lưu lại giỏ hàng vào session
        //        HttpContext.Session.SetJson("Cart", cart);
        //        TempData["success"] = "Biến thể sản phẩm đã được thêm vào giỏ hàng!";
        //    }

        //    // Chuyển hướng người dùng về trang trước đó
        //    return Redirect(Request.Headers["Referer"].ToString());
        //}


        public async Task<IActionResult> Decrease(int id, int? variantId = null)
        {
            // Lấy giỏ hàng từ session
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            if (variantId.HasValue)
            {
                // Tìm sản phẩm biến thể trong giỏ hàng và giảm số lượng
                var cartItem = cart.FirstOrDefault(c => c.VariantId == variantId);
                if (cartItem != null && cartItem.Quantity > 1)
                {
                    cartItem.Quantity--; // Giảm số lượng của biến thể
                }
                else
                {
                    // Nếu số lượng bằng 1, xóa biến thể khỏi giỏ hàng
                    cart.RemoveAll(p => p.VariantId == variantId);
                }
            }
            else
            {
                // Tìm sản phẩm chính trong giỏ hàng và giảm số lượng
                var cartItem = cart.FirstOrDefault(c => c.ProductId == id);
                if (cartItem != null && cartItem.Quantity > 1)
                {
                    cartItem.Quantity--; // Giảm số lượng của sản phẩm chính
                }
                else
                {
                    // Nếu số lượng bằng 1, xóa sản phẩm chính khỏi giỏ hàng
                    cart.RemoveAll(p => p.ProductId == id);
                }
            }

            // Lưu giỏ hàng vào session
            if (cart.Count == 0)
            {
                HttpContext.Session.Remove("Cart"); // Nếu giỏ hàng trống thì xóa khỏi session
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
            // Lấy giỏ hàng từ session
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            if (variantId.HasValue)
            {
                // Tìm sản phẩm biến thể trong giỏ hàng và tăng số lượng
                var cartItem = cart.FirstOrDefault(c => c.VariantId == variantId);
                if (cartItem != null)
                {
                    cartItem.Quantity++; // Tăng số lượng của biến thể
                }
            }
            else
            {
                // Tìm sản phẩm chính trong giỏ hàng và tăng số lượng
                var cartItem = cart.FirstOrDefault(c => c.ProductId == id);
                if (cartItem != null)
                {
                    cartItem.Quantity++; // Tăng số lượng của sản phẩm chính
                }
            }

            // Lưu giỏ hàng vào session
            HttpContext.Session.SetJson("Cart", cart);

            TempData["success"] = "Tăng số lượng sản phẩm thành công";

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Remove(int id, int? variantId = null)
        {
            // Lấy giỏ hàng từ session
            List<CartItemModel> cart = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            if (variantId.HasValue)
            {
                // Tìm và xóa biến thể theo ProductId và VariantId
                var cartItem = cart.FirstOrDefault(p => p.ProductId == id && p.VariantId == variantId);
                if (cartItem != null)
                {
                    cart.Remove(cartItem); // Xóa đúng biến thể
                }
            }
            else
            {
                // Tìm và xóa sản phẩm chính theo ProductId (không có variantId)
                var cartItem = cart.FirstOrDefault(p => p.ProductId == id && p.VariantId == null);
                if (cartItem != null)
                {
                    cart.Remove(cartItem); // Xóa đúng sản phẩm chính
                }
            }

            // Lưu lại giỏ hàng vào session sau khi xóa sản phẩm
            if (cart.Count == 0)
            {
                HttpContext.Session.Remove("Cart"); // Nếu giỏ hàng trống thì xóa khỏi session
            }
            else
            {
                HttpContext.Session.SetJson("Cart", cart); // Lưu lại giỏ hàng đã được cập nhật
            }

            TempData["success"] = "Sản phẩm đã bị xóa khỏi giỏ hàng";

            return RedirectToAction("Index"); // Quay lại trang giỏ hàng
        }



        public async Task<IActionResult> Clear()
        {
            HttpContext.Session.Remove("Cart");
            TempData["success"] = "Đã xóa toàn bộ giỏ hàng";
            return RedirectToAction("Index");
        }


        
		[HttpGet]
		[Route("Cart/DeleteShipping")]
		public IActionResult DeleteShipping()
		{
			Response.Cookies.Delete("ShippingPrice");
			return RedirectToAction("Index","Cart");
		}


        public IActionResult Checkout()
        {
            var cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            // Lấy thông tin từ user nếu có đăng nhập
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = _userManager.Users.FirstOrDefault(u => u.Id == userId);
            string phoneNumber = user?.PhoneNumber ?? "";
            string address = user?.Address ?? "";

            var cartVM = new CartItemViewModel
            {
                CartItems = cartItems,
                PhoneNumber = phoneNumber,
                Address = address,
                GrandTotal = cartItems.Sum(x => x.Quantity * x.Price)
            };

            return View(cartVM);
        }






    }
}
