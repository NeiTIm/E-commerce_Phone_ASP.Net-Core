using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models.Repository;

namespace WebBanHang_KhoaLuan.Models.Repository.Components
{
	public class BrandViewComponent : ViewComponent
	{
		private readonly AppDbContext _dataContext;
		public BrandViewComponent(AppDbContext context)
		{
			_dataContext = context;
		}
		public async Task<IViewComponentResult> InvokeAsync() => View(await _dataContext.Brands.ToListAsync());
	}
}
