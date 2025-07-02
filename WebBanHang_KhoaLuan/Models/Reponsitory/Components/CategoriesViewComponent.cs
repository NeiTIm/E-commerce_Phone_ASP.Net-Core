using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Models.Repository.Component
{
	public class CategoriesViewComponent : ViewComponent
	{
		private readonly AppDbContext _dataContext;
		public CategoriesViewComponent(AppDbContext context)
		{
			_dataContext = context;
		}
        // Phương thức trả về dữ liệu cho view "Default"
        public async Task<IViewComponentResult> InvokeAsync(string method = "Default")
        {
            if (method == "DefaultCategoryProductDropdown")
            {
                var allCategories = await _dataContext.Categories.ToListAsync();
                return View("DefaultCategoryProductDropdown", allCategories); // Gọi view DefaultCategoryProductDropdown
            }

            var categories = await _dataContext.Categories.ToListAsync();
            return View("Default", categories); // Gọi view Default
        }

    }
}
