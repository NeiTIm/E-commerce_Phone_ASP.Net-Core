//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Filters;
//using System.Security.Claims;
//using WebBanHang_KhoaLuan.Models.Reponsitory;

//namespace WebBanHang_KhoaLuan.Controllers
//{
//    public class BaseController : Controller
//    {
//        protected readonly AppDbContext _context;

//        public BaseController(AppDbContext context)
//        {
//            _context = context;
//        }

//        public override void OnActionExecuting(ActionExecutingContext context)
//        {
//            base.OnActionExecuting(context);

//            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
//            if (!string.IsNullOrEmpty(userId))
//            {
//                var count = _context.NotificationUsers
//                            .Where(nu => nu.UserId == userId && !nu.IsRead)
//                            .Count();
//                ViewBag.UnreadCount = count;
//            }
//        }
//    }

//}
