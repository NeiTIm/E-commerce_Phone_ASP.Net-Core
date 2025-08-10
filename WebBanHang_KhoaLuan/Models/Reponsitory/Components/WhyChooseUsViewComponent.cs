using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;

namespace WebBanHang_KhoaLuan.Models.Reponsitory.Components
{
    public class WhyChooseUsViewComponent : ViewComponent
    {
        private readonly AppDbContext _context;

        public WhyChooseUsViewComponent(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var items = await _context.WhyChooseUs
                .OrderBy(x => x.Id) // nếu muốn giữ đúng thứ tự hiển thị
                .ToListAsync();

            return View(items); // Views/Shared/Components/WhyChooseUs/Default.cshtml
        }
    }
}
