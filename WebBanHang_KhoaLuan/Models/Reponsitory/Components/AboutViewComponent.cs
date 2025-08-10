using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebBanHang_KhoaLuan.Models.Reponsitory.Components
{
    
        public class AboutViewComponent : ViewComponent
        {
            private readonly AppDbContext _context;

            public AboutViewComponent(AppDbContext context)
            {
                _context = context;
            }

            public async Task<IViewComponentResult> InvokeAsync()
            {
                var storeInfo = await _context.StoreInfos
                    .Include(s => s.Commitments)
                    .FirstOrDefaultAsync();

                return View(storeInfo);
            }
        }
    
}
