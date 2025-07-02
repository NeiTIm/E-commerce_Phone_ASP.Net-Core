using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Category/Index
        public IActionResult Index()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        // GET: Admin/Category/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Category/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CategoryModel category)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra tên danh mục đã tồn tại chưa
                var existingCategoryName = await _context.Categories
                    .FirstOrDefaultAsync(c => c.Name.ToLower() == category.Name.ToLower());
                if (existingCategoryName != null)
                {
                    ModelState.AddModelError("Name", "Tên danh mục này đã tồn tại.");
                    return View(category);
                }

                // Tạo slug từ tên danh mục
                category.Slug = category.Name.Replace(" ", "-").ToLower();

                // Cập nhật thời gian tạo và cập nhật
                category.DateCreated = DateTime.Now;
                category.DateUpdated = DateTime.Now;

                _context.Add(category);
                await _context.SaveChangesAsync();

                TempData["success"] = "Thêm danh mục thành công";
                return RedirectToAction(nameof(Index));
            }

            TempData["error"] = "Có lỗi xảy ra!";
            return View(category);
        }

        // GET: Admin/Category/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: Admin/Category/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CategoryModel category)
        {
            if (id != category.CategoryID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Kiểm tra tên danh mục đã tồn tại chưa (trừ danh mục hiện tại)
                var existingCategoryName = await _context.Categories
                    .FirstOrDefaultAsync(c => c.Name.ToLower() == category.Name.ToLower() && c.CategoryID != id);
                if (existingCategoryName != null)
                {
                    ModelState.AddModelError("Name", "Tên danh mục này đã tồn tại.");
                    return View(category);
                }

                try
                {
                    // Tạo slug từ tên danh mục
                    category.Slug = category.Name.Replace(" ", "-").ToLower();

                    // Cập nhật thời gian cập nhật
                    category.DateUpdated = DateTime.Now;

                    // Giữ nguyên DateCreated
                    var existingCategory = await _context.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.CategoryID == id);
                    if (existingCategory != null)
                    {
                        category.DateCreated = existingCategory.DateCreated;  // Giữ nguyên DateCreated
                    }

                    _context.Entry(category).State = EntityState.Modified;
                    await _context.SaveChangesAsync();

                    TempData["success"] = "Cập nhật danh mục thành công!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Categories.Any(e => e.CategoryID == category.CategoryID))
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
            return View(category);
        }

        // GET: Admin/Category/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // POST: Admin/Category/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
                TempData["success"] = "Danh mục đã xóa thành công!";
            }
            else
            {
                TempData["error"] = "Không tìm thấy danh mục để xóa!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
