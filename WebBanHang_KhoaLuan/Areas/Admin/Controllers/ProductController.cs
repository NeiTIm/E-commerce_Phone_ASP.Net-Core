using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]

    [Authorize(Roles = "Admin")] // Chỉ cho phép người dùng có vai trò Admin
    public class ProductController : Controller
    {
        private readonly AppDbContext _dataContext;
        private readonly IWebHostEnvironment _webHostEnviroment;
        private readonly UserManager<AppUserModel> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public ProductController(AppDbContext context, IWebHostEnvironment webHostEnvironment, UserManager<AppUserModel> userManager, RoleManager<IdentityRole> roleManager)
        {
            _dataContext = context;
            _webHostEnviroment = webHostEnvironment;
            _userManager = userManager;
            _roleManager = roleManager;
        }

      





        [Route("Admin/Product/AddQuantity/{Id?}")]
        public async Task<IActionResult> AddQuantity(int? Id,
      [Bind("ProductID,Quantity,Reason,SupplierID,CapitalPrice")] InventoryTransactionModel model = null)
        {
            // Bỏ qua ModelState validation cho các trường không binding
            ModelState.Remove("User");
            ModelState.Remove("Product");
            ModelState.Remove("ProductVariant");
            ModelState.Remove("TransactionType");
            ModelState.Remove("EmployeeID");
            ModelState.Remove("TransactionDate");

            // Khai báo biến dùng chung
            Dictionary<string, string> userNames = new Dictionary<string, string>();
            List<InventoryTransactionModel> transactions;

            // Xử lý GET request
            if (HttpContext.Request.Method == "GET")
            {
                if (!Id.HasValue)
                {
                    TempData["error"] = "Thiếu thông tin sản phẩm!";
                    return RedirectToAction("Index");
                }

                var product = await _dataContext.Products.FindAsync(Id.Value);
                if (product == null)
                {
                    TempData["error"] = "Sản phẩm không tồn tại!";
                    return RedirectToAction("Index");
                }

                // Lấy các giao dịch nhập kho liên quan đến sản phẩm
                transactions = await _dataContext.InventoryTransactions
                    .Where(t => t.ProductID == Id.Value && t.TransactionType == "in")
                    .Include(t => t.Supplier)
                    .ToListAsync();

                // Lấy tên người dùng từ bảng Users dựa trên EmployeeID
                foreach (var transaction in transactions)
                {
                    var user = await _dataContext.Users
                        .Where(u => u.Id == transaction.EmployeeID)
                        .FirstOrDefaultAsync();

                    userNames[transaction.EmployeeID] = user?.UserName ?? "Không có UserName";
                }

                ViewBag.Id = Id.Value;
                ViewBag.Transactions = transactions;
                ViewBag.Suppliers = await _dataContext.Suppliers.ToListAsync();
                ViewBag.UserNames = userNames;

                return View(new InventoryTransactionModel { ProductID = Id.Value });
            }

            // Xử lý POST request
            if (ModelState.IsValid)
            {
                try
                {
                    // Gán các giá trị mặc định cho các trường không có trong form
                    model.TransactionType = "in";
                    model.EmployeeID = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    model.TransactionDate = DateTime.Now;
                    model.CreatedDate = DateTime.Now;
                    model.UpdatedDate = DateTime.Now;

                    // Kiểm tra sản phẩm tồn tại
                    var product = await _dataContext.Products.FindAsync(model.ProductID);
                    if (product == null)
                    {
                        TempData["error"] = "Sản phẩm không tồn tại!";
                        return RedirectToAction("AddQuantity", new { Id = model.ProductID });
                    }

                    // Lưu giao dịch vào database
                    _dataContext.InventoryTransactions.Add(model);

                    // Cập nhật số lượng tồn kho
                    product.Quantity += model.Quantity;
                    _dataContext.Products.Update(product);

                    await _dataContext.SaveChangesAsync();

                    TempData["success"] = "Thêm số lượng sản phẩm thành công!";
                    return RedirectToAction("Index", "Product", new { area = "Admin" });
                }
                catch (Exception ex)
                {
                    TempData["error"] = $"Có lỗi xảy ra: {ex.Message}";
                }
            }
            else
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                TempData["error"] = $"Lỗi dữ liệu: {string.Join(", ", errors)}";
            }

            // Nếu POST có lỗi, load lại dữ liệu cần thiết cho view
            transactions = await _dataContext.InventoryTransactions
                .Where(t => t.ProductID == model.ProductID && t.TransactionType == "in")
                .Include(t => t.Supplier)
                .ToListAsync();

            // Làm mới dictionary userNames
            userNames.Clear();
            foreach (var transaction in transactions)
            {
                var user = await _dataContext.Users
                    .Where(u => u.Id == transaction.EmployeeID)
                    .FirstOrDefaultAsync();
                userNames[transaction.EmployeeID] = user?.UserName ?? "Không có UserName";
            }

            ViewBag.Id = model.ProductID;
            ViewBag.Transactions = transactions;
            ViewBag.Suppliers = await _dataContext.Suppliers.ToListAsync();
            ViewBag.UserNames = userNames;

            return View(model);
        }








        public async Task<IActionResult> Index(int pg = 1)
        {
            // Lấy danh sách sản phẩm từ cơ sở dữ liệu, bao gồm Category và Brand
            var products = _dataContext.Products
                                       .OrderByDescending(p => p.ProductID) // Sắp xếp sản phẩm theo ProductID giảm dần
                                       .Include(p => p.Category)
                                       .Include(p => p.Brand)
                                       .Include(p => p.Discounts);

            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> ViewSpecifications(int id)
        {
            var product = await _dataContext.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.ProductBatteries)
                .Include(p => p.ProductCameras)
                .Include(p => p.ProductPerformances)
                .Include(p => p.ProductSpecialFeatures)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpGet]
        public async Task<IActionResult> EditSpecifications(int id)
        {
            var product = await _dataContext.Products
                .Include(p => p.ProductBatteries)
                .Include(p => p.ProductCameras)
                .Include(p => p.ProductPerformances)
                .Include(p => p.ProductSpecialFeatures)
                .FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null)
            {
                return NotFound();
            }

            return PartialView("_EditSpecifications", product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSpecifications(ProductModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Dữ liệu không hợp lệ", errors = ModelState.Values.SelectMany(v => v.Errors) });
            }

            try
            {
                var product = await _dataContext.Products
                    .Include(p => p.ProductBatteries)
                    .Include(p => p.ProductCameras)
                    .Include(p => p.ProductPerformances)
                    .Include(p => p.ProductSpecialFeatures)
                    .FirstOrDefaultAsync(p => p.ProductID == model.ProductID);

                if (product == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm" });
                }

                // Cập nhật thông tin cơ bản
                product.WarrantyPeriod = model.WarrantyPeriod;

                // Xử lý thông số pin
                _dataContext.ProductBatteries.RemoveRange(product.ProductBatteries);
                if (model.ProductBatteries != null && model.ProductBatteries.Any(b => !string.IsNullOrEmpty(b.BatteryCapacity)))
                {
                    product.ProductBatteries = model.ProductBatteries
                        .Where(b => !string.IsNullOrEmpty(b.BatteryCapacity))
                        .ToList();
                }

                // Xử lý hiệu năng (tương tự)
                _dataContext.ProductPerformances.RemoveRange(product.ProductPerformances);
                if (model.ProductPerformances != null && model.ProductPerformances.Any(p => !string.IsNullOrEmpty(p.CPU)))
                {
                    product.ProductPerformances = model.ProductPerformances
                        .Where(p => !string.IsNullOrEmpty(p.CPU))
                        .ToList();
                }

                // Xử lý camera (tương tự)
                _dataContext.ProductCameras.RemoveRange(product.ProductCameras);
                if (model.ProductCameras != null && model.ProductCameras.Any(c => !string.IsNullOrEmpty(c.RearCameraSpecs)))
                {
                    product.ProductCameras = model.ProductCameras
                        .Where(c => !string.IsNullOrEmpty(c.RearCameraSpecs))
                        .ToList();
                }

                // Xử lý tính năng đặc biệt (tương tự)
                _dataContext.ProductSpecialFeatures.RemoveRange(product.ProductSpecialFeatures);
                if (model.ProductSpecialFeatures != null && model.ProductSpecialFeatures.Any(f => !string.IsNullOrEmpty(f.FeatureName)))
                {
                    product.ProductSpecialFeatures = model.ProductSpecialFeatures
                        .Where(f => !string.IsNullOrEmpty(f.FeatureName))
                        .ToList();
                }

                product.UpdatedDate = DateTime.Now;
                await _dataContext.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

        // Action: Hiển thị chi tiết 1 sản phẩm
        public async Task<IActionResult> Details(int id)
        {
            var productData = await _dataContext.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.Discounts)
                .Include(p => p.ProductViewHistories)
                .Include(p => p.InventoryTransactions)
                .Include(p => p.Ratings)
                    .ThenInclude(r => r.User)
                .Include(p => p.Comments)
                    .ThenInclude(c => c.User)
                .Include(p => p.Comments)
                    .ThenInclude(c => c.ReplyToComment)
                .Select(p => new
                {
                    Product = p,
                    TotalViews = p.ProductViewHistories.Sum(v => v.ViewCount),
                    TotalSold = p.InventoryTransactions
                        .Where(t => t.TransactionType == "out" && t.Reason.Contains("bán"))
                        .Sum(t => t.Quantity),
                    TotalIn = p.InventoryTransactions
                        .Where(t => t.TransactionType == "in")
                        .Sum(t => t.Quantity),
                    TotalOut = p.InventoryTransactions
                        .Where(t => t.TransactionType == "out")
                        .Sum(t => t.Quantity),
                    AverageRating = p.Ratings.Any() ? p.Ratings.Average(r => r.Rating) : 0,
                    CommentCount = p.Comments.Count
                })
                .FirstOrDefaultAsync(p => p.Product.ProductID == id);

            if (productData == null)
            {
                return NotFound();
            }

            // Gán các giá trị tính toán
            productData.Product.ViewCount = productData.TotalViews;
            productData.Product.SoldCount = productData.TotalSold;
            productData.Product.InventoryQuantity = productData.TotalIn - productData.TotalOut;
            productData.Product.Rating = productData.AverageRating;

            return View(productData.Product);
        }
        [HttpGet]
        public ActionResult Create()
        {
            // Lấy danh sách danh mục và thương hiệu từ cơ sở dữ liệu
            var categories = _dataContext.Categories.ToList();
            var brands = _dataContext.Brands.ToList();

            // Kiểm tra xem danh sách categories và brands có null hoặc trống không
            if (categories == null || !categories.Any())
            {
                TempData["error"] = "Không có danh mục nào trong cơ sở dữ liệu.";
            }

            if (brands == null || !brands.Any())
            {
                TempData["error"] = "Không có thương hiệu nào trong cơ sở dữ liệu.";
            }

            // Truyền danh sách Categories và Brands vào ViewBag
            ViewBag.Categories = new SelectList(categories, "CategoryID", "Name");
            ViewBag.Brands = new SelectList(brands, "BrandID", "Name");

            return View();
        }

        // POST: Admin/Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductModel product)
        {
            // Lấy danh sách danh mục và thương hiệu từ cơ sở dữ liệu
            var categories = _dataContext.Categories.ToList();
            var brands = _dataContext.Brands.ToList();

            // Truyền danh sách Categories và Brands vào ViewBag
            ViewBag.Categories = new SelectList(categories, "CategoryID", "Name");
            ViewBag.Brands = new SelectList(brands, "BrandID", "Name");
            if (!ModelState.IsValid)
            {
                // Log tất cả lỗi để tìm nguyên nhân
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);  // Log lỗi ra console hoặc file
                }

                TempData["error"] = "Model có 1 vài thứ đang bị lỗi";
                return View(product);
            }

            if (ModelState.IsValid)
            {
                // Tạo Slug từ tên sản phẩm
                product.Slug = product.Name.Replace(" ", "-").ToLower();

                // Kiểm tra xem Slug đã tồn tại trong database chưa
                var existingProduct = await _dataContext.Products.FirstOrDefaultAsync(p => p.Slug == product.Slug);
                if (existingProduct != null)
                {
                    ModelState.AddModelError("", "Sản phẩm đã có trong database");
                    return View(product);
                }

                // Xử lý hình ảnh
                if (product.ImageUpload != null)
                {
                    // Đường dẫn lưu trữ hình ảnh
                    string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/products");
                    string imageName = product.ImageUpload.FileName;
                    string filePath = Path.Combine(uploadDir, imageName);

                    // Lưu hình ảnh vào thư mục
                    using (FileStream fs = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ImageUpload.CopyToAsync(fs);
                    }

                    // Gán tên hình ảnh vào đối tượng product
                    product.Image = imageName;
                }

                // Cập nhật ngày tạo và ngày cập nhật
                product.CreatedDate = DateTime.Now;
                product.UpdatedDate = DateTime.Now;
                product.SoldQuantity = 0; // Khởi tạo số lượng đã bán bằng 0
                // Thêm sản phẩm vào database
                _dataContext.Add(product);
                await _dataContext.SaveChangesAsync();

                TempData["success"] = "Thêm sản phẩm thành công";
                return RedirectToAction("Index");
            }

            TempData["error"] = "Model có 1 vài thứ đang bị lỗi";
            return View(product);
        }
        // GET: Admin/Product/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _dataContext.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Lấy danh sách danh mục và thương hiệu từ cơ sở dữ liệu để truyền vào ViewBag
            var categories = _dataContext.Categories.ToList();
            var brands = _dataContext.Brands.ToList();

            // Truyền danh sách Categories và Brands vào ViewBag
            ViewBag.Categories = new SelectList(categories, "CategoryID", "Name", product.CategoryID);
            ViewBag.Brands = new SelectList(brands, "BrandID", "Name", product.BrandID);

            return View(product);
        }

        // POST: Admin/Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductModel product)
        {
            if (id != product.ProductID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Cập nhật thông tin sản phẩm
                    var existingProduct = await _dataContext.Products.FindAsync(id);
                    if (existingProduct != null)
                    {
                        existingProduct.Name = product.Name;
                        existingProduct.Description = product.Description;
                        existingProduct.Price = product.Price;
                        //existingProduct.DiscountPrice = product.DiscountPrice;
                        existingProduct.CategoryID = product.CategoryID;
                        existingProduct.BrandID = product.BrandID;
                        existingProduct.UpdatedDate = DateTime.Now;
                        existingProduct.VideoUrl = product.VideoUrl; // Cập nhật URL video nếu có
                        existingProduct.WarrantyPeriod = product.WarrantyPeriod; // Cập nhật thời gian bảo hành nếu có
                        // Nếu có hình ảnh mới, xử lý và cập nhật hình ảnh
                        if (product.ImageUpload != null)
                        {
                            string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/products");
                            string imageName = product.ImageUpload.FileName;
                            string filePath = Path.Combine(uploadDir, imageName);

                            using (FileStream fs = new FileStream(filePath, FileMode.Create))
                            {
                                await product.ImageUpload.CopyToAsync(fs);
                            }

                            existingProduct.Image = imageName;
                        }

                        _dataContext.Update(existingProduct);
                        await _dataContext.SaveChangesAsync();
                    }

                    TempData["success"] = "Cập nhật sản phẩm thành công";
                    return RedirectToAction("Index");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProductID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
            }

            // Nếu model không hợp lệ, truyền lại danh mục và thương hiệu vào ViewBag
            var categories = _dataContext.Categories.ToList();
            var brands = _dataContext.Brands.ToList();
            ViewBag.Categories = new SelectList(categories, "CategoryID", "Name", product.CategoryID);
            ViewBag.Brands = new SelectList(brands, "BrandID", "Name", product.BrandID);
            return View(product);
        }

        // Kiểm tra nếu sản phẩm tồn tại trong cơ sở dữ liệu
        private bool ProductExists(int id)
        {
            return _dataContext.Products.Any(e => e.ProductID == id);
        }
        // GET: Admin/Product/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _dataContext.Products.Include(p => p.Category).Include(p => p.Brand)
                                                     .FirstOrDefaultAsync(m => m.ProductID == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Admin/Brand/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _dataContext.Products.FindAsync(id);
            //Xóa hình ảnh nếu có
                if (!string.IsNullOrEmpty(product.Image))
            {
                string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/products");
                string oldFileImage = Path.Combine(uploadDir, product.Image);

                // Kiểm tra xem hình ảnh có tồn tại không trước khi xóa
                if (System.IO.File.Exists(oldFileImage))
                {
                    System.IO.File.Delete(oldFileImage);
                }
            }
            if (product != null)
            {
                _dataContext.Products.Remove(product);
                await _dataContext.SaveChangesAsync();
                TempData["success"] = "Đã xóa sản phẩm thành công!";
            }
            else
            {
                TempData["error"] = "Không tìm thấy sản phẩm để xóa!";
            }

            return RedirectToAction(nameof(Index));
        }


        // GET: Admin/Product/AddImages/5
        [HttpGet]
        public async Task<IActionResult> AddImages(int id)
        {
            var product = await _dataContext.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.ProductID == id);
            if (product == null)
            {
                return NotFound();
            }

            ViewBag.ProductID = id;
            return View(product);
        }
        // Hành động xem hình ảnh của sản phẩm
        public IActionResult ViewImages(int id)
        {
            // Lấy danh sách hình ảnh của sản phẩm từ cơ sở dữ liệu
            var productImages = _dataContext.ProductImages.Where(pi => pi.ProductId == id).ToList();

            if (productImages == null || !productImages.Any())
            {
                // Hiển thị thông báo nếu không có hình ảnh
                TempData["error"] = "Không tìm thấy hình ảnh cho sản phẩm này.";
                return RedirectToAction("Index", "Product");  // Hoặc chuyển hướng về một trang phù hợp
            }

            return View(productImages);
        }
        // Hành động xóa hình ảnh
        [HttpPost]
        public IActionResult DeleteImages(int[] selectedImages)
        {
            if (selectedImages != null && selectedImages.Length > 0)
            {
                var imagesToDelete = _dataContext.ProductImages.Where(pi => selectedImages.Contains(pi.Id)).ToList();

                _dataContext.ProductImages.RemoveRange(imagesToDelete);
                _dataContext.SaveChanges();

                TempData["success"] = "Đã xóa các hình ảnh đã chọn!";
            }
            else
            {
                TempData["error"] = "Vui lòng chọn ít nhất một hình ảnh để xóa.";
            }

            return RedirectToAction("ViewImages", new { id = selectedImages.FirstOrDefault() }); // Quay lại trang hình ảnh của sản phẩm
        }
        // POST: Admin/Product/AddImages/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddImages(int productId, List<IFormFile> images)
        {
            var product = await _dataContext.Products.Include(p => p.ProductImages).FirstOrDefaultAsync(p => p.ProductID == productId);
            if (product == null)
            {
                TempData["error"] = "Sản phẩm không tồn tại!";
                return RedirectToAction("Index");
            }

            // Kiểm tra xem có hình ảnh nào được chọn không
            if (images != null && images.Count > 0)
            {
                foreach (var imageFile in images)
                {
                    if (imageFile.Length > 0)
                    {
                        // Lưu hình ảnh vào thư mục
                        string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/products");
                        if (!Directory.Exists(uploadDir))
                        {
                            Directory.CreateDirectory(uploadDir); // Tạo thư mục nếu chưa có
                        }

                        string fileName = Path.GetFileNameWithoutExtension(imageFile.FileName)
                 + "_" + DateTime.Now.ToString("yyyyMMddHHmmss")
                 + Path.GetExtension(imageFile.FileName);//file name lưu theo dạnh tên file + thời gian hiện tại

                        string filePath = Path.Combine(uploadDir, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await imageFile.CopyToAsync(stream);
                        }

                        // Lưu thông tin hình ảnh vào cơ sở dữ liệu
                        var productImage = new ProductImageModel
                        {
                            ProductId = productId,
                            ImageUrl = fileName,
                            CreatedDate = DateTime.Now,
                            UpdatedDate = DateTime.Now
                        };

                        _dataContext.ProductImages.Add(productImage);
                    }
                }

                await _dataContext.SaveChangesAsync();
                TempData["success"] = "Thêm hình ảnh sản phẩm thành công!";
            }
            else
            {
                TempData["error"] = "Vui lòng chọn ít nhất một hình ảnh.";
            }

            return RedirectToAction("Index", new { id = productId });
        }


        // GET: Admin/Product/Variants/5
        [HttpGet]
        public async Task<IActionResult> Variants(int id)
        {
            // Tìm sản phẩm theo ID và bao gồm các biến thể
            var product = await _dataContext.Products
                                            .Include(p => p.Variants)  // Bao gồm các biến thể
                                            .FirstOrDefaultAsync(p => p.ProductID == id);
            if (product == null)
            {
                return NotFound();
            }

            // Trả về view với sản phẩm và các biến thể của sản phẩm đó
            return View(product);
        }
        // GET: Admin/Product/AddVariant/5
        [HttpGet]
        public async Task<IActionResult> AddVariant(int id)
        {
            var product = await _dataContext.Products
                                             .Include(p => p.Variants)
                                             .FirstOrDefaultAsync(p => p.ProductID == id);

            var variantModel = new ProductVariantModel
            {
                ProductID = id,
            };

            // Trả về view với thông tin sản phẩm và biến thể
            return View(variantModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddVariant(int id, ProductVariantModel variant, List<IFormFile> variantImages)
        {
            var product = await _dataContext.Products.FirstOrDefaultAsync(p => p.ProductID == id);

            if (product == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Kiểm tra xem StockQuantity có nhỏ hơn hoặc bằng Quantity của Product không
                if (variant.StockQuantity > product.Quantity)
                {
                    ModelState.AddModelError("StockQuantity", "Số lượng biến thể không thể lớn hơn số lượng sản phẩm");
                    return View(variant);
                }
                variant.ProductID = id;
                variant.CreatedDate = DateTime.Now;
                variant.UpdatedDate = DateTime.Now;
                variant.SoldQuantity = 0; // Khởi tạo số lượng đã bán bằng 0
                // Thêm biến thể vào cơ sở dữ liệu
                _dataContext.ProductVariants.Add(variant);
                await _dataContext.SaveChangesAsync(); 

                // Xử lý hình ảnh biến thể (ImageUpload)
                if (variant.ImageUpload != null && variant.ImageUpload.Length > 0)
                {
                    string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/product-variants");
                    string fileName = Path.GetFileNameWithoutExtension(variant.ImageUpload.FileName)
                                       + "_" + DateTime.Now.ToString("yyyyMMddHHmmss")
                                       + Path.GetExtension(variant.ImageUpload.FileName);
                    string filePath = Path.Combine(uploadDir, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await variant.ImageUpload.CopyToAsync(stream);
                    }

                    // Save the image URL/path to the variant
                    variant.ImageURL = fileName;

                    // Update the variant in the database with the image URL
                    _dataContext.ProductVariants.Update(variant);
                    await _dataContext.SaveChangesAsync();
                }

                TempData["success"] = "Biến thể và hình ảnh đã được thêm thành công!";
                return RedirectToAction("Variants", new { id = id });
            }

            return View(variant);
        }

        // GET: Admin/Product/EditVariant/5
        [HttpGet]
        public async Task<IActionResult> EditVariant(int id)
        {
            // Lấy biến thể theo ID
            var variant = await _dataContext.ProductVariants
                                             .FirstOrDefaultAsync(v => v.VariantID == id);

            if (variant == null)
            {
                return NotFound();
            }

            var variantModel = new ProductVariantModel
            {
                VariantID = variant.VariantID,
                ProductID = variant.ProductID,
                VariantName = variant.VariantName,
                VariantValue = variant.VariantValue,
                VariantPrice = variant.VariantPrice,
                StockQuantity = variant.StockQuantity,
                ImageURL = variant.ImageURL
            };

            // Trả về view với thông tin biến thể
            return View(variantModel);
        }

        // POST: Admin/Product/EditVariant/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditVariant(int id, ProductVariantModel variant, List<IFormFile> variantImages)
        {
            if (id != variant.VariantID)
            {
                return NotFound();
            }

            var existingVariant = await _dataContext.ProductVariants
                                                     .FirstOrDefaultAsync(v => v.VariantID == id);

            if (existingVariant == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Cập nhật thông tin biến thể
                existingVariant.VariantName = variant.VariantName;
                existingVariant.VariantValue = variant.VariantValue;
                existingVariant.VariantPrice = variant.VariantPrice;
                existingVariant.StockQuantity = variant.StockQuantity;
                existingVariant.UpdatedDate = DateTime.Now;

                // Xử lý hình ảnh biến thể (ImageUpload)
                if (variant.ImageUpload != null && variant.ImageUpload.Length > 0)
                {
                    string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/product-variants");
                    string fileName = Path.GetFileNameWithoutExtension(variant.ImageUpload.FileName)
                                       + "_" + DateTime.Now.ToString("yyyyMMddHHmmss")
                                       + Path.GetExtension(variant.ImageUpload.FileName);
                    string filePath = Path.Combine(uploadDir, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await variant.ImageUpload.CopyToAsync(stream);
                    }

                    existingVariant.ImageURL = fileName;  // Lưu tên ảnh vào biến thể
                }

                // Cập nhật biến thể vào cơ sở dữ liệu
                _dataContext.ProductVariants.Update(existingVariant);
                await _dataContext.SaveChangesAsync();

                TempData["success"] = "Biến thể đã được cập nhật thành công!";
                return RedirectToAction("Variants", new { id = existingVariant.ProductID });
            }

            return View(variant);
        }

        
        // GET: Admin/Product/DeleteVariant/5
        [HttpGet]
        public async Task<IActionResult> DeleteVariant(int id)
        {
            // Lấy biến thể sản phẩm theo ID
            var variant = await _dataContext.ProductVariants
                                             .FirstOrDefaultAsync(v => v.VariantID == id);

            if (variant == null)
            {
                return NotFound();
            }

            // Trả về view xác nhận xóa
            return View(variant);
        }


        // POST: Admin/Product/DeleteVariant/5
        [HttpPost, ActionName("DeleteVariant")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteVariantConfirmed(int id)
        {
            var variant = await _dataContext.ProductVariants.FindAsync(id);

            if (variant == null)
            {
                TempData["error"] = "Không tìm thấy biến thể để xóa!";
                return RedirectToAction(nameof(Index));  // Quay lại trang danh sách sản phẩm
            }

            // Xóa hình ảnh nếu có
            if (!string.IsNullOrEmpty(variant.ImageURL))
            {
                string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/product-variants");
                string oldFileImage = Path.Combine(uploadDir, variant.ImageURL);

                // Kiểm tra xem hình ảnh có tồn tại không trước khi xóa
                if (System.IO.File.Exists(oldFileImage))
                {
                    System.IO.File.Delete(oldFileImage);  // Xóa hình ảnh
                }
            }

            // Xóa biến thể khỏi cơ sở dữ liệu
            _dataContext.ProductVariants.Remove(variant);
            await _dataContext.SaveChangesAsync();

            TempData["success"] = "Đã xóa biến thể thành công!";
            return RedirectToAction("Variants", new { id = variant.ProductID });  // Quay lại trang xem biến thể của sản phẩm
        }

        //// POST: Admin/Brand/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    var product = await _dataContext.Products.FindAsync(id);
        //    //Xóa hình ảnh nếu có
        //    if (!string.IsNullOrEmpty(product.Image))
        //    {
        //        string uploadDir = Path.Combine(_webHostEnviroment.WebRootPath, "media/products");
        //        string oldFileImage = Path.Combine(uploadDir, product.Image);

        //        // Kiểm tra xem hình ảnh có tồn tại không trước khi xóa
        //        if (System.IO.File.Exists(oldFileImage))
        //        {
        //            System.IO.File.Delete(oldFileImage);
        //        }
        //    }
           
        //        _dataContext.Products.Remove(product);
        //        await _dataContext.SaveChangesAsync();
        //        TempData["success"] = "Đã xóa sản phẩm thành công!";
           
        //    return RedirectToAction(nameof(Index));
        //}








    }
}
