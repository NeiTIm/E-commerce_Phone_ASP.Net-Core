using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebBanHang_KhoaLuan.Controllers
{
    [Authorize]
    public class ChatViewController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Conversation(string otherUserId)
        {
            ViewData["OtherUserId"] = otherUserId;
            return View();
        }
    }
}
