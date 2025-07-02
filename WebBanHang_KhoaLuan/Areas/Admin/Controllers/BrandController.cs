using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] // Chỉ cho phép người dùng có vai trò Admin
    public class BrandController : Controller
    {
        private readonly AppDbContext _context;

        public BrandController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Brand/Index
        public IActionResult Index()
        {
            var brands = _context.Brands.ToList();
            return View(brands);
        }

        public IActionResult Create()
        {
            return View(); // Chắc chắn rằng bạn đang trả về view Create với BrandModel hợp lệ
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BrandModel brand)
        {
            if (ModelState.IsValid)//neu tinh trang cua cac model chuan 
            {
                // Kiểm tra tên thương hiệu đã tồn tại chưa
                var existingBrandName = await _context.Brands.FirstOrDefaultAsync(b => b.Name.ToLower() == brand.Name.ToLower());
                if (existingBrandName != null)
                {
                    ModelState.AddModelError("Name", "Tên thương hiệu này đã tồn tại.");
                    return View(brand);
                }
                //them du lieu
                brand.Slug = brand.Name.Replace(" ", "-");
                var slug = await _context.Categories.FirstOrDefaultAsync(p => p.Slug == brand.Slug);
                if (slug != null)
                {
                    ModelState.AddModelError("", "Đã có trong database");
                    return View(brand);
                }

                // Cập nhật thời gian tạo và cập nhật
                brand.DateCreated = DateTime.Now;  // Thời gian tạo
                brand.DateUpdated = DateTime.Now;  // Thời gian cập nhật (khi tạo mới)

                _context.Add(brand);
                await _context.SaveChangesAsync();
                TempData["success"] = "Thêm thương hiệu thành công";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["error"] = "Model có 1 vài thứ đang bị lỗi";
                List<string> errors = new List<string>();
                foreach (var value in ModelState.Values)
                {
                    foreach (var error in value.Errors)
                    {
                        errors.Add(error.ErrorMessage);
                    }
                }
                string errorMassage = string.Join("\n", errors);
                return BadRequest(errorMassage);
            }
            return View(brand);
        }




        // GET: Admin/Brand/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var brand = await _context.Brands.FindAsync(id);
            if (brand == null)
            {
                return NotFound();
            }
            return View(brand);
        }

       
        // POST: Admin/Brand/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BrandModel brand)
        {
            if (id != brand.BrandID)
            {
                return NotFound();  // Kiểm tra xem ID có đúng không
            }

            if (ModelState.IsValid)
            {
                // Kiểm tra tên thương hiệu đã tồn tại chưa
                var existingBrandName = await _context.Brands.FirstOrDefaultAsync(b => b.Name.ToLower() == brand.Name.ToLower());
                if (existingBrandName != null)
                {
                    ModelState.AddModelError("Name", "Tên thương hiệu này đã tồn tại.");
                    return View(brand);
                }
                try
                {
                    // Tạo slug từ tên thương hiệu
                    brand.Slug = brand.Name.Replace(" ", "-").ToLower();

                    // Cập nhật thời gian cập nhật
                    brand.DateUpdated = DateTime.Now;

                    // Giữ nguyên DateCreated
                    var existingBrand = await _context.Brands.AsNoTracking().FirstOrDefaultAsync(b => b.BrandID == id);
                    if (existingBrand != null)
                    {
                        brand.DateCreated = existingBrand.DateCreated;  // Giữ nguyên DateCreated
                    }

                    // Kiểm tra slug có bị trùng với các thương hiệu khác không
                    var existingSlug = await _context.Brands.FirstOrDefaultAsync(p => p.Slug == brand.Slug && p.BrandID != id);
                    if (existingSlug != null)
                    {
                        ModelState.AddModelError("", "Slug này đã tồn tại.");
                        return View(brand);
                    }

                    // Thay vì dùng _context.Update(), sử dụng _context.Entry() để đánh dấu entity là đã thay đổi
                    _context.Entry(brand).State = EntityState.Modified;
                    await _context.SaveChangesAsync();

                    TempData["success"] = "Cập nhật thương hiệu thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Brands.Any(e => e.BrandID == brand.BrandID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            TempData["error"] = "Có lỗi xảy ra!";
            return View(brand);
        }


        // GET: Admin/Brand/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var brand = await _context.Brands.FindAsync(id);
            if (brand == null)
            {
                return NotFound();
            }
            return View(brand);
        }

        // POST: Admin/Brand/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var brand = await _context.Brands.FindAsync(id);
            if (brand != null)
            {
                _context.Brands.Remove(brand);
                await _context.SaveChangesAsync();
                TempData["success"] = "Thương hiệu đã xóa thành công!";
            }
            else
            {
                TempData["error"] = "Không tìm thấy thương hiệu để xóa!";
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
