using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    [Route("Admin/[controller]")]
    public class StoreInfoController : Controller
    {
        private readonly AppDbContext _context;

        public StoreInfoController(AppDbContext context)
        {
            _context = context;
        }

        // Danh sách StoreInfo
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var storeInfos = await _context.StoreInfos
                .Include(s => s.Commitments)
                .OrderBy(s => s.CreatedDate)
                .ToListAsync();
            return View(storeInfos);
        }

        // Tạo mới StoreInfo
        [HttpGet("Create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StoreInfoModel storeInfo)
        {
            if (ModelState.IsValid)
            {
                storeInfo.Id = Guid.NewGuid();
                storeInfo.CreatedDate = DateTime.Now;
                _context.Add(storeInfo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(storeInfo);
        }

        // Chỉnh sửa StoreInfo
        [HttpGet("Edit/{id}")]
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var storeInfo = await _context.StoreInfos
                .Include(s => s.Commitments)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (storeInfo == null)
            {
                return NotFound();
            }

            return View(storeInfo);
        }

        [HttpPost("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, StoreInfoModel storeInfo)
        {
            if (id != storeInfo.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                try
                {
                    storeInfo.UpdatedDate = DateTime.Now;
                    storeInfo.CreatedDate = storeInfo.CreatedDate == default ? DateTime.Now : storeInfo.CreatedDate; // Giữ nguyên CreatedDate nếu đã có
                    _context.Update(storeInfo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StoreInfoExists(storeInfo.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(storeInfo);
        }

        // Xóa StoreInfo
        [HttpGet("Delete/{id}")]
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var storeInfo = await _context.StoreInfos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (storeInfo == null)
            {
                return NotFound();
            }

            return View(storeInfo);
        }

        [HttpPost("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var storeInfo = await _context.StoreInfos.FindAsync(id);
            if (storeInfo != null)
            {
                // Xóa các commitments liên quan trước
                var commitments = await _context.Commitments
                    .Where(c => c.StoreInfoId == id)
                    .ToListAsync();
                _context.Commitments.RemoveRange(commitments);

                _context.StoreInfos.Remove(storeInfo);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // CRUD cho Commitments
        [HttpGet("Commitment/Create/{storeInfoId}")]
        [Route("Admin/StoreInfo/Commitment/Create/{storeInfoId}")]
        public IActionResult CreateCommitment(Guid storeInfoId)
        {
            var model = new CommitmentModel
            {
                StoreInfoId = storeInfoId
            };
            return View(model);
        }

        [HttpPost]
        [Route("Admin/StoreInfo/Commitment/Create/{storeInfoId}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCommitment([Bind("StoreInfoId,Icon,Title,Detail,DisplayOrder")] CommitmentModel commitment)
        {
            if (!ModelState.IsValid)
            {
                commitment.Id = Guid.NewGuid();
                _context.Add(commitment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Edit), new { id = commitment.StoreInfoId });
            }
            return View(commitment); 
        }

        [HttpGet("Commitment/Edit/{id}")]
        public async Task<IActionResult> EditCommitment(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var commitment = await _context.Commitments.FindAsync(id);
            if (commitment == null)
            {
                return NotFound();
            }
            return View(commitment);
        }

        [HttpPost("Commitment/Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCommitment(Guid id, [Bind("Id,StoreInfoId,Icon,Title,Detail,DisplayOrder")] CommitmentModel commitment)
        {
            if (id != commitment.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                try
                {
                    _context.Update(commitment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CommitmentExists(commitment.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Edit), new { id = commitment.StoreInfoId });
            }
            return View(commitment);
        }
        [HttpGet("Commitment/Delete/{id}")]
        public async Task<IActionResult> DeleteCommitment(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var commitment = await _context.Commitments
                .Include(c => c.StoreInfo)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (commitment == null)
            {
                return NotFound();
            }

            return View(commitment);
        }

        [HttpPost("Commitment/Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCommitmentConfirmed(Guid id)
        {
            var commitment = await _context.Commitments.FindAsync(id);
            if (commitment != null)
            {
                var storeInfoId = commitment.StoreInfoId;
                _context.Commitments.Remove(commitment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Edit), new { id = storeInfoId });
            }
            return RedirectToAction(nameof(Index));
        }

        private bool StoreInfoExists(Guid id)
        {
            return _context.StoreInfos.Any(e => e.Id == id);
        }

        private bool CommitmentExists(Guid id)
        {
            return _context.Commitments.Any(e => e.Id == id);
        }
    }
}