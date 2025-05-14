using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;
using System.Globalization;
using WebBanHang_KhoaLuan.Models.Repository;
using WebBanHang_KhoaLuan.Models;

namespace WebBanHang_KhoaLuan.Controllers
{
	public class BrandController : Controller
	{
		private readonly AppDbContext _dataContext;
		public BrandController(AppDbContext context)
		{
			_dataContext = context;
		}
        public async Task<IActionResult> Index(string Slug = "", string sort_by = "", string startprice = "", string endprice = "")
        {
            BrandModel brand = _dataContext.Brands.Where(p => p.Slug == Slug).FirstOrDefault();
            if (brand == null) return RedirectToAction("Index");
            var productsByBrand = _dataContext.Products.Where(p => p.BrandID == brand.BrandID);
            ViewBag.Slug = Slug;
            //lấy tất cả các sản phẩm
            var count = await productsByBrand.CountAsync();
            if (count > 0)
            {
                if (sort_by == "price_increase")
                {
                    productsByBrand = productsByBrand.OrderBy(p => p.Price);
                }
                else if (sort_by == "price_decrease")
                {
                    productsByBrand = productsByBrand.OrderByDescending(p => p.Price);
                }
                else if (sort_by == "price_newest")
                {
                    productsByBrand = productsByBrand.OrderByDescending(p => p.ProductID);
                }
                else if (sort_by == "price_oldest")
                {
                    productsByBrand = productsByBrand.OrderBy(p => p.ProductID);
                }
                else if (startprice != "" && endprice != "")
                {
                    decimal startPriceValue;
                    decimal endPriceValue;
                    if (decimal.TryParse(startprice, out startPriceValue) && decimal.TryParse(endprice, out endPriceValue))
                    {
                        productsByBrand = productsByBrand.Where(p => p.Price >= startPriceValue && p.Price <= endPriceValue);
                    }
                    else
                    {
                        productsByBrand = productsByBrand.OrderByDescending(p => p.ProductID);
                    }
                }
                else
                {
                    productsByBrand = productsByBrand.OrderByDescending(p => p.ProductID);
                }

            }
            return View(await productsByBrand.ToListAsync());
        }
    }
}
