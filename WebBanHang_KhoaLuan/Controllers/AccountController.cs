
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Facebook;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebBanHang_KhoaLuan.Migrations;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Enums;
using WebBanHang_KhoaLuan.Models.Reponsitory;
using WebBanHang_KhoaLuan.Models.Repository;

using WebBanHang_KhoaLuan.Models.ViewModel.AccountViewModel;
using WebBanHang_KhoaLuan.Models.ViewModel.OrderViewModel;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUserModel> _userManager;
        private readonly SignInManager<AppUserModel> _signInManager;
        private readonly AppDbContext _dataContext;

        public AccountController(UserManager<AppUserModel> userManager, SignInManager<AppUserModel> signInManager, AppDbContext dataContext)
        {
            // Khởi tạo các dịch vụ cần thiết
            _userManager = userManager;
            _signInManager = signInManager;
            _dataContext = dataContext;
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
                var existingUserByName = await _userManager.FindByNameAsync(model.Name);
                if (existingUserByName != null)
                {
                    ModelState.AddModelError("Name", "Tên người dùng đã tồn tại.");
                }

                var existingUserByEmail = await _userManager.FindByEmailAsync(model.Email);
                if (existingUserByEmail != null)
                {
                    ModelState.AddModelError("Email", "Email đã được sử dụng.");
                }

                var existingUserByPhone = await _userManager.Users
                    .FirstOrDefaultAsync(u => u.PhoneNumber == model.PhoneNumber);
                if (existingUserByPhone != null)
                {
                    ModelState.AddModelError("PhoneNumber", "Số điện thoại đã được sử dụng.");
                }

                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                AppUserModel users = new AppUserModel
                {
                    FullName = model.Name,
                    Email = model.Email,
                    UserName = model.Name,
                    PhoneNumber = model.PhoneNumber,
                    CreatedDate = DateTime.Now,
                };

                var result = await _userManager.CreateAsync(users, model.Password);

                if (result.Succeeded)
                {
                    var roleResult = await _userManager.AddToRoleAsync(users, "Customer");
                    if (!roleResult.Succeeded)
                    {
                        foreach (var error in roleResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                        return View(model);
                    }

                    // Tạo UserSpinTicket với 1 lượt quay ban đầu
                    var spinTicket = new UserSpinTicketModel
                    {
                        UserID = users.Id,
                        Tickets = 1,
                        LastLoginDate = DateTime.Now
                    };
                    _dataContext.UserSpinTickets.Add(spinTicket);
                    // ✅ Tạo thông báo chào mừng + mã voucher
                    var welcomeNotification = new NotificationModel
                    {
                        Title = "Chào mừng đến với TTD Shop!",
                        Message = "Bạn đã nhận được mã giảm giá 50% cho đơn hàng đầu tiên: FIRSTACCOUNT5",
                        CreatedAt = DateTime.Now,
                        Type = NotificationType.Promotion,
                        SentToAuthenticated = true,
                        IsPersonal = true,
                        TargetUserId = users.Id,
                        NotificationUsers = new List<NotificationUserModel>
                        {
                            new NotificationUserModel
                            {
                                UserId = users.Id,
                                IsRead = false,
                                ReceivedAt = DateTime.UtcNow
                            }
                        }
                    };
                    _dataContext.Notifications.Add(welcomeNotification);
                    // ✅ Gán voucher ID 1010 cho người dùng mới
                    var userVoucher = new UserVoucherModel
                    {
                        UserID = users.Id,
                        VoucherID = 1010,
                        ReceivedDate = DateTime.Now,
                        Status = "Chưa sử dụng"
                    };
                    _dataContext.UserVouchers.Add(userVoucher);

                    await _dataContext.SaveChangesAsync();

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
                var user = await _userManager.FindByEmailAsync(model.Email);

                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe, false);

                    if (result.Succeeded)
                    {
                        // Cập nhật lượt quay
                        var spinTicket = await _dataContext.UserSpinTickets
                            .FirstOrDefaultAsync(u => u.UserID == user.Id);

                        if (spinTicket != null)
                        {
                            var lastLoginDate = spinTicket.LastLoginDate.Date;
                            var today = DateTime.Now.Date;
                            if (today > lastLoginDate)
                            {
                                spinTicket.Tickets += 1;
                                spinTicket.LastLoginDate = DateTime.Now;
                                _dataContext.UserSpinTickets.Update(spinTicket);
                                await _dataContext.SaveChangesAsync();
                            }
                        }
                        else
                        {
                            // Nếu chưa có record, tạo mới với 1 lượt quay
                            spinTicket = new UserSpinTicketModel
                            {
                                UserID = user.Id,
                                Tickets = 1,
                                LastLoginDate = DateTime.Now
                            };
                            _dataContext.UserSpinTickets.Add(spinTicket);
                            await _dataContext.SaveChangesAsync();
                        }

                        var roles = await _userManager.GetRolesAsync(user);

                        if (roles.Contains("Admin"))
                        {
                            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                        }
                        else if (roles.Contains("Customer"))
                        {
                            return RedirectToAction("Index", "Home");
                        }else if (roles.Contains("Employee"))
                        {
                            return RedirectToAction("Index", "Order", new { area = "Admin" });
                        }
                        else if (roles.Contains("Support"))
                        {
                            return RedirectToAction("Index", "SupportChat", new { area = "Admin" });
                        }
                        else
                        {
                            ModelState.AddModelError("", "Vai trò người dùng không xác định.");
                            return View(model);
                        }
                    }
                    else
                    {
                        ModelState.AddModelError("", "Email hoặc mật khẩu không đúng, đăng nhập không thành công.");
                        return View(model);
                    }
                }
                else
                {
                    ModelState.AddModelError("", "Không tìm thấy người dùng với email này.");
                    return View(model);
                }
            }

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
            var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
            if (!result.Succeeded)
            {
                return RedirectToAction("Login");
            }

            var claims = result.Principal.Identities.FirstOrDefault()?.Claims.Select(claim => new
            {
                claim.Type,
                claim.Value
            });

            var email = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            string userName = email;

            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser == null)
            {
                var passwordHasher = new PasswordHasher<AppUserModel>();
                var hashedPassword = passwordHasher.HashPassword(null, "123456789");

                var newUser = new AppUserModel
                {
                    UserName = userName,
                    Email = email,
                    PasswordHash = hashedPassword
                };

                var createUserResult = await _userManager.CreateAsync(newUser);
                if (!createUserResult.Succeeded)
                {
                    TempData["error"] = "Đăng ký tài khoản thất bại, vui lòng thử lại sau.";
                    return RedirectToAction("Login", "Account");
                }

                // ✅ Gán vai trò Customer
                await _userManager.AddToRoleAsync(newUser, "Customer");

                // ✅ Thêm lượt quay đầu tiên
                var spinTicket = new UserSpinTicketModel
                {
                    UserID = newUser.Id,
                    Tickets = 1,
                    LastLoginDate = DateTime.Now
                };
                _dataContext.UserSpinTickets.Add(spinTicket);

                // ✅ Tạo thông báo cá nhân với mã voucher
                var welcomeNotification = new NotificationModel
                {
                    Title = "Chào mừng bạn đến với TTD Shop!",
                    Message = "Bạn đã nhận được mã giảm giá 50% cho đơn hàng đầu tiên: FIRSTACCOUNT5",
                    CreatedAt = DateTime.Now,
                    Type = NotificationType.Promotion,
                    SentToAuthenticated = true,
                    IsPersonal = true,
                    TargetUserId = newUser.Id,
                    NotificationUsers = new List<NotificationUserModel>
            {
                new NotificationUserModel
                {
                    UserId = newUser.Id,
                    IsRead = false,
                    ReceivedAt = DateTime.UtcNow
                }
            }
                };
                _dataContext.Notifications.Add(welcomeNotification);
                // ✅ Gán voucher ID 1010 cho người dùng mới
                var userVoucher = new UserVoucherModel
                {
                    UserID = newUser.Id,
                    VoucherID = 1010,
                    ReceivedDate = DateTime.Now,
                    Status = "Chưa sử dụng"
                };
                _dataContext.UserVouchers.Add(userVoucher);
                // ✅ Lưu thay đổi
                await _dataContext.SaveChangesAsync();

                // ✅ Đăng nhập
                await _signInManager.SignInAsync(newUser, isPersistent: false);
                TempData["success"] = "Đăng ký tài khoản thành công";
                return RedirectToAction("Index", "Home");
            }
            else
            {
                // ✅ Nếu user đã tồn tại -> đăng nhập luôn
                await _signInManager.SignInAsync(existingUser, isPersistent: false);
                TempData["success"] = "Đăng nhập thành công";
                return RedirectToAction("Index", "Home");
            }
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

        [HttpGet]
        public async Task<IActionResult> History(string searchTerm = "", int statusFilter = 0, string sortColumn = "CreatedDate", string sortDirection = "desc", int page = 1, int pageSize = 10)
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userName = User.FindFirstValue(ClaimTypes.Name);

            var ordersQuery = _dataContext.Orders
                .Where(od => od.UserName == userName)
                .AsQueryable();

            // Search by OrderCode
            if (!string.IsNullOrEmpty(searchTerm))
            {
                ordersQuery = ordersQuery.Where(o => o.OrderCode.Contains(searchTerm));
            }

            // Filter by status
            if (statusFilter > 0)
            {
                ordersQuery = ordersQuery.Where(o => o.Status == statusFilter);
            }

            // Sorting
            switch (sortColumn)
            {
                case "OrderCode":
                    ordersQuery = sortDirection == "asc" ? ordersQuery.OrderBy(o => o.OrderCode) : ordersQuery.OrderByDescending(o => o.OrderCode);
                    break;
                case "VoucherCode":
                    ordersQuery = sortDirection == "asc" ? ordersQuery.OrderBy(o => o.VoucherCode) : ordersQuery.OrderByDescending(o => o.VoucherCode);
                    break;
                case "UserName":
                    ordersQuery = sortDirection == "asc" ? ordersQuery.OrderBy(o => o.UserName) : ordersQuery.OrderByDescending(o => o.UserName);
                    break;
                case "UserEmail":
                    ordersQuery = sortDirection == "asc" ? ordersQuery.OrderBy(o => o.UserEmail) : ordersQuery.OrderByDescending(o => o.UserEmail);
                    break;
                case "PhoneNumber":
                    ordersQuery = sortDirection == "asc" ? ordersQuery.OrderBy(o => o.PhoneNumber) : ordersQuery.OrderByDescending(o => o.PhoneNumber);
                    break;
                case "Address":
                    ordersQuery = sortDirection == "asc" ? ordersQuery.OrderBy(o => o.Address) : ordersQuery.OrderByDescending(o => o.Address);
                    break;
                case "CreatedDate":
                default:
                    ordersQuery = sortDirection == "asc" ? ordersQuery.OrderBy(o => o.CreatedDate) : ordersQuery.OrderByDescending(o => o.CreatedDate);
                    break;
            }

            // Pagination
            var totalItems = await ordersQuery.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            var orders = await ordersQuery.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            // Status Filter Dropdown
            var statusList = new List<SelectListItem>
    {
        new SelectListItem { Value = "", Text = "Tất cả trạng thái" },
        new SelectListItem { Value = "1", Text = "Đơn hàng mới" },
        new SelectListItem { Value = "2", Text = "Đang xử lý" },
        new SelectListItem { Value = "3", Text = "Đang giao hàng" },
        new SelectListItem { Value = "4", Text = "Hoàn thành" },
        new SelectListItem { Value = "5", Text = "Đã hủy" },
        new SelectListItem { Value = "6", Text = "Bị từ chối" }
    };
            ViewBag.StatusList = new SelectList(statusList, "Value", "Text", statusFilter);

            ViewBag.UserName = userName;
            ViewBag.SearchTerm = searchTerm;
            ViewBag.StatusFilter = statusFilter;
            ViewBag.SortColumn = sortColumn;
            ViewBag.SortDirection = sortDirection;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = totalPages;

            return View(orders);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(string orderCode)
        {
            if (string.IsNullOrEmpty(orderCode))
            {
                //return Json(new { success = false, message = "Mã đơn hàng không hợp lệ." });
                TempData["error"] = "Mã đơn hàng không hợp lệ.";
                return RedirectToAction("History");
            }

            var order = await _dataContext.Orders.FirstOrDefaultAsync(o => o.OrderCode == orderCode);
            if (order == null)
            {
                //return Json(new { success = false, message = "Không tìm thấy đơn hàng." });
                TempData["error"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction("History");
            }

            // Nếu đơn đã hủy rồi
            if (order.Status == 5)
            {
               // return Json(new { success = false, message = "Đơn hàng đã bị hủy và không thể thay đổi." });
                TempData["error"] = "Đơn hàng đã bị hủy và không thể thay đổi.";
                return RedirectToAction("History");
            }

            // Nếu đơn hàng mới thì cho phép khách hủy
            if (order.Status == 1)
            {
                order.Status = 5; // Đã hủy
                order.StatusDescription = "Đơn hàng đã được hủy bởi khách hàng.";
                _dataContext.Orders.Update(order);
                await _dataContext.SaveChangesAsync();
                //return Json(new { success = true, message = "Đơn hàng đã được hủy." });
                TempData["success"] = "Đơn hàng đã được hủy.";
                return RedirectToAction("History");
            }

            // Các trạng thái khác yêu cầu duyệt
            //return Json(new { success = false, message = "Bạn không thể hủy đơn hàng ở trạng thái hiện tại. Vui lòng liên hệ hỗ trợ." });
            TempData["error"] = "Bạn không thể hủy đơn hàng ở trạng thái hiện tại. Vui lòng liên hệ hỗ trợ.";
            return RedirectToAction("History");
        }

        public IActionResult OrderDetails(string ordercode)
        {
            // Lấy thông tin đơn hàng theo OrderCode
            var order = _dataContext.Orders
                .Where(o => o.OrderCode == ordercode)
                .FirstOrDefault();

            if (order == null)
            {
                return NotFound(); // Nếu không tìm thấy đơn hàng
            }

            // Lấy chi tiết đơn hàng
            var orderDetails = _dataContext.OrderDetails
                .Where(od => od.OrderCode == ordercode)
                .Include(od => od.Product)
                .Include(od => od.ProductVariant)
                .ToList();

            // Recalculate TotalAmount and DiscountAmount based on OrderDetails
            decimal totalAmount = 0;
            decimal totalDiscount = 0;

            foreach (var item in orderDetails)
            {
                totalAmount += item.Price * item.Quantity; // Sum of price * quantity for all items
                totalDiscount += item.Discount ?? 0; // Sum of discounts for all items
            }

            // Update the order object with the recalculated values
            order.TotalAmount = totalAmount - totalDiscount; // Total after item-level discounts
            order.DiscountAmount = order.DiscountAmount ?? 0; // Preserve any order-level discount, or set to 0 if null

            // Tạo model cho view
            var model = new OrderDetailsViewModel
            {
                Order = order,
                OrderDetails = orderDetails
            };

            return View(model); // Trả về view cùng với model
        }
        // Action để xem và chỉnh sửa thông tin người dùng
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            // Lấy giỏ hàng từ session
            List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();

            // Tính tổng số lượng sản phẩm trong giỏ hàng
            int cartItemCount = cartItems.Sum(x => x.Quantity);

            // Lưu số lượng sản phẩm trong ViewBag để hiển thị trên giao diện
            ViewBag.CartItemCount = cartItemCount;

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
        public async Task<IActionResult> UpdatePassword(ChangePasswordViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

           

            var passwordCheck = await _userManager.CheckPasswordAsync(user, model.CurrentPassword);
            if (!passwordCheck)
            {
                TempData["error"] = "Mật khẩu hiện tại không đúng.";
                return RedirectToAction("Profile");
            }
            if (model.NewPassword != model.ConfirmNewPassword)
            {
                TempData["error"] = "Mật khẩu và xác nhận mật khẩu không khớp.";
                return RedirectToAction("Profile");
            }

            var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
            if (result.Succeeded)
            {
                TempData["success"] = "Mật khẩu đã được thay đổi.";
            }
            else
            {
                TempData["error"] = "Mật khẩu phải dài trên 6 kí tự có IN HOA có số 0...9 và có kí tự đặc biệt";
            }

            return RedirectToAction("Profile");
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
