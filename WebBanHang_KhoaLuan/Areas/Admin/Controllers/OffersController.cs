using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;
using Microsoft.AspNetCore.Authorization;
using WebBanHang_KhoaLuan.Areas.Admin.Models.ViewModel;

namespace WebBanHang_KhoaLuan.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] 
    public class OffersController : Controller
    {
        private readonly AppDbContext _context;

        public OffersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Offers
       public async Task<IActionResult> Index()
        {
            var model = new OffersIndexViewModel
            {
                Offers = await _context.Offers.ToListAsync(),
                SpecialOffers = await _context.SpecialOffers.ToListAsync()
            };

            return View(model);
        }


        // GET: Offers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Offers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OfferModel offerModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(offerModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(offerModel);
        }

        // GET: Offers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var offer = await _context.Offers.FindAsync(id);
            if (offer == null) return NotFound();

            return View(offer);
        }

        // POST: Offers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OfferModel offerModel)
        {
            if (id != offerModel.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(offerModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Offers.Any(e => e.Id == offerModel.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(offerModel);
        }

        // GET: Offers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var offer = await _context.Offers.FirstOrDefaultAsync(m => m.Id == id);
            if (offer == null) return NotFound();

            return View(offer);
        }

        // POST: Offers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var offer = await _context.Offers.FindAsync(id);
            if (offer != null)
            {
                _context.Offers.Remove(offer);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        // GET: Admin/SpecialOffers/Create
        public IActionResult CreateSpecialOffer()
        {
            return View();
        }

        // POST: Admin/SpecialOffers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSpecialOffer(SpecialOfferModel offer)
        {
            if (ModelState.IsValid)
            {
                _context.SpecialOffers.Add(offer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(offer);
        }

        // GET: Admin/SpecialOffers/Edit/5
        public async Task<IActionResult> EditSpecialOffer(int? id)
        {
            if (id == null) return NotFound();

            var offer = await _context.SpecialOffers.FindAsync(id);
            if (offer == null) return NotFound();

            return View(offer);
        }

        // POST: Admin/SpecialOffers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSpecialOffer(int id, SpecialOfferModel offer)
        {
            if (id != offer.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(offer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.SpecialOffers.Any(e => e.Id == offer.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(offer);
        }

        // GET: Admin/SpecialOffers/Delete/5
        public async Task<IActionResult> DeleteSpecialOffer(int? id)
        {
            if (id == null) return NotFound();

            var offer = await _context.SpecialOffers.FirstOrDefaultAsync(o => o.Id == id);
            if (offer == null) return NotFound();

            return View(offer);
        }

        // POST: Admin/SpecialOffers/Delete/5
        [HttpPost, ActionName("DeleteSpecialOffer")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmedSpecialOffer(int id)
        {
            var offer = await _context.SpecialOffers.FindAsync(id);
            if (offer != null)
            {
                _context.SpecialOffers.Remove(offer);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
