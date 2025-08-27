using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class WhyChooseUsController : Controller
    {
        private readonly AppDbContext _context;

        public WhyChooseUsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Admin/WhyChooseUs
        public async Task<IActionResult> Index()
        {
            var items = await _context.WhyChooseUs.OrderBy(x => x.Id).ToListAsync();
            return View(items);
        }

        // GET: Admin/WhyChooseUs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/WhyChooseUs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WhyChooseUsModel model)
        {
            if (ModelState.IsValid)
            {
                _context.WhyChooseUs.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Admin/WhyChooseUs/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.WhyChooseUs.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        // POST: Admin/WhyChooseUs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(WhyChooseUsModel model)
        {
            if (ModelState.IsValid)
            {
                _context.Update(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // GET: Admin/WhyChooseUs/Delete/5
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var item = await _context.WhyChooseUs.FindAsync(id);
        //    if (item == null) return NotFound();
        //    return View(item);
        //}

        // POST: Admin/WhyChooseUs/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    var item = await _context.WhyChooseUs.FindAsync(id);
        //    if (item != null)
        //    {
        //        _context.WhyChooseUs.Remove(item);
        //        await _context.SaveChangesAsync();
        //    }
        //    return RedirectToAction(nameof(Index));
        //}
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = _context.WhyChooseUs.Find(id);
            if (item != null)
            {
                _context.WhyChooseUs.Remove(item);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
