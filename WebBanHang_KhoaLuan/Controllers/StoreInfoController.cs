using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class StoreInfoController : Controller
    {
        private readonly AppDbContext _context;

        public StoreInfoController(AppDbContext context)
        {
            _context = context;
        }

        // Action trả về partial view
        public async Task<IActionResult> AboutPartial()
        {
            var storeInfo = await _context.StoreInfos
                .Include(s => s.Commitments)
                .FirstOrDefaultAsync();

            return PartialView("_AboutPartial", storeInfo);
        }
    }
}
