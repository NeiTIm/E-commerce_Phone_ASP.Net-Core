using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanDT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Employee")]
    public class SliderController : Controller
    {
        private readonly AppDbContext _dataContext;
        private readonly IWebHostEnvironment _webHostEnviroment;

        public SliderController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _dataContext = context;
            _webHostEnviroment = webHostEnvironment;
        }

        // GET: Slider
        public async Task<IActionResult> Index()
        {
            var sliders = await _dataContext.Sliders
                .OrderByDescending(p => p.Id)
                .ToListAsync();

            return View(sliders);
        }


        // GET: Slider/Create
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SliderModel slider)
        {
            if (!ModelState.IsValid)
            {
                try
                {
                    if (slider.ImageUpload != null)
                    {
                        string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/slider");
                        Directory.CreateDirectory(uploadDir); // tạo thư mục nếu chưa có

                        // 1. Lấy tên gốc (không chứa extension)
                        var originalFileName = Path.GetFileNameWithoutExtension(slider.ImageUpload.FileName);

                        // 2. Làm sạch tên file (bỏ ký tự đặc biệt, khoảng trắng)
                        string cleanedName = string.Concat(originalFileName
                            .Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_'))
                            .ToLower();

                        // 3. Nối với ngày giờ và Guid rút gọn
                        string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                        string shortGuid = Guid.NewGuid().ToString("N").Substring(0, 8);

                        // 4. Kết hợp lại
                        string imageName = $"{cleanedName}-{timeStamp}-{shortGuid}{Path.GetExtension(slider.ImageUpload.FileName)}";

                        string filePath = Path.Combine(uploadDir, imageName);

                        using (FileStream fs = new FileStream(filePath, FileMode.Create))
                        {
                            await slider.ImageUpload.CopyToAsync(fs);
                        }

                        slider.Image = imageName;
                    }

                    slider.Status ??= 1; // Mặc định đang hoạt động nếu không set
                    _dataContext.Add(slider);
                    await _dataContext.SaveChangesAsync();

                    TempData["success"] = " Thêm slider thành công";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["error"] = "❌ Lỗi khi lưu slider: " + ex.Message;
                    return View(slider);
                }
            }

            // Nếu ModelState không hợp lệ
            List<string> errors = new List<string>();

            foreach (var state in ModelState)
            {
                foreach (var error in state.Value.Errors)
                {
                    errors.Add($"<strong>{state.Key}</strong>: {error.ErrorMessage}");
                }
            }

            string errorMessage = string.Join("<br/>", errors);
            TempData["error"] = $"❌ Model có lỗi:<br/>{errorMessage}";

            return View(slider);
        }


        // GET: Slider/Edit
        public async Task<IActionResult> Edit(int Id)
        {
            SliderModel slider = await _dataContext.Sliders.FindAsync(Id);
            if (slider == null)
            {
                return NotFound();
            }
            return View(slider);
        }

        // POST: Slider/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(SliderModel slider)
        {
            var existingSlider = await _dataContext.Sliders.FindAsync(slider.Id);
            if (existingSlider == null) return NotFound();

            if (!ModelState.IsValid)
            {
                if (slider.ImageUpload != null)
                {
                    string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/slider");
                    Directory.CreateDirectory(uploadDir);
                    // 1. Lấy tên gốc (không chứa extension)
                    var originalFileName = Path.GetFileNameWithoutExtension(slider.ImageUpload.FileName);

                    // 2. Làm sạch tên file (bỏ ký tự đặc biệt, khoảng trắng)
                    string cleanedName = string.Concat(originalFileName
                        .Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_'))
                        .ToLower();

                    // 3. Nối với ngày giờ và Guid rút gọn
                    string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    string shortGuid = Guid.NewGuid().ToString("N").Substring(0, 8);

                    // 4. Kết hợp lại
                    string imageName = $"{cleanedName}-{timeStamp}-{shortGuid}{Path.GetExtension(slider.ImageUpload.FileName)}";

                    string filePath = Path.Combine(uploadDir, imageName);

                    string oldImagePath = Path.Combine(uploadDir, existingSlider.Image ?? "");
                    if (System.IO.File.Exists(oldImagePath))
                        System.IO.File.Delete(oldImagePath);

                    using (FileStream fs = new FileStream(filePath, FileMode.Create))
                    {
                        await slider.ImageUpload.CopyToAsync(fs);
                    }

                    existingSlider.Image = imageName;
                }

                // Cập nhật các trường
                existingSlider.Name = slider.Name;
                existingSlider.Description = slider.Description;
                existingSlider.Status = slider.Status;
                existingSlider.Link = slider.Link;
                existingSlider.StartDate = slider.StartDate;
                existingSlider.EndDate = slider.EndDate;

                // Tự động set Status = 0 nếu quá hạn
                if (slider.EndDate.HasValue && slider.EndDate.Value < DateTime.Now)
                {
                    existingSlider.Status = 0;
                }

                _dataContext.Update(existingSlider);
                await _dataContext.SaveChangesAsync();
                TempData["success"] = "Cập nhật slider thành công";
                return RedirectToAction("Index");
            }

            TempData["error"] = "Model có lỗi";
            return View(slider);
        }

        // GET: Slider/Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int Id)
        {
            var slider = await _dataContext.Sliders.FindAsync(Id);
            if (slider == null) return NotFound();

            string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/slider");
            string oldImagePath = Path.Combine(uploadDir, slider.Image ?? "");
            if (System.IO.File.Exists(oldImagePath))
                System.IO.File.Delete(oldImagePath);

            _dataContext.Sliders.Remove(slider);
            await _dataContext.SaveChangesAsync();
            TempData["error"] = "Slider đã được xóa";
            return RedirectToAction("Index");
        }
    }
}
