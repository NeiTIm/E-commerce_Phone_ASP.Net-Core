
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.ViewModel.AccountViewModel;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUserModel> _userManager;
        private readonly SignInManager<AppUserModel> _signInManager;

        public AccountController(UserManager<AppUserModel> userManager, SignInManager<AppUserModel> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // Đăng ký người dùng mới
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra xem tên người dùng đã tồn tại hay chưa
                var existingUserByName = await _userManager.FindByNameAsync(model.Name);
                if (existingUserByName != null)
                {
                    ModelState.AddModelError("Name", "Tên người dùng đã tồn tại.");
                }

                // Kiểm tra xem email đã tồn tại hay chưa
                var existingUserByEmail = await _userManager.FindByEmailAsync(model.Email);
                if (existingUserByEmail != null)
                {
                    ModelState.AddModelError("Email", "Email đã được sử dụng.");
                }

                // Kiểm tra số điện thoại đã tồn tại hay chưa (nếu sử dụng tính năng xác thực qua số điện thoại)
                var existingUserByPhone = await _userManager.Users
                    .FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber);
                if (existingUserByPhone != null)
                {
                    ModelState.AddModelError("PhoneNumber", "Số điện thoại đã được sử dụng.");
                }

                // Nếu có lỗi, trả lại view đăng ký với thông báo lỗi
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                AppUserModel users = new AppUserModel
                {
                    FullName = model.Name,
                    Email = model.Email,
                    UserName = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    // Các trường khác như địa chỉ, v.v. nếu cần
                };

                // Tạo người dùng trong Identity với mật khẩu
                var result = await _userManager.CreateAsync(users, model.Password);

                if (result.Succeeded)
                {
                    // Gán vai trò "Customer" cho người dùng mới
                    var roleResult = await _userManager.AddToRoleAsync(users, "Customer");
                    if (!roleResult.Succeeded)
                    {
                        // Xử lý khi không thể gán vai trò
                        foreach (var error in roleResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                        return View(model);
                    }

                    return RedirectToAction("Login", "Account");
                    // Nếu muốn tự động đăng nhập người dùng sau khi đăng ký, bỏ comment phần này
                    // await _signInManager.SignInAsync(users, isPersistent: false);
                    // return RedirectToAction("Index", "Home");
                }
                else
                {
                    // Nếu có lỗi khi tạo người dùng, thêm lỗi vào ModelState để hiển thị
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                    return View(model);
                }
            }

            // Nếu ModelState không hợp lệ hoặc có lỗi trong quá trình tạo tài khoản, trả về view đăng ký
            return View(model);
        }



        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Thực hiện đăng nhập người dùng với thông tin từ model
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);

                if (result.Succeeded)
                {
                    // Lấy người dùng hiện tại
                    var user = await _userManager.FindByEmailAsync(model.Email);

                    // Lấy các vai trò của người dùng
                    var roles = await _userManager.GetRolesAsync(user);

                    // Kiểm tra vai trò của người dùng
                    if (roles.Contains("Admin"))
                    {
                        // Nếu là Admin, điều hướng đến trang Admin (trong khu vực Admin)
                        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                    }
                    else if (roles.Contains("Customer"))
                    {
                        // Nếu là Customer, điều hướng đến trang Home (hoặc giữ nguyên)
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        // Nếu không có vai trò cụ thể, quay lại trang đăng nhập
                        ModelState.AddModelError("", "Vai trò người dùng không xác định.");
                        return View(model);
                    }
                }
                else
                {
                    // Nếu đăng nhập thất bại, thêm lỗi vào ModelState
                    ModelState.AddModelError("", "Email hoặc mật khẩu không đúng, đăng nhập không thành công.");
                    return View(model);
                }
            }

            // Nếu ModelState không hợp lệ, trả về view đăng nhập
            return View(model);
        }


        public async Task<IActionResult> Logout(string returnUlr = "/")
        {
            await HttpContext.SignOutAsync();
            await _signInManager.SignOutAsync();

            return Redirect(returnUlr);
        }
        [HttpGet]
        public IActionResult VerifyEmail()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> VerifyEmail(VerifyEmailViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user=await _userManager.FindByNameAsync(model.Email);
                if (user == null)
                {
                    ModelState.AddModelError("", "Email này chưa được đăng ký!");
                    return View(model);
                }
                else
                {
                    return RedirectToAction("ChangePassword", "Account", new {username=user.UserName});
                }

            }

            return View(model);
        }

        [HttpGet]
        public IActionResult ChangePassword(string username)
        {
            if(string.IsNullOrEmpty(username))
            {
                return RedirectToAction("VerifyEmail","Account");
            }    
            return View(new ChangePasswordViewModel { Email=username});

        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByNameAsync(model.Email);
                if (user != null)
                {
                    var result = await _userManager.RemovePasswordAsync(user);
                    if (result.Succeeded)
                    {
                        result = await _userManager.AddPasswordAsync(user, model.NewPassword);
                        if (result.Succeeded)
                        {
                            return RedirectToAction("Login", "Account");
                        }
                        else
                        {
                            foreach (var error in result.Errors)
                            {
                                ModelState.AddModelError(string.Empty, error.Description);
                            }
                            return View(model);
                        }
                    }
                    else
                    {
                        foreach (var error in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                        return View(model);
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Email không tồn tại.");
                    return View(model);
                }
            }
            else
            {
                ModelState.AddModelError("", "Đã xảy ra 1 số lỗi, vui lòng thử lại!");
                return View(model);
            }



        }
    }
}
