using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Areas.Admin.Controllers
{
	[Area("Admin")]
    [Route("Admin/User")]
    [Authorize(Roles = "Admin")] // Chỉ cho phép người dùng có vai trò Admin
    public class UserController : Controller
    {
        private readonly UserManager<AppUserModel> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDbContext _dataContext;
        public UserController(AppDbContext context,UserManager<AppUserModel> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _dataContext=context;
        }
        [HttpGet]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            var usersWithRoles = await (from u in _dataContext.Users
                                        join ur in _dataContext.UserRoles on u.Id equals ur.UserId into userRoles
                                        from ur in userRoles.DefaultIfEmpty() // Left join
                                        join r in _dataContext.Roles on ur.RoleId equals r.Id into roles
                                        from r in roles.DefaultIfEmpty() // Left join
                                        select new
                                        {
                                            User = u,
                                            RoleName = r == null ? "Không có vai trò" : r.Name // Kiểm tra null thay vì dùng toán tử ?. 
                                        }).ToListAsync();

            return View(usersWithRoles);
        }

        [HttpGet]
        [Route("Create")]
        public async Task<IActionResult> Create()
        {
            var roles=await _roleManager.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "Id", "Name");
            return View(new AppUserModel());
        }
        [HttpPost]
        [Route("Create")]
        public async Task<IActionResult> Create(AppUserModel user)
        {
           if(ModelState.IsValid)
            {
                var createUserResult= await _userManager.CreateAsync(user,user.PasswordHash);//tao user thanh cong
                if(createUserResult.Succeeded)
                {
                    var createUser=await _userManager.FindByEmailAsync(user.Email);//tim user dua vao email
                    var userId=createUser.Id;//lay User Id
                    var role=_roleManager.FindByIdAsync(user.RoleId);   //lay role id
                    ////gan quyen
                    var addToRoleResult = await _userManager.AddToRoleAsync(createUser, role.Result.NormalizedName);
                    if (!addToRoleResult.Succeeded)
                    {
                        foreach (var error in createUserResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                    return RedirectToAction("Index","User");
                }
                else
                {
                    AddIdentityErrors(createUserResult);
                    return View(user);
                }
            }
            else
            {
                TempData["error"] = "Model có 1 vài thứ đang bị lỗi";
                List<string> errors = new List<string>();
                foreach (var value in ModelState.Values)
                {
                    foreach (var error in value.Errors)
                    {
                        errors.Add(error.ErrorMessage);
                    }
                }
                string errorMassage = string.Join("\n", errors);
                return BadRequest(errorMassage);
            }
            var roles = await _roleManager.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "Id", "Name");
            return View(user);
        }
        [HttpGet]
        [Route("Edit")]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            var roles = await _roleManager.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "Id", "Name");
            return View(user);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Edit")]
        public async Task<IActionResult> Edit(string id, AppUserModel user)
        {
            var existingUser = await _userManager.FindByIdAsync(id); // Lấy người dùng theo id
            if (existingUser == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                // Cập nhật thông tin người dùng
                existingUser.UserName = user.UserName;
                existingUser.Email = user.Email;
                existingUser.PhoneNumber = user.PhoneNumber;

                // Cập nhật vai trò của người dùng
                var currentRoles = await _userManager.GetRolesAsync(existingUser); // Lấy các vai trò hiện tại của người dùng
                var selectedRole = await _roleManager.FindByIdAsync(user.RoleId); // Lấy vai trò mới từ dropdown

                // Gỡ bỏ tất cả các vai trò hiện tại của người dùng
                var removeRolesResult = await _userManager.RemoveFromRolesAsync(existingUser, currentRoles);
                if (!removeRolesResult.Succeeded)
                {
                    AddIdentityErrors(removeRolesResult); // Thêm lỗi vào ModelState nếu không gỡ bỏ thành công
                    return View(existingUser);
                }

                // Thêm vai trò mới cho người dùng
                var addToRoleResult = await _userManager.AddToRoleAsync(existingUser, selectedRole.Name);
                if (!addToRoleResult.Succeeded)
                {
                    AddIdentityErrors(addToRoleResult); // Thêm lỗi vào ModelState nếu không thêm vai trò thành công
                    return View(existingUser);
                }

                // Cập nhật thông tin người dùng trong cơ sở dữ liệu
                var updateResult = await _userManager.UpdateAsync(existingUser);
                if (updateResult.Succeeded)
                {
                    return RedirectToAction("Index", "User"); // Nếu thành công, chuyển hướng về trang danh sách người dùng
                }
                else
                {
                    AddIdentityErrors(updateResult); // Thêm lỗi nếu không cập nhật thành công
                    return View(existingUser);
                }
            }

            // Nếu validation không thành công
            var roles = await _roleManager.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "Id", "Name");
            TempData["error"] = "Model validation failed.";
            var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
            string errorMessage = string.Join("\n", errors);
            return View(existingUser);
        }


        [HttpGet]
        [Route("Delete")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            // Lấy tất cả Orders của user
            var orders = _dataContext.Orders.Where(o => o.UserId == id).ToList();

            foreach (var order in orders)
            {
                // Lấy order details của order
                var orderDetails = _dataContext.OrderDetails.Where(od => od.OrderDetailId == order.OrderId).ToList();

                foreach (var od in orderDetails)
                {
                    // Xóa warranties liên quan
                    var warranties = _dataContext.Warranties.Where(w => w.OrderDetailID == od.OrderDetailId);
                    _dataContext.Warranties.RemoveRange(warranties);
                }

                // Xóa order details
                _dataContext.OrderDetails.RemoveRange(orderDetails);
            }

            // Xóa orders
            _dataContext.Orders.RemoveRange(orders);

            await _dataContext.SaveChangesAsync();
            // Xóa tất cả UserSpinTickets liên quan
            var spinTickets = _dataContext.UserSpinTickets.Where(s => s.UserID == id);
            _dataContext.UserSpinTickets.RemoveRange(spinTickets);

            await _dataContext.SaveChangesAsync();
            // Xóa các tin nhắn mà user là người nhận
            var receivedMessages = _dataContext.Messages.Where(m => m.ReceiverId == id);
            _dataContext.Messages.RemoveRange(receivedMessages);

            // Xóa các tin nhắn mà user là người gửi (nếu có)
            var sentMessages = _dataContext.Messages.Where(m => m.SenderId == id);
            _dataContext.Messages.RemoveRange(sentMessages);

            await _dataContext.SaveChangesAsync();
            // Xóa các lịch sử tìm kiếm của user
            var searchHistories = _dataContext.SearchHistories.Where(s => s.UserId == id);
            _dataContext.SearchHistories.RemoveRange(searchHistories);
            await _dataContext.SaveChangesAsync();
            // Xóa các lịch sử xem sản phẩm của user
            var productViewHistories = _dataContext.ProductViewHistories.Where(p => p.UserID == id);
            _dataContext.ProductViewHistories.RemoveRange(productViewHistories);
            await _dataContext.SaveChangesAsync();
            // Cuối cùng xóa user
            var deleteResult = await _userManager.DeleteAsync(user);
            if (!deleteResult.Succeeded)
                return View("Error");

            TempData["success"] = "Người dùng đã được xóa thành công";
            return RedirectToAction("Index");
        }



        private void AddIdentityErrors(IdentityResult identityResult)
        {
            foreach(var error in identityResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
        


    }
}
