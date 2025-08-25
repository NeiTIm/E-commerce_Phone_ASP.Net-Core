using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebBanHang_KhoaLuan.Models.Reponsitory.Components
{
    public class OfferViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public OfferViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var offers = await _context.Offers
                .OrderBy(o => o.Id)
                .ToListAsync();

            return View(offers);
        }
    }
}
