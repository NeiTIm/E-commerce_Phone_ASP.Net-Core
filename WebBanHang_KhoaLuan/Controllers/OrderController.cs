using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Controllers
{
    public class OrderController : Controller
    {
        private readonly AppDbContext _dataContext;
       

        public OrderController(AppDbContext context)
        {
            _dataContext = context;
          
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(string orderCode)
        {
            if (string.IsNullOrEmpty(orderCode))
            {
                return Json(new { success = false, message = "Mã đơn hàng không hợp lệ." });
            }

            var order = await _dataContext.Orders.FirstOrDefaultAsync(o => o.OrderCode == orderCode);
            if (order == null)
            {
                return Json(new { success = false, message = "Không tìm thấy đơn hàng." });
            }

            // Nếu đơn đã hủy rồi
            if (order.Status == 5)
            {
                return Json(new { success = false, message = "Đơn hàng đã bị hủy và không thể thay đổi." });
            }

            // Nếu đơn hàng mới thì cho phép khách hủy
            if (order.Status == 1)
            {
                order.Status = 5; // Đã hủy
                order.StatusDescription = "Đơn hàng đã được hủy bởi khách hàng.";
                _dataContext.Orders.Update(order);
                await _dataContext.SaveChangesAsync();
                return Json(new { success = true, message = "Đơn hàng đã được hủy." });
            }

            // Các trạng thái khác yêu cầu duyệt
            return Json(new { success = false, message = "Bạn không thể hủy đơn hàng ở trạng thái hiện tại. Vui lòng liên hệ hỗ trợ." });
        }

    }
}
