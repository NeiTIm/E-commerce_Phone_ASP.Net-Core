using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using WebBanHang_KhoaLuan.Areas.Admin.Models.ViewModel;
using WebBanHang_KhoaLuan.Models.Reponsitory;
using Microsoft.AspNetCore.Authorization;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class VoucherController : Controller
    {
        private readonly AppDbContext _context;

        public VoucherController(AppDbContext context)
        {
            _context = context;
        }
        // GET: Voucher
        public async Task<IActionResult> Index()
        {
            var vouchers = await _context.Vouchers.ToListAsync();
            return View(vouchers);
        }

        // GET: Voucher/Create
        public async Task<IActionResult> Create()
        {
            var vm = new VoucherEditViewModel
            {
                Voucher = new VoucherModel(),
                AllProducts = await _context.Products.ToListAsync(),
                SelectedProductIds = new List<int>()
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(VoucherEditViewModel vm)
        {
            // Kiểm tra ModelState trước khi thực hiện thao tác
            if (!ModelState.IsValid)
            {
                // Lưu voucher
                _context.Vouchers.Add(vm.Voucher);
                await _context.SaveChangesAsync();

                // Kiểm tra xem có sản phẩm nào được chọn hay không
                if (vm.SelectedProductIds != null && vm.SelectedProductIds.Any())
                {
                    foreach (var productId in vm.SelectedProductIds)
                    {
                        // Thêm các sản phẩm vào voucher
                        _context.VoucherProducts.Add(new VoucherProductModel
                        {
                            VoucherID = vm.Voucher.VoucherID,
                            ProductID = productId
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                // Redirect về trang danh sách hoặc trang khác sau khi lưu thành công
                return RedirectToAction(nameof(Index));
            }

            // Nếu Model không hợp lệ, load lại danh sách sản phẩm và gửi về View
            vm.AllProducts = await _context.Products.ToListAsync();

            // Debug lỗi ModelState
            var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
            var errorMessage = string.Join("; ", errors);
            Console.WriteLine("ModelState errors: " + errorMessage);

            return View(vm);
        }




        // GET: Voucher/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher == null) return NotFound();

            var selectedProductIds = await _context.VoucherProducts
                .Where(vp => vp.VoucherID == id)
                .Select(vp => vp.ProductID)
                .ToListAsync();

            var vm = new VoucherEditViewModel
            {
                Voucher = voucher,
                AllProducts = await _context.Products.ToListAsync(),
                SelectedProductIds = selectedProductIds
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, VoucherEditViewModel vm)
        {
            if (id != vm.Voucher.VoucherID) return NotFound();

            if (!ModelState.IsValid)
            {
                try
                {
                    _context.Update(vm.Voucher);
                    await _context.SaveChangesAsync();

                    // Cập nhật VoucherProduct: Xóa hết rồi thêm lại
                    var existing = _context.VoucherProducts.Where(vp => vp.VoucherID == id);
                    _context.VoucherProducts.RemoveRange(existing);
                    await _context.SaveChangesAsync();

                    if (vm.SelectedProductIds != null)
                    {
                        foreach (var productId in vm.SelectedProductIds)
                        {
                            _context.VoucherProducts.Add(new VoucherProductModel
                            {
                                VoucherID = id,
                                ProductID = productId
                            });
                        }
                        await _context.SaveChangesAsync();
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Vouchers.Any(e => e.VoucherID == id))
                        return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            vm.AllProducts = await _context.Products.ToListAsync();
            return View(vm);
        }


        // GET: Voucher/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var voucher = await _context.Vouchers.FirstOrDefaultAsync(m => m.VoucherID == id);
            if (voucher == null) return NotFound();

            return View(voucher);
        }

        // POST: Voucher/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var voucher = await _context.Vouchers.FindAsync(id);
            if (voucher != null)
            {
                _context.Vouchers.Remove(voucher);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
