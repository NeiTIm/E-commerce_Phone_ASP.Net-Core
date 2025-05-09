

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using WebBanHang_KhoaLuan.Models.Repository;


namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
    [Area("Admin")]

    [Authorize(Roles = "Admin,Employee")]  // Chỉ cho phép người dùng có vai trò Admin
    public class DashboardController : Controller
    {
        private readonly AppDbContext _dataContext;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public DashboardController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _dataContext = context;
            _webHostEnvironment = webHostEnvironment;
        }
       
        public IActionResult Index()
        {
           
            return View();
        }
    }
}
