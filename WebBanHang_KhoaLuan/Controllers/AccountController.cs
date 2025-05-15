
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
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

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Login(LoginViewModel model)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        // Thực hiện đăng nhập người dùng với thông tin từ model
        //        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);

        //        if (result.Succeeded)
        //        {

        //            // Lấy người dùng hiện tại
        //            var user = await _userManager.FindByEmailAsync(model.Email);

        //            // Lấy các vai trò của người dùng
        //            var roles = await _userManager.GetRolesAsync(user);

        //            // Kiểm tra vai trò của người dùng
        //            if (roles.Contains("Admin"))
        //            {
        //                // Nếu là Admin, điều hướng đến trang Admin (trong khu vực Admin)
        //                return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        //            }
        //            else if (roles.Contains("Customer"))
        //            {
        //                // Nếu là Customer, điều hướng đến trang Home (hoặc giữ nguyên)
        //                return RedirectToAction("Index", "Home");
        //            }
        //            else
        //            {
        //                // Nếu không có vai trò cụ thể, quay lại trang đăng nhập
        //                ModelState.AddModelError("", "Vai trò người dùng không xác định.");
        //                return View(model);
        //            }
        //        }
        //        else
        //        {
        //            // Nếu đăng nhập thất bại, thêm lỗi vào ModelState
        //            ModelState.AddModelError("", "Email hoặc mật khẩu không đúng, đăng nhập không thành công.");
        //            return View(model);
        //        }
        //    }

        //    // Nếu ModelState không hợp lệ, trả về view đăng nhập
        //    return View(model);
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Lấy người dùng theo email
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user != null)
                {
                    // Kiểm tra thông tin đăng nhập của người dùng
                    var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);

                    if (result.Succeeded)
                    {
                        

                        // Lấy các vai trò của người dùng
                        var roles = await _userManager.GetRolesAsync(user);

                        // Kiểm tra vai trò của người dùng và điều hướng đến trang tương ứng
                        if (roles.Contains("Admin"))
                        {
                            // Nếu là Admin, điều hướng đến trang Admin (trong khu vực Admin)
                            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                        }
                        else if (roles.Contains("Customer"))
                        {
                            // Nếu là Customer, điều hướng đến trang Home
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
                else
                {
                    // Nếu không tìm thấy người dùng với email đã nhập
                    ModelState.AddModelError("", "Không tìm thấy người dùng với email này.");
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
        public async Task LoginByGoogle()
        {
            await HttpContext.ChallengeAsync(GoogleDefaults.AuthenticationScheme, new AuthenticationProperties
            {
                RedirectUri = Url.Action("GoogleResponse")
            });
        }

        public async Task<IActionResult> GoogleResponse()
        {

            var result = await HttpContext
               .AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
            if (!result.Succeeded)
            {
                //Nếu xác thực ko thành công quay về trang login
                return RedirectToAction("Login");
            }
            var claims = result.Principal.Identities.FirstOrDefault().Claims.Select(claim => new
            {
                claim.Issuer,
                claim.OriginalIssuer,
                claim.Type,
                claim.Value
            });
            // return Json(claims);
            var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            string UserName = email;
           
            //check xem user có tồn tại không
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser == null)
            {
                //nếu user không tồn tại trong db thì tạo user mới với password hashed mặc định 1-9
                var passwordHasher = new PasswordHasher<AppUserModel>();
                var hasedPassword = passwordHasher.HashPassword(null, "123456789");
                //tạo user mới 
                var newUser = new AppUserModel { UserName = UserName, Email = email, };
                newUser.PasswordHash = hasedPassword;
                var CreateUserResult = await _userManager.CreateAsync(newUser);
                if (!CreateUserResult.Succeeded)
                {
                    TempData["error"] = "Đăng ký tài khoản thất bai vui lòng thử lại sau";
                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    // Gán vai trò "Customer" cho người dùng mới
                    var addRoleResult = await _userManager.AddToRoleAsync(newUser, "Customer");
                    await _signInManager.SignInAsync(newUser, isPersistent: false);
                    TempData["success"] = "Đăng ký tài khoản thành công";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                //User đã tồn tại thì đăng nhập luôn vs existingUser
                await _signInManager.SignInAsync(existingUser, isPersistent: false);
                TempData["success"] = "Đăng nhập thành công";
            }
            return RedirectToAction("Index", "Home");
        }
        public async Task LoginByFacebook()
        {
            // Kích hoạt xác thực Facebook
            await HttpContext.ChallengeAsync(FacebookDefaults.AuthenticationScheme, new AuthenticationProperties
            {
                RedirectUri = Url.Action("FacebookResponse")
            });
        }
        public async Task<IActionResult> FacebookResponse()
        {
            var result = await HttpContext
                .AuthenticateAsync(FacebookDefaults.AuthenticationScheme);

            if (!result.Succeeded)
            {
                // Nếu xác thực không thành công, quay lại trang login
                return RedirectToAction("Login");
            }

            var claims = result.Principal.Identities.FirstOrDefault().Claims.Select(claim => new
            {
                claim.Issuer,
                claim.OriginalIssuer,
                claim.Type,
                claim.Value
            });

            var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            string UserName = email;

            // Kiểm tra xem người dùng có tồn tại không
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser == null)
            {
                // Nếu người dùng không tồn tại trong DB, tạo người dùng mới với mật khẩu mặc định
                var passwordHasher = new PasswordHasher<AppUserModel>();
                var hashedPassword = passwordHasher.HashPassword(null, "123456789");

                // Tạo người dùng mới
                var newUser = new AppUserModel { UserName = UserName, Email = email };
                newUser.PasswordHash = hashedPassword;

                var createUserResult = await _userManager.CreateAsync(newUser);
                if (!createUserResult.Succeeded)
                {
                    TempData["error"] = "Đăng ký tài khoản thất bại. Vui lòng thử lại sau.";
                    return RedirectToAction("Login", "Account");
                }
                else
                {
                    // Gán vai trò "Customer" cho người dùng mới
                    var addRoleResult = await _userManager.AddToRoleAsync(newUser, "Customer");

                    if (!addRoleResult.Succeeded)
                    {
                        TempData["error"] = "Gán vai trò thất bại. Vui lòng thử lại sau.";
                        return RedirectToAction("Login", "Account");
                    }

                    await _signInManager.SignInAsync(newUser, isPersistent: false);
                    TempData["success"] = "Đăng ký tài khoản thành công";
                    return RedirectToAction("Index", "Home");
                }
            }
            else
            {
                // Nếu người dùng đã tồn tại, đăng nhập ngay
                await _signInManager.SignInAsync(existingUser, isPersistent: false);
                TempData["success"] = "Đăng nhập thành công";
            }

            return RedirectToAction("Index", "Home");
        }


        // Action để xem và chỉnh sửa thông tin người dùng
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            // Lấy người dùng hiện tại
            var user = await _userManager.GetUserAsync(User);
            string imageUserProfile = "/images/profile-pictures/default-avatar.png";
            if (user == null)
            {
                return RedirectToAction("Login", "Account"); // Nếu không có người dùng, chuyển hướng về trang đăng nhập
            }
            else
            {
                // Kiểm tra xem người dùng có ảnh đại diện cá nhân hay không
                imageUserProfile = user.ImageUserProfile ?? "/images/default-avatar.png";

                // Truyền dữ liệu vào ViewData để có thể sử dụng trong View và Layout
                ViewData["UserImage"] = imageUserProfile;
                ViewData["UserName"] = user.UserName; // Hoặc thông tin nào bạn muốn thêm
            }

            // Lấy các vai trò của người dùng
            var roles = await _userManager.GetRolesAsync(user);

            // Truyền thông tin người dùng và các vai trò vào view
            ViewBag.Roles = roles; // Đưa vai trò vào ViewBag để truyền dữ liệu cho view
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdatePhoneNumber(string phoneNumber)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account"); // Nếu không có người dùng, chuyển hướng về trang đăng nhập
            }

            user.PhoneNumber = phoneNumber;
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["success"] = "Số điện thoại đã được cập nhật thành công.";
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return RedirectToAction("Profile");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAddress(string address)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("Login", "Account"); // Nếu không có người dùng, chuyển hướng về trang đăng nhập
            }

            user.Address = address;
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["success"] = "Địa chỉ đã được cập nhật thành công.";
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            return RedirectToAction("Profile");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateImage(IFormFile profileImage)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            if (profileImage != null && profileImage.Length > 0)
            {
                // Kiểm tra nếu người dùng có hình ảnh cũ
                if (!string.IsNullOrEmpty(user.ImageUserProfile))
                {
                    // Lấy đường dẫn hình ảnh cũ
                    var oldImagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", user.ImageUserProfile.TrimStart('/'));

                    // Kiểm tra và xóa hình ảnh cũ nếu tồn tại
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }

                // Tạo tên file mới bằng cách kết hợp tên file gốc với thời gian hiện tại
                var fileExtension = Path.GetExtension(profileImage.FileName); // Lấy phần mở rộng của file (ví dụ: .jpg, .png)
                var newFileName = $"{Path.GetFileNameWithoutExtension(profileImage.FileName)}_{DateTime.Now.ToString("yyyyMMddHHmmss")}{fileExtension}";

                // Lưu hình ảnh vào thư mục "wwwroot/images/profile-pictures"
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images/profile-pictures", newFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await profileImage.CopyToAsync(stream);
                }

                // Lưu đường dẫn hình ảnh vào cơ sở dữ liệu
                user.ImageUserProfile = "/images/profile-pictures/" + newFileName;
                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    TempData["success"] = "Hình ảnh đã được cập nhật thành công.";
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                    }
                }
            }
            else
            {
                TempData["error"] = "Vui lòng chọn một tệp hình ảnh để tải lên.";
            }

            return RedirectToAction("Profile");
        }






    }
}
