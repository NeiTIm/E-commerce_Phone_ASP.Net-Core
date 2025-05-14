using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models.Repository;

namespace WebBanHang_KhoaLuan.Models.Repository.Component
{
	public class CategoriesViewComponent : ViewComponent
	{
		private readonly AppDbContext _dataContext;
		public CategoriesViewComponent(AppDbContext context)
		{
			_dataContext = context;
		}
		public async Task<IViewComponentResult> InvokeAsync() => View(await _dataContext.Categories.ToListAsync());
		
	}
}
