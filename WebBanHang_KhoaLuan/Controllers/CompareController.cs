using Microsoft.AspNetCore.Mvc;
using WebBanHang_KhoaLuan.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class CompareController : Controller
    {
        private readonly AppDbContext _context;

        public CompareController(AppDbContext context)
        {
            _context = context;
        }

        private string GetCompareSessionId()
        {
            if (HttpContext.Session.GetString("CompareSessionId") == null)
            {
                string sessionId = Guid.NewGuid().ToString();
                HttpContext.Session.SetString("CompareSessionId", sessionId);
            }
            return HttpContext.Session.GetString("CompareSessionId");
        }

        [HttpPost]
        public IActionResult AddToCompare(int productId, string userId)
        {
            string sessionId = GetCompareSessionId();

            bool exists = _context.Compare.Any(c =>
                c.ProductId == productId &&
                ((userId != null && c.UserId == userId) || (userId == null && c.SessionId == sessionId)));

            if (!exists)
            {
                var compareItem = new CompareModel
                {
                    ProductId = productId,
                    UserId = userId,
                    SessionId = userId == null ? sessionId : null
                };
                _context.Compare.Add(compareItem);
                _context.SaveChanges();
            }
            TempData["success"] = "Sản phẩm đã được thêm vào danh sách so sánh thành công!";
            return RedirectToAction("Index", "Compare"); // hoặc RedirectToAction("Index", "Product") tuỳ vị trí bạn đặt nút
        }


       

        public IActionResult Index()
        {
            string userId = User.Identity.IsAuthenticated ? User.FindFirst(ClaimTypes.NameIdentifier)?.Value : null;

            string sessionId = GetCompareSessionId();

            var compareList = _context.Compare
                .Include(c => c.Product)
                .Include(c => c.User)
                .Include(c => c.ProductVariant)
                .Include(c => c.Product.ProductBatteries)
                .Include(c => c.Product.ProductCameras)
                .Include(c => c.Product.ProductSpecialFeatures)
                .Include(c => c.Product.ProductPerformances)
                .Include(c => c.Product.Brand)
                .Where(c => (userId != null && c.UserId == userId) || (userId == null && c.SessionId == sessionId))
                .Select(c => c.Product)
                .Distinct()
                .ToList();

            return View(compareList);
        }

        [HttpPost]
        public IActionResult RemoveFromCompare(int productId)
        {
            string userId = User.Identity.IsAuthenticated ? User.FindFirst(ClaimTypes.NameIdentifier)?.Value : null;
            string sessionId = GetCompareSessionId();

            var itemToRemove = _context.Compare.FirstOrDefault(c =>
                c.ProductId == productId &&
                ((userId != null && c.UserId == userId) || (userId == null && c.SessionId == sessionId)));

            if (itemToRemove != null)
            {
                _context.Compare.Remove(itemToRemove);
                _context.SaveChanges();
                TempData["success"] = "Đã xóa sản phẩm khỏi danh sách yêu thích thành công!";
                return Json(new { success = true, message = TempData["success"] });
            }

            return Json(new { success = false, message = "Không tìm thấy sản phẩm cần xóa." });
        }


    }
}
