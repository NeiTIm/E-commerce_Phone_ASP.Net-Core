using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Migrations;

namespace WebBanHang_KhoaLuan.Models.Reponsitory.Components
{
    public class SpecialOfferViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        // Inject DbContext qua constructor
        public SpecialOfferViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            // Lấy ưu đãi đang hoạt động mới nhất
            var offer = _context.SpecialOffers
                .Where(o => o.IsActive)
                .OrderByDescending(o => o.Id) // ưu tiên ưu đãi mới nhất
                .FirstOrDefault();

            if (offer == null)
            {
                // Không có ưu đãi nào → trả về null hoặc default
                return Content(""); // hoặc trả về View rỗng
            }

            // Lấy tên người dùng nếu đã đăng nhập
            var userName = User.Identity != null && User.Identity.IsAuthenticated
                ? ((ClaimsPrincipal)User).FindFirstValue(ClaimTypes.Name)
                : "Khách";

            ViewData["UserName"] = userName;
            // Tính thời gian còn lại tới 12h đêm
            var now = DateTime.Now;
            var midnight = DateTime.Today.AddDays(1); // 12h đêm hôm nay + 1 ngày = 0h ngày mai
            var remaining = midnight - now;

            ViewData["RemainingTime"] = remaining; // truyền xuống View
            return View(offer);
        }

    }
}
