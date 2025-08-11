using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebBanHang_KhoaLuan.Models.Reponsitory.Components
{
    public class FooterInfoViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public FooterInfoViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var footerInfo = await _context.FooterInfos.FirstOrDefaultAsync();
            return View(footerInfo);
        }
    }
}
