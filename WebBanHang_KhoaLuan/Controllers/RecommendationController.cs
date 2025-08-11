//using System.Net.Http;
//using System.Security.Claims;
//using System.Text.Json;
//using Microsoft.AspNetCore.Mvc;
//using WebBanHang_KhoaLuan.Models;

//public class RecommendationController : Controller
//{
//    private readonly HttpClient _httpClient;

//    public RecommendationController(HttpClient httpClient)
//    {
//        _httpClient = httpClient;
//    }

//    public async Task<IActionResult> Index()
//    {
//        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
//        if (string.IsNullOrEmpty(userId))
//            return RedirectToAction("Login", "Account");

//        var url = $"http://localhost:5001/recommend?user_id={userId}";
//        var response = await _httpClient.GetAsync(url);

//        if (!response.IsSuccessStatusCode)
//        {
//            ViewBag.Message = "Không tìm thấy gợi ý.";
//            return View(new List<ProductRecommendation>());
//        }

//        var json = await response.Content.ReadAsStringAsync();
//        var recommendations = JsonSerializer.Deserialize<List<ProductRecommendation>>(json);

//        return View(recommendations);
//    }
//}
