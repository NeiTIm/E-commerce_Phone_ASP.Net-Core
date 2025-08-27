using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models; // Model + DbContext của bạn
using System.Threading.Tasks;
using WebBanHang_KhoaLuan.Models.Reponsitory;
using WebBanHang_KhoaLuan.Models.Dialogflow;
using Microsoft.AspNetCore.Identity;

[ApiController]
[Route("api/[controller]")]
public class DialogflowController : ControllerBase
{
    private readonly AppDbContext _context;
    // Giả sử bạn dùng ApplicationUser là class user của bạn
    private readonly UserManager<AppUserModel> _userManager;
    public DialogflowController(UserManager<AppUserModel> userManager, AppDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }
    // Có thể dùng static dictionary làm cache tạm
    private static Dictionary<string, string> UserSessionMap = new Dictionary<string, string>();
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] dynamic request)
    {

        string intentName = request.queryResult.intent.displayName;

        string productName = request.queryResult.parameters.product;
        string sessionId = request.session?.ToString();
        string userId = null;

        // 2. Lấy userId từ Session Parameters (frontend gửi lên)
        if (request.queryResult.parameters?.userId != null)
        {
            userId = request.queryResult.parameters.userId.ToString();
        }
        // Fallback: Lấy từ hệ thống đăng nhập (nếu dùng ASP.NET Identity)
        else if (User.Identity.IsAuthenticated)
        {
            userId = (await _userManager.GetUserAsync(User))?.Id;
        }

        // 3. Kiểm tra đăng nhập
        //if (string.IsNullOrEmpty(userId))
        //{
        //    return Ok(new { fulfillmentText = "🔒 Vui lòng đăng nhập để xem lịch sử đơn hàng." });
        //}

        //// 4. Xử lý Intent "Ask_User_Purchased_Products"
        //if (intentName == "Ask_User_Purchased_Products")
        //{
        //    // Truy vấn SQL Server bằng Entity Framework Core
        //    var purchasedProducts = await _context.OrderDetails
        //       // .Where(od => od.Order.UserId == userId)  // Lọc theo userId
        //        .Include(od => od.Product)                // Join bảng Products
        //        .Select(od => od.Product.Name)           // Chỉ lấy tên sản phẩm
        //        .Distinct()                               // Loại bỏ trùng lặp
        //        .ToListAsync();

        //    // Tạo câu trả lời
        //    string responseText = purchasedProducts.Any()
        //        ? $"📦 Bạn đã mua: {string.Join(", ", purchasedProducts)}"
        //        : "❌ Bạn chưa mua sản phẩm nào.";

        //    return Ok(new { fulfillmentText = responseText });
        //}

        if (intentName == "Ask_Product_Price")
        {
            var product = _context.Products
                .FirstOrDefault(p => p.Name.Contains(productName));
            if (product != null)
            {
                // Lấy hình chính: nếu có ImageUpload hoặc Image
                string mainImageUrl = product.Image ?? (product.ProductImages?.FirstOrDefault()?.ImageUrl) ?? "";
                return Ok(new
                {
                    fulfillmentText = $"Giá của {product.Name} hiện tại là {product.Price} VNĐ.",
                    imageUrl = mainImageUrl
                });
            }
        }
        else if (intentName == "Ask_Product_Discount")
        {
            // Tìm discount kèm Product
            var discount = _context.Discounts
                .Include(d => d.Product) // Load Product để tránh null
                .FirstOrDefault(d =>
                    d.Product != null &&
                    d.Product.Name.Contains(productName) &&
                    d.DiscountStartDate.HasValue &&
                    d.DiscountEndDate.HasValue &&
                    d.DiscountStartDate.Value <= DateTime.Now &&
                    d.DiscountEndDate.Value >= DateTime.Now
                );

            if (discount != null)
            {
                return Ok(new
                {
                    fulfillmentText = $"{discount.Product.Name} đang giảm còn {discount.DiscountPrice?.ToString("N0")} VNĐ."
                });
            }
            else
            {
                return Ok(new
                {
                    fulfillmentText = $"{productName} hiện không có chương trình giảm giá."
                });
            }
        }
        else if (intentName == "Ask_Product_Camera")
        {
            var cameraInfo = _context.ProductCameras
                .Include(pc => pc.Product)
                .FirstOrDefault(pc => pc.Product.Name.Contains(productName));

            if (cameraInfo != null)
            {
                // Gộp thông tin camera vào một chuỗi trả lời
                string result = $"{cameraInfo.Product.Name} có camera sau: {cameraInfo.RearCameraSpecs}" +
                                (string.IsNullOrEmpty(cameraInfo.RearVideoRecording) ? "" : $", quay video: {cameraInfo.RearVideoRecording}") +
                                $". Camera trước: {cameraInfo.FrontCameraSpecs}" +
                                (string.IsNullOrEmpty(cameraInfo.FrontVideoRecording) ? "" : $", quay video: {cameraInfo.FrontVideoRecording}") +
                                (string.IsNullOrEmpty(cameraInfo.AdditionalFeatures) ? "" : $". Tính năng bổ sung: {cameraInfo.AdditionalFeatures}");

                return Ok(new
                {
                    fulfillmentText = result
                });
            }
            else
            {
                return Ok(new
                {
                    fulfillmentText = $"Xin lỗi, tôi chưa có thông tin camera của {productName}."
                });
            }
        }
        else if (intentName == "Ask_Product_Battery")
        {
            var batteryInfo = _context.ProductBatteries
                .Include(pb => pb.Product)
                .FirstOrDefault(pb => pb.Product.Name.Contains(productName));

            if (batteryInfo != null)
            {
                // Ghép thông tin pin thành câu trả lời
                string result = $"{batteryInfo.Product.Name} có dung lượng pin {batteryInfo.BatteryCapacity}" +
                                (string.IsNullOrEmpty(batteryInfo.BatteryType) ? "" : $", loại {batteryInfo.BatteryType}") +
                                (string.IsNullOrEmpty(batteryInfo.UseTime) ? "" : $", thời gian sử dụng: {batteryInfo.UseTime}") +
                                (string.IsNullOrEmpty(batteryInfo.StandbyTime) ? "" : $", thời gian chờ: {batteryInfo.StandbyTime}") +
                                (batteryInfo.FastChargingSupport == true ? $", hỗ trợ sạc nhanh {batteryInfo.FastChargingWattage}W" : "") +
                                (batteryInfo.WirelessChargingSupport == true ? ", hỗ trợ sạc không dây" : "") +
                                (batteryInfo.ReverseChargingSupport == true ? ", hỗ trợ sạc ngược" : "") +
                                (string.IsNullOrEmpty(batteryInfo.ChargingPortType) ? "" : $", cổng sạc {batteryInfo.ChargingPortType}") +
                                (string.IsNullOrEmpty(batteryInfo.Notes) ? "" : $". Ghi chú: {batteryInfo.Notes}");

                return Ok(new
                {
                    fulfillmentText = result
                });
            }
            else
            {
                return Ok(new
                {
                    fulfillmentText = $"Xin lỗi, tôi chưa có thông tin pin của {productName}."
                });
            }
        }
        else if (intentName == "Ask_Product_Performance")
        {
            var performanceInfo = _context.ProductPerformances
                .Include(pp => pp.Product)
                .FirstOrDefault(pp => pp.Product.Name.Contains(productName));

            if (performanceInfo != null)
            {
                string result = $"{performanceInfo.Product.Name} sử dụng chip {performanceInfo.CPU}" +
                                (string.IsNullOrEmpty(performanceInfo.RAM) ? "" : $", RAM {performanceInfo.RAM}") +
                                (string.IsNullOrEmpty(performanceInfo.InternalStorage) ? "" : $", bộ nhớ trong: {performanceInfo.InternalStorage}") +
                                (string.IsNullOrEmpty(performanceInfo.StorageType) ? "" : $", loại bộ nhớ: {performanceInfo.StorageType}") +
                                (string.IsNullOrEmpty(performanceInfo.GPU) ? "" : $", GPU: {performanceInfo.GPU}") +
                                (string.IsNullOrEmpty(performanceInfo.ChipFabrication) ? "" : $", tiến trình sản xuất chip: {performanceInfo.ChipFabrication}") +
                                (performanceInfo.BenchmarkScore.HasValue ? $", điểm benchmark: {performanceInfo.BenchmarkScore}" : "") +
                                (string.IsNullOrEmpty(performanceInfo.OSVersion) ? "" : $", hệ điều hành: {performanceInfo.OSVersion}") +
                                (string.IsNullOrEmpty(performanceInfo.Notes) ? "" : $". Ghi chú: {performanceInfo.Notes}");

                return Ok(new
                {
                    fulfillmentText = result
                });
            }
            else
            {
                return Ok(new
                {
                    fulfillmentText = $"Xin lỗi, tôi chưa có thông tin hiệu năng của {productName}."
                });
            }
        }
        else if (intentName == "Ask_Product_SpecialFeatures")
        {
            var features = _context.ProductSpecialFeatures
                .Include(sf => sf.Product)
                .Where(sf => sf.Product.Name.Contains(productName))
                .ToList();

            if (features.Any())
            {
                // Gộp tất cả tính năng thành chuỗi
                string featureList = string.Join("; ",
                    features.Select(f => $"{f.FeatureName}{(string.IsNullOrEmpty(f.Description) ? "" : $": {f.Description}")}"));

                string result = $"{features.First().Product.Name} có các tính năng đặc biệt: {featureList}.";

                return Ok(new
                {
                    fulfillmentText = result
                });
            }
            else
            {
                return Ok(new
                {
                    fulfillmentText = $"Xin lỗi, tôi chưa có thông tin tính năng đặc biệt của {productName}."
                });
            }
        }  // ===================== Ask_Most_Viewed_Products =====================
        else if (intentName == "Ask_Most_Viewed_Products")
        {
            var mostViewed = _context.ProductViewHistories
                .Include(pvh => pvh.Product)
                .ToList() 
                .GroupBy(pvh => new { pvh.ProductID, pvh.Product.Name, pvh.Product.Image, pvh.Product.Price })
                .Select(g => new
                {
                    ProductID = g.Key.ProductID,
                    Name = g.Key.Name,
                    Price = g.Key.Price,
                    ViewCount = g.Sum(x => x.ViewCount),
                    ImageUrl = g.Key.Image ?? _context.ProductImages
                                .Where(pi => pi.ProductId == g.Key.ProductID)
                                .Select(pi => pi.ImageUrl)
                                .FirstOrDefault()
                })
                .OrderByDescending(p => p.ViewCount)
                .Take(5)
                .ToList();

            if (mostViewed.Any())
            {
                string resultText = "Những sản phẩm được xem nhiều nhất hiện nay:\n" +
                    string.Join("\n", mostViewed.Select(p => $"- {p.Name}: {p.Price:N0} VNĐ"));

                return Ok(new
                {
                    fulfillmentText = resultText,
                    products = mostViewed
                });
            }
            else
            {
                return Ok(new
                {
                    fulfillmentText = "Hiện chưa có dữ liệu sản phẩm được xem nhiều."
                });
            }
        } // ===================== Ask_Product_Rating =====================
        else if (intentName == "Ask_Product_Rating")
        {
            var ratings = _context.Ratings
                .Include(r => r.Product)
                .Include(r => r.User)
                .Where(r => r.Product.Name.Contains(productName))
                .ToList(); // Chuyển sang memory để tránh null-propagating

            if (ratings.Any())
            {
                int totalRatings = ratings.Count;
                double avgRating = ratings.Average(r => r.Rating);
                int verifiedCount = ratings.Count(r => r.IsVerifiedPurchase == true);

                string topReviewer = ratings
                    .OrderByDescending(r => r.Rating)
                    .ThenByDescending(r => r.CreatedDate)
                    .First().User.UserName;

                string result = $"{ratings.First().Product.Name} có {totalRatings} đánh giá, trung bình {avgRating:0.0} sao." +
                                (verifiedCount > 0 ? $" Có {verifiedCount} đánh giá xác thực mua hàng." : "") +
                                $" Người đánh giá cao nhất gần đây là {topReviewer}.";

                return Ok(new
                {
                    fulfillmentText = result,
                });
            }
            else
            {
                return Ok(new
                {
                    fulfillmentText = $"Xin lỗi, hiện chưa có đánh giá nào cho {productName}.",
                    imageUrl = ""
                });
            }
        }

        //    else if (intentName == "Ask_HighRated_Products")
        //    {
        //        // Lấy 3 sản phẩm có đánh giá trung bình > 3.5
        //        var products = _context.Products
        //            .Where(p => p.AverageRating > 3.5)
        //            .Take(3)
        //            .ToList();

        //        // Tạo message text giới thiệu
        //        var messages = new List<object>
        //{
        //    new
        //    {
        //        text = new
        //        {
        //            text = new[] { "🌟 Top sản phẩm đánh giá cao:" }
        //        }
        //    }
        //};

        //        // Tạo rich responses (dạng button, link ẩn)
        //        var richContent = new List<object>();
        //        foreach (var p in products)
        //        {
        //            richContent.Add(new
        //            {
        //                type = "button",
        //                icon = new { type = "chevron_right", color = "#FF9800" },
        //                text = $"{p.Name} (⭐{p.AverageRating:0.0})",
        //                link = $"https://bandienthoai.online/Product/Details?id={p.ProductID}",
        //                @event = new { name = "product_click", data = p.ProductID }
        //            });
        //        }

        //        // Thêm payload richContent vào messages
        //        messages.Add(new
        //        {
        //            payload = new
        //            {
        //                richContent = new[] { richContent }
        //            }
        //        });

        //        // Trả về JSON cho Dialogflow
        //        return Ok(new
        //        {
        //            fulfillmentMessages = messages
        //        });
        //    }

        else if (intentName == "Ask_HighRated_Products")
        {
            var highRatedProducts = _context.Products
                .Include(p => p.Ratings)
                .Where(p => p.Ratings.Any() && p.Ratings.Average(r => r.Rating) > 3.5)
                .OrderByDescending(p => p.Ratings.Average(r => r.Rating))
                .Select(p => new
                {
                    p.ProductID,   // lấy ID để tạo link
                    p.Name,
                    AverageRating = p.Ratings.Average(r => r.Rating)
                })
                .ToList();

            if (highRatedProducts.Any())
            {
                string result = "Các sản phẩm được đánh giá cao (>3.5 sao) bao gồm: " +
                                string.Join("; ", highRatedProducts.Select(p =>
                                    $"{p.Name} ({p.AverageRating:0.0} sao)"));
                //- https://bandienthoai.online/Product/Details?id={p.ProductID}
                return Ok(new
                {
                    fulfillmentText = result,
                });
            }
            else
            {
                return Ok(new
                {
                    fulfillmentText = "Hiện chưa có sản phẩm nào đạt trung bình đánh giá trên 3,5 sao.",
                });
            }
        }
        //===================== Ask_Brand_List =====================
        else if (intentName == "Ask_Brand_List")
        {
            // Lấy danh sách tất cả thương hiệu
            var brands = _context.Brands
                .Include(b => b.Products) // Bao gồm sản phẩm liên quan
                .Where(b => b.Status == 1) // Chỉ lấy thương hiệu đang hoạt động
                .ToList();

            if (brands.Any())
            {
                string brandList = string.Join(", ", brands.Select(b => b.Name));
                return Ok(new
                {
                    fulfillmentText = $"Hiện shop đang bán các thương hiệu: {brandList}."
                });
            }
            else
            {
                return Ok(new
                {
                    fulfillmentText = "Hiện shop chưa có thương hiệu nào."
                });
            }
        }
        else if (intentName == "Ask_Products_By_Brand")
        {
            string brandName = request.queryResult.parameters.brand;

            if (!string.IsNullOrEmpty(brandName))
            {
                var brand = _context.Brands
                    .Include(b => b.Products)
                    .FirstOrDefault(b => b.Name.Contains(brandName));

                if (brand != null && brand.Products.Any())
                {
                    // Lấy danh sách sản phẩm
                    var productList = brand.Products.Select(p => p.Name).ToList();

                    // Gộp tên sản phẩm thành chuỗi
                    string result = $"Các sản phẩm thuộc thương hiệu {brand.Name} hiện có: " +
                                    string.Join(", ", productList);

                    return Ok(new
                    {
                        fulfillmentText = result
                    });
                }
                else
                {
                    return Ok(new
                    {
                        fulfillmentText = $"Hiện tại shop chưa có sản phẩm nào thuộc thương hiệu {brandName}."
                    });
                }
            }
            else
            {
                return Ok(new
                {
                    fulfillmentText = "Bạn vui lòng nói rõ tên thương hiệu bạn muốn xem sản phẩm."
                });
            }
        }
        else if (intentName == "Ask_Products_By_Category")
        {
            string categoryName = request.queryResult.parameters.category;

            if (!string.IsNullOrEmpty(categoryName))
            {
                var category = _context.Categories
                    .Include(c => c.Products)
                    .FirstOrDefault(c => c.Name.Contains(categoryName));

                if (category != null && category.Products.Any())
                {
                    var productList = category.Products.Select(p => p.Name).ToList();
                    string result = $"Các sản phẩm thuộc danh mục {category.Name} hiện có: " +
                                    string.Join(", ", productList);

                    return Ok(new
                    {
                        fulfillmentText = result
                    });
                }
                else
                {
                    return Ok(new
                    {
                        fulfillmentText = $"Hiện tại shop chưa có sản phẩm nào thuộc danh mục {categoryName}."
                    });
                }
            }
            else
            {
                return Ok(new
                {
                    fulfillmentText = "Bạn vui lòng nói rõ tên danh mục bạn muốn xem sản phẩm."
                });
            }
        }
        else if (intentName == "Ask_Product_Availability")
        {
            var product = _context.Products
                .FirstOrDefault(p => p.Name.Contains(productName));

            if (product != null)
            {
                string availability = (product.Quantity.HasValue && product.Quantity.Value > 0)
                    ? "còn hàng"
                    : "hết hàng";

                return Ok(new
                {
                    fulfillmentText = $"{product.Name} hiện {availability}."
                });
            }
            else
            {
                return Ok(new
                {
                    fulfillmentText = $"Xin lỗi, tôi không tìm thấy sản phẩm {productName}."
                });
            }
        }
        else if (intentName == "Ask_Product_Warranty")
        {
            var product = _context.Products
                .FirstOrDefault(p => p.Name.Contains(productName));

            if (product != null && product.WarrantyPeriod.HasValue)
            {
                return Ok(new
                {
                    fulfillmentText = $"{product.Name} có thời gian bảo hành {product.WarrantyPeriod} tháng."
                });
            }
            else if (product != null)
            {
                return Ok(new
                {
                    fulfillmentText = $"{product.Name} hiện chưa có thông tin bảo hành."
                });
            }
            else
            {
                return Ok(new
                {
                    fulfillmentText = $"Xin lỗi, tôi không tìm thấy sản phẩm {productName}."
                });
            }
        }





        // Tương tự cho Ask_Product_Info
        return Ok(new { fulfillmentText = "Xin lỗi, tôi chưa có thông tin." });
    }


    [HttpGet("products")]
    public IActionResult GetProducts()
    {
        var products = _context.Products
            .Select(p => new
            {
                p.ProductID,
                p.Name,
                p.Price
            })
            .ToList();

        return Ok(products);
    }

}

