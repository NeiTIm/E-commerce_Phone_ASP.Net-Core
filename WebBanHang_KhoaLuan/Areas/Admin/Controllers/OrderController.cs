using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebBanHang_KhoaLuan.Areas.Admin.Models;
using WebBanHang_KhoaLuan.Areas.Admin.Repository;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Repository;
using WebBanHang_KhoaLuan.Models.ViewModels;
using WebBanHang_KhoaLuan.Areas.Admin.Repository.Iterator;
using WebBanHang_KhoaLuan.Areas.Admin.Repository.State;
using WebBanHang_KhoaLuan.Service.Emails;

namespace WebBanDT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin,Employee")] // Cả Admin và Employee đều có thể truy cập
    public class OrderController : Controller
    {
        private readonly AppDbContext _dataContext;
        private readonly IEmailSender _emailSender;

        public OrderController(AppDbContext context, IEmailSender emailSender)
        {
            _dataContext = context;
            _emailSender = emailSender;
        }

        // Chỉ Admin mới có quyền xóa đơn hàng
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _dataContext.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            return View(order);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _dataContext.Orders.FirstOrDefaultAsync(o => o.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }

            var orderDetails = await _dataContext.OrderDetails
                .Where(od => od.OrderCode == order.OrderCode)
                .ToListAsync();

            _dataContext.OrderDetails.RemoveRange(orderDetails);
            _dataContext.Orders.Remove(order);
            await _dataContext.SaveChangesAsync();

            TempData["success"] = "Đơn hàng đã được xóa thành công";
            return RedirectToAction("Index");
        }

        //không sử dụng Iterator
        //public async Task<IActionResult> Index(int? status, DateTime? startDate, DateTime? endDate)
        //{
        //    var orders = _dataContext.Orders.AsQueryable();

        //    // Lọc theo ngày tạo
        //    if (startDate.HasValue)
        //    {
        //        orders = orders.Where(o => o.CreatedDate >= startDate.Value);
        //    }
        //    if (endDate.HasValue)
        //    {
        //        orders = orders.Where(o => o.CreatedDate <= endDate.Value);
        //    }

        //    // Lọc theo trạng thái đơn hàng
        //    if (status.HasValue)
        //    {
        //        orders = orders.Where(o => o.Status == status.Value);
        //    }

        //    var orderList = await orders.ToListAsync();
        //    ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(OrderStatus)));

        //    return View(orderList);
        //}
        //Có sử dụng Iterator
        public async Task<IActionResult> Index(int? status, DateTime? startDate, DateTime? endDate)
        {
            var ordersQuery = _dataContext.Orders.AsQueryable();

            if (startDate.HasValue)
                ordersQuery = ordersQuery.Where(o => o.CreatedDate >= startDate.Value);

            if (endDate.HasValue)
                ordersQuery = ordersQuery.Where(o => o.CreatedDate <= endDate.Value);

            if (status.HasValue)
                ordersQuery = ordersQuery.Where(o => o.Status == status.Value);

            var orderList = await ordersQuery.ToListAsync();

            // Sử dụng Iterator để duyệt danh sách đơn hàng
            OrderCollection orderCollection = new OrderCollection();
            foreach (var order in orderList)
            {
                orderCollection.AddOrder(order);
            }

            IIterator<OrderModel> iterator = orderCollection.CreateIterator();
            List<OrderModel> result = new();

            while (iterator.HasNext())
            {
                result.Add(iterator.Next());
            }

            ViewBag.StatusList = new SelectList(Enum.GetValues(typeof(OrderStatus)));

            return View(result);
        }

        //public async Task<IActionResult> GetOrderDetails(string orderCode)
        //{
        //    var order = await _dataContext.Orders
        //        .Where(o => o.OrderCode == orderCode)
        //        .FirstOrDefaultAsync();

        //    if (order == null)
        //    {
        //        return NotFound();
        //    }

        //    // Lấy các chi tiết đơn hàng từ OrderDetails
        //    var orderDetails = await _dataContext.OrderDetails
        //        .Where(od => od.OrderCode == orderCode)
        //        .Select(od => new OrderDetailViewModel
        //        {
        //            OrderCode = od.OrderCode,
        //            ProductName = od.Product.Name,
        //            Price = (decimal)od.Price,
        //            Quantity = od.Quantity
        //        }).ToListAsync();

        //    decimal total = 0;
        //    decimal discountAmount = 0;

        //    // Tính tổng tiền
        //    foreach (var item in orderDetails)
        //    {
        //        total += item.SubTotal;
        //    }

        //    // Kiểm tra mã giảm giá (nếu có)
        //    if (!string.IsNullOrEmpty(order.CouponCode))
        //    {
        //        var coupon = await _dataContext.Coupons
        //            .FirstOrDefaultAsync(c => c.Name == order.CouponCode && c.Status == 1 && c.DateExpired >= DateTime.Now);

        //        if (coupon != null)
        //        {
        //            discountAmount = ApplyCouponDiscount(total, coupon); // Tính toán giảm giá
        //        }
        //    }

        //    total -= discountAmount; // Trừ đi giá trị giảm giá

        //    // Truyền thông tin vào View
        //    ViewBag.Total = total;
        //    ViewBag.ShippingCost = order.ShippingCost;
        //    ViewBag.DiscountAmount = discountAmount;

        //    return View(orderDetails); // Trả về chi tiết đơn hàng
        //}

        //public decimal ApplyCouponDiscount(decimal originalPrice, CouponModel coupon)
        //{
        //    decimal discountAmount = 0;

        //    if (coupon.DiscountType == 0) // Giảm theo phần trăm
        //    {
        //        discountAmount = originalPrice * (coupon.DiscountValue / 100);
        //    }
        //    else if (coupon.DiscountType == 1) // Giảm theo số tiền cố định
        //    {
        //        discountAmount = coupon.DiscountValue;
        //    }

        //    return discountAmount;
        //}






        public async Task<IActionResult> ViewOrder(string orderCode)
        {
            var detailsOrder = await _dataContext.OrderDetails
                .Include(od => od.Product)
                .Include(od => od.ProductVariant)
                .Include(od => od.Voucher) // Bao gồm Voucher nếu có
                .Include(od => od.User) // Bao gồm thông tin người dùng nếu cần
                .Include(od => od.Rating) // Bao gồm thông tin đánh giá nếu có
                .Include(od => od.Comment) // Bao gồm thông tin bình luận nếu có
                .Include(od => od.Warranty) // Bao gồm thông tin bảo hành nếu có

                .Where(od => od.OrderCode == orderCode)
                .ToListAsync();

            var order = await _dataContext.Orders
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode);

            if (order == null)
            {
                return NotFound();
            }

            ViewBag.ShippingCost = order.ShippingCost;
            ViewBag.Status = order.Status;
            return View(detailsOrder);
        }
        public async Task<IActionResult> ViewOrderPartial(string orderCode)
        {
            var detailsOrder = await _dataContext.OrderDetails
                .Include(od => od.Product)
                .Include(od => od.ProductVariant)
                .Include(od => od.Voucher)
                .Include(od => od.User)
                .Include(od => od.Rating)
                .Include(od => od.Comment)
                .Include(od => od.Warranty)
                .Where(od => od.OrderCode == orderCode)
                .ToListAsync();

            var order = await _dataContext.Orders
                .FirstOrDefaultAsync(o => o.OrderCode == orderCode);

            if (order == null)
            {
                return NotFound();
            }

            ViewBag.ShippingCost = order.ShippingCost;
            ViewBag.Status = order.Status;
            return PartialView("_OrderDetailPartial", detailsOrder);
        }


        [HttpPost]
        public async Task<IActionResult> UpdateOrder(string orderCode, OrderStatus status)
        {
            var order = await _dataContext.Orders.FirstOrDefaultAsync(o => o.OrderCode == orderCode);
            if (order == null)
            {
                return NotFound();
            }

            order.Status = (int)status;
            _dataContext.Update(order);

            //// Chỉ cập nhật thống kê nếu đơn hàng được hoàn thành
            //if (status == OrderStatus.HoanThanh)
            //{
            //    var detailsOrder = await _dataContext.OrderDetails
            //        .Include(od => od.Product)
            //        .Where(od => od.OrderCode == orderCode)
            //        .Select(od => new
            //        {
            //            od.Quantity,
            //            od.Product.Price,
            //            od.Product.CapitalPrice
            //        }).ToListAsync();

            //    var statisticalModel = await _dataContext.Statisticals
            //        .FirstOrDefaultAsync(s => s.DateCreated.Date == order.CreatedDate.Date);

            //    if (statisticalModel != null)
            //    {
            //        foreach (var orderDetail in detailsOrder)
            //        {
            //            statisticalModel.Quantity += 1;
            //            statisticalModel.Sold += orderDetail.Quantity;
            //            statisticalModel.Revenue += orderDetail.Quantity * orderDetail.Price;
            //            statisticalModel.Profit += orderDetail.Quantity * (orderDetail.Price - orderDetail.CapitalPrice);
            //        }
            //        _dataContext.Update(statisticalModel);
            //    }
            //    else
            //    {
            //        int newQuantity = detailsOrder.Count;
            //        int newSold = detailsOrder.Sum(od => od.Quantity);
            //        double newRevenue = detailsOrder.Sum(od => od.Quantity * od.Price);
            //        double newProfit = detailsOrder.Sum(od => od.Quantity * (od.Price - od.CapitalPrice));

            //        statisticalModel = new StatisticalModel
            //        {
            //            DateCreated = order.CreatedDate,
            //            Quantity = newQuantity,
            //            Sold = newSold,
            //            Revenue = newRevenue,
            //            Profit = newProfit
            //        };

            //        _dataContext.Add(statisticalModel);
            //    }
            //}

            try
            {
                await _dataContext.SaveChangesAsync();
                return Ok(new { success = true, message = "Trạng thái đơn hàng đã được cập nhật thành công" });
            }
            catch
            {
                return StatusCode(500, "Xảy ra lỗi trong quá trình cập nhật đơn hàng");
            }
        }


        //[HttpGet]
        //public async Task<IActionResult> PaymentMomoInfo(string orderId)
        //{
        //    var momoInfo = await _dataContext.MomoInfos.FirstOrDefaultAsync(m => m.OrderId == orderId);
        //    if (momoInfo == null)
        //    {
        //        return NotFound();
        //    }
        //    return View(momoInfo);
        //}
        public enum OrderStatus
        {
            DonHangMoi = 1,       // Đơn hàng mới
            DangXuLy = 2,         // Đang xử lý
            DangGiaoHang = 3,     // Đang giao hàng
            HoanThanh = 4,        // Hoàn thành
            DaHuy = 5,            // Đã hủy
            BiTuChoi = 6          // Bị từ chối
        }
        //Không sử dụng StatePattern
        //[HttpPost]
        //public async Task<IActionResult> UpdateStatus(string orderId, int newStatus)
        //{
        //    var order = _dataContext.Orders.FirstOrDefault(o => o.OrderCode == orderId);
        //    if (order == null)
        //    {
        //        return Json(new { success = false, message = "Không tìm thấy đơn hàng." });
        //    }

        //    order.Status = newStatus;
        //    _dataContext.SaveChanges();

        //    // Gửi email thông báo cập nhật trạng thái đơn hàng
        //    await SendOrderStatusEmail1(order);

        //    return Json(new { success = true });
        //}
        //private async Task SendOrderStatusEmail1(OrderModel order)
        //{
        //    string statusMessage = order.Status switch
        //    {
        //        (int)OrderStatus.DonHangMoi => "Đơn hàng mới đã được tạo.",
        //        (int)OrderStatus.DangXuLy => "Đơn hàng của bạn đang được xử lý.",
        //        (int)OrderStatus.DangGiaoHang => "Đơn hàng của bạn đang được giao.",
        //        (int)OrderStatus.HoanThanh => "Đơn hàng của bạn đã hoàn thành.",
        //        (int)OrderStatus.DaHuy => "Đơn hàng của bạn đã bị hủy.",
        //        (int)OrderStatus.BiTuChoi => "Đơn hàng của bạn đã bị từ chối.",
        //        _ => "Trạng thái đơn hàng không xác định."
        //    };

        //    string subject = "Cập nhật trạng thái đơn hàng";
        //    string message = $"<p>Xin chào {order.UserName},</p>" +
        //                     $"<p>Trạng thái đơn hàng <strong>{order.OrderCode}</strong> của bạn đã thay đổi:</p>" +
        //                     $"<p><strong>{statusMessage}</strong></p>" +
        //                     "<p>Xin cảm ơn!</p>";

        //    await _emailSender.SendEmailAsync(order.UserEmail, subject, message);
        //}
     
        public class NewOrderState : IOrderState   //Sử dụng State Pattern
        {
            public void Handle(OrderModel order)
            {
                order.Status = (int)OrderStatus.DonHangMoi;
            }

            public string GetStatusMessage() => "Đơn hàng mới đã được tạo.";
        }

        public class ProcessingState : IOrderState
        {
            public void Handle(OrderModel order)
            {
                order.Status = (int)OrderStatus.DangXuLy;
            }

            public string GetStatusMessage() => "Đơn hàng của bạn đang được xử lý.";
        }

        public class ShippingState : IOrderState
        {
            public void Handle(OrderModel order)
            {
                order.Status = (int)OrderStatus.DangGiaoHang;
            }

            public string GetStatusMessage() => "Đơn hàng của bạn đang được giao.";
        }

        public class CompletedState : IOrderState
        {
            public void Handle(OrderModel order)
            {
                order.Status = (int)OrderStatus.HoanThanh;
            }

            public string GetStatusMessage() => "Đơn hàng của bạn đã hoàn thành.";
        }

        public class CanceledState : IOrderState
        {
            public void Handle(OrderModel order)
            {
                order.Status = (int)OrderStatus.DaHuy;
            }

            public string GetStatusMessage() => "Đơn hàng của bạn đã bị hủy.";
        }

        public class RejectedState : IOrderState
        {
            public void Handle(OrderModel order)
            {
                order.Status = (int)OrderStatus.BiTuChoi;
            }

            public string GetStatusMessage() => "Đơn hàng của bạn đã bị từ chối.";
        }
        public static class OrderStateFactory
        {
            public static IOrderState GetState(int status)
            {
                return status switch
                {
                    (int)OrderStatus.DonHangMoi => new NewOrderState(),
                    (int)OrderStatus.DangXuLy => new ProcessingState(),
                    (int)OrderStatus.DangGiaoHang => new ShippingState(),
                    (int)OrderStatus.HoanThanh => new CompletedState(),
                    (int)OrderStatus.DaHuy => new CanceledState(),
                    (int)OrderStatus.BiTuChoi => new RejectedState(),
                    _ => throw new ArgumentException("Trạng thái không hợp lệ.")
                };
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(string orderId, int newStatus)
        {
            var order = await _dataContext.Orders.FirstOrDefaultAsync(o => o.OrderCode == orderId);
            if (order == null)
            {
                return Json(new { success = false, message = "Không tìm thấy đơn hàng." });
            }

            try
            {
                // Lấy trạng thái từ Factory
                IOrderState state = OrderStateFactory.GetState(newStatus);
                order.SetState(state);

                _dataContext.Update(order);
                await _dataContext.SaveChangesAsync();

                // Gửi email thông báo
                await SendOrderStatusEmail(order, state.GetStatusMessage());

                return Json(new { success = true, message = "Cập nhật trạng thái thành công." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Lỗi: {ex.Message}" });
            }
        }

      

        private async Task SendOrderStatusEmail(OrderModel order, string statusMessage)
        {
            string subject = "Cập nhật trạng thái đơn hàng";
            string message = $"<p>Xin chào {order.UserName},</p>" +
                             $"<p>Trạng thái đơn hàng <strong>{order.OrderCode}</strong> của bạn đã thay đổi:</p>" +
                             $"<p><strong>{statusMessage}</strong></p>" +
                             "<p>Xin cảm ơn!</p>";

            await _emailSender.SendEmailAsync(order.UserEmail, subject, message);
        }

    }
}
