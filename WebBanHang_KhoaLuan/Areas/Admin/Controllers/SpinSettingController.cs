//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using WebBanHang_KhoaLuan.Models;
//using WebBanHang_KhoaLuan.Models.Repository;

//namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    [Authorize(Roles = "Admin")]
//    public class SpinSettingController : Controller
//    {
//        private readonly AppDbContext _context;

//        public SpinSettingController(AppDbContext context)
//        {
//            _context = context;
//        }

//        public IActionResult Index()
//        {
//            var setting = _context.SystemSettings.FirstOrDefault(s => s.Key == "SpinBonusCount");
//            ViewBag.CurrentValue = setting?.Value ?? "3"; // Mặc định là 3 nếu chưa có
//            return View();
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Update(string newSpinCount)
//        {
//            var setting = _context.SystemSettings.FirstOrDefault(s => s.Key == "SpinBonusCount");

//            if (setting != null)
//            {
//                setting.Value = newSpinCount;
//                _context.Update(setting);
//            }
//            else
//            {
//                setting = new SystemSettingModel
//                {
//                    Key = "SpinBonusCount",
//                    Value = newSpinCount
//                };
//                await _context.SystemSettings.AddAsync(setting);
//            }

//            await _context.SaveChangesAsync();
//            TempData["success"] = "Cập nhật số lượt quay thành công!";
//            return RedirectToAction("Index");
//        }
//    }
//}
