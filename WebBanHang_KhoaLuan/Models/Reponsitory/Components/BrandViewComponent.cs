using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Models.Repository.Components
{
	public class BrandViewComponent : ViewComponent
	{
		private readonly AppDbContext _dataContext;
		public BrandViewComponent(AppDbContext context)
		{
			_dataContext = context;
		}
        // Phương thức trả về dữ liệu cho view "Default"
        public async Task<IViewComponentResult> InvokeAsync(string method = "Default")
        {
            if (method == "DefaultBrandProductDropdown")
            {
                var allBrands = await _dataContext.Brands.ToListAsync();
                return View("DefaultBrandProductDropdown", allBrands); // Gọi view DefaultBrandProductDropdown
            }

            var brands = await _dataContext.Brands.ToListAsync();
            return View("Default", brands); // Gọi view Default
        }
    }
}
