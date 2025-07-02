using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using Microsoft.AspNetCore.Authorization;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]

    [Authorize(Roles = "Admin")] // Chỉ cho phép người dùng có vai trò Admin
    public class ProductSpecificationController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnviroment;
        private readonly UserManager<AppUserModel> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public ProductSpecificationController(AppDbContext context, IWebHostEnvironment webHostEnvironment, UserManager<AppUserModel> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _webHostEnviroment = webHostEnvironment;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index(int pg = 1)
        {
            // Lấy danh sách sản phẩm từ cơ sở dữ liệu, bao gồm Category và Brand
            var products = _context.Products
                                       .OrderByDescending(p => p.ProductID) // Sắp xếp sản phẩm theo ProductID giảm dần
                                       .Include(p => p.ProductBatteries)
                                       .Include(p => p.ProductCameras)
                                       .Include(p => p.ProductPerformances)
                                       .Include(p => p.ProductSpecialFeatures);
            return View(products);
        }
      
        [HttpGet]
        public async Task<IActionResult> EditPerformance(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductPerformances)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> EditPerformance(int id, List<ProductPerformanceModel> performances)
        {
            var existing = await _context.ProductPerformances.Where(p => p.ProductID == id).ToListAsync();
            _context.ProductPerformances.RemoveRange(existing);
            await _context.ProductPerformances.AddRangeAsync(performances);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditBattery(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductBatteries)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> EditBattery(int id, List<ProductBatteryModel> batteries)
        {
            var existing = await _context.ProductBatteries.Where(p => p.ProductID == id).ToListAsync();
            _context.ProductBatteries.RemoveRange(existing);
            await _context.ProductBatteries.AddRangeAsync(batteries);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditCamera(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductCameras)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> EditCamera(int id, List<ProductCameraModel> cameras)
        {
            var existing = await _context.ProductCameras.Where(p => p.ProductID == id).ToListAsync();
            _context.ProductCameras.RemoveRange(existing);
            await _context.ProductCameras.AddRangeAsync(cameras);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> EditSpecialFeatures(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductSpecialFeatures)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> EditSpecialFeatures(int id, List<ProductSpecialFeaturesModel> features)
        {
            var existing = await _context.ProductSpecialFeatures.Where(p => p.ProductID == id).ToListAsync();
            _context.ProductSpecialFeatures.RemoveRange(existing);
            await _context.ProductSpecialFeatures.AddRangeAsync(features);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        //[HttpGet]
        //public async Task<IActionResult> DetailsPerformance(int id)
        //{
        //    var product = await _context.Products
        //        .Include(p => p.ProductPerformances)
        //        .FirstOrDefaultAsync(p => p.ProductID == id);

        //    if (product == null) return NotFound();
        //    return View(product);
        //}

        //[HttpGet]
        //public async Task<IActionResult> DetailsBattery(int id)
        //{
        //    var product = await _context.Products
        //        .Include(p => p.ProductBatteries)
        //        .FirstOrDefaultAsync(p => p.ProductID == id);

        //    if (product == null) return NotFound();
        //    return View(product);
        //}
        [HttpGet]
        public async Task<IActionResult> DetailsPerformance(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductPerformances)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null) return NotFound();
            return PartialView("Partials/_PerformanceDetailsPartial", product);
        }

        [HttpGet]
        public async Task<IActionResult> DetailsBattery(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductBatteries)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null) return NotFound();
            return PartialView("Partials/_BatteryDetailsPartial", product);
        }
        [HttpGet]
        public async Task<IActionResult> DetailsCamera(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductCameras)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null) return NotFound();
            return PartialView("Partials/_CameraDetailsPartial", product);
        }
        [HttpGet]
        public async Task<IActionResult> DetailsFeatures(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductSpecialFeatures)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null) return NotFound();
            return PartialView("Partials/_FeaturesDetailsPartial", product);
        }




    }
}
