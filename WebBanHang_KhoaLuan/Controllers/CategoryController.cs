using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Repository;

namespace WebBanHang_KhoaLuan.Controllers
{
	public class CategoryController : Controller
	{
		private readonly AppDbContext _dataContext;
		public CategoryController(AppDbContext context) 
		{ 
			_dataContext = context;
		}
		public async Task<IActionResult> Index(string Slug = "",string sort_by="",string startprice="",string endprice="")
		{
			

			CategoryModel category= _dataContext.Categories.Where(p=>p.Slug == Slug).FirstOrDefault();
			
			if (category == null) return RedirectToAction("Index");
			var productsByCategory = _dataContext.Products.Where(p => p.CategoryID == category.CategoryID);
			ViewBag.Slug = Slug;

			//lấy tất cả các sản phẩm
			var count = await productsByCategory.CountAsync();
			if (count > 0)
			{
				if (sort_by == "price_increase")
				{
					productsByCategory=productsByCategory.OrderBy(p => p.Price);
				}
				else if (sort_by == "price_decrease")
				{
					productsByCategory = productsByCategory.OrderByDescending(p => p.Price);
				}
				else if (sort_by == "price_newest")
				{
					productsByCategory = productsByCategory.OrderByDescending(p => p.ProductID);
				}
				else if (sort_by == "price_oldest")
				{
					productsByCategory = productsByCategory.OrderBy(p => p.ProductID);
				}
				else if(startprice !=""&&endprice!="")
				{
					decimal startPriceValue;
					decimal endPriceValue;
					if(decimal.TryParse(startprice,out startPriceValue)&& decimal.TryParse(endprice,out endPriceValue))
					{
						productsByCategory = productsByCategory.Where(p => p.Price >= startPriceValue && p.Price <= endPriceValue);
					}
					else
					{
						productsByCategory=productsByCategory.OrderByDescending(p => p.ProductID);
					}
				}

				else
				{
					productsByCategory = productsByCategory.OrderByDescending(p => p.ProductID);
				}
			}
			return View(await productsByCategory.ToListAsync());
		}
	}
}
