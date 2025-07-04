//using Microsoft.AspNetCore.Identity;
//using System.ComponentModel.Design;

//using WebBanHang_KhoaLuan.Models;

//using Microsoft.EntityFrameworkCore;
//using WebBanHang_KhoaLuan.Service.Emails;
//using WebBanHang_KhoaLuan.Models.Reponsitory;


//namespace WebBanHang_KhoaLuan.Service.Checkout
//{
//    public class CheckoutService
//    {
//        private readonly AppDbContext _context;
//        private readonly IEmailSender _emailSender;
//        private readonly UserManager<AppUserModel> _userManager;

//        public CheckoutService(AppDbContext context, IEmailSender emailSender, UserManager<AppUserModel> userManager)
//        {
//            _context = context;
//            _emailSender = emailSender;
//            _userManager = userManager;
//        }
//        public class CheckoutResult
//        {
//            public OrderModel Order { get; set; }
//            public string Message { get; set; }
//        }
//        public async Task<CheckoutResult> ProcessCheckout(CheckoutRequest request, string userId, List<CartItemModel> cartItems)
//        {
//            using var transaction = await _context.Database.BeginTransactionAsync();
//            try
//            {
//                // 1. Validate stock
//                foreach (var item in cartItems)
//                {
//                    if (!item.ValidateStock(_context))
//                    {
//                        throw new InvalidOperationException($"Sản phẩm {item.ProductName} không đủ số lượng trong kho");
//                    }
//                }

//                // 2. Process voucher if applied
//                VoucherModel voucherModel = null;
//                decimal discountAmount = 0;

//                if (!string.IsNullOrEmpty(request.VoucherCode))
//                {
//                    var voucherResult = await ProcessVoucher(request.VoucherCode, userId, cartItems);
//                    discountAmount = voucherResult.DiscountAmount;
//                    voucherModel = voucherResult.Voucher;
//                }

//                // 3. Calculate order totals
//                var orderTotals = CalculateOrderTotals(cartItems, discountAmount);

//                // 4. Create order
//                var order = await CreateOrder(request, userId, orderTotals, voucherModel);

//                // 5. Create order details and update inventory
//                await ProcessOrderDetailsAndInventory(order, cartItems, userId);

//                // 6. Create warranty records
//                await CreateWarrantyRecords(order);

//                // 7. Update user spin tickets
//                await UpdateUserSpinTickets(userId);

//                // 8. Mark voucher as used if applicable
//                if (voucherModel != null)
//                {
//                    await MarkVoucherAsUsed(voucherModel.VoucherID, userId);
//                }

//                await transaction.CommitAsync();

//                return new CheckoutResult
//                {
//                    Order = order,
//                    Message = "Đặt hàng thành công"
//                };
//            }
//            catch (Exception ex)
//            {
//                await transaction.RollbackAsync();
//                throw new CheckoutException("Lỗi trong quá trình đặt hàng", ex);
//            }
//        }
//        private (decimal TotalAmount, decimal DiscountAmount, decimal ShippingCost) CalculateOrderTotals(
//            List<CartItemModel> cartItems,
//            decimal voucherDiscountAmount)
//        {
//            decimal totalAmount = cartItems.Sum(item => item.Price * item.Quantity);
//            decimal shippingCost = 0; // You can implement shipping cost calculation logic here

//            // Apply voucher discount
//            decimal finalAmount = totalAmount - voucherDiscountAmount + shippingCost;
//            finalAmount = Math.Max(finalAmount, 0); // Ensure total is not negative

//            return (finalAmount, voucherDiscountAmount, shippingCost);
//        }

//        private decimal CalculateVoucherDiscount(VoucherModel voucher, List<CartItemModel> cartItems)
//        {
//            if (voucher == null) return 0;

//            decimal totalDiscount = 0;
//            decimal cartTotal = cartItems.Sum(x => x.Price * x.Quantity);

//            switch (voucher.ApplyScope)
//            {
//                case "All":
//                    totalDiscount = voucher.DiscountType == "percentage"
//                        ? cartTotal * (voucher.DiscountValue / 100)
//                        : Math.Min(voucher.DiscountValue, cartTotal);
//                    break;

//                case "Product":
//                case "ProductList":
//                    var applicableProducts = _context.VoucherProducts
//                        .Where(vp => vp.VoucherID == voucher.VoucherID)
//                        .Select(vp => vp.ProductID)
//                        .ToList();

//                    foreach (var item in cartItems.Where(ci => applicableProducts.Contains(ci.ProductId)))
//                    {
//                        decimal itemTotal = item.Price * item.Quantity;
//                        decimal itemDiscount = voucher.DiscountType == "percentage"
//                            ? itemTotal * (voucher.DiscountValue / 100)
//                            : voucher.DiscountValue / applicableProducts.Count;
//                        totalDiscount += Math.Min(itemDiscount, itemTotal);
//                    }
//                    break;
//            }

//            return Math.Min(totalDiscount, cartTotal); // Ensure discount doesn't exceed total
//        }

//        private async Task<OrderModel> CreateOrder(
//            CheckoutRequest request,
//            string userId,
//            (decimal TotalAmount, decimal DiscountAmount, decimal ShippingCost) totals,
//            VoucherModel voucher)
//        {
//            var user = await _userManager.FindByIdAsync(userId);
//            var orderCode = await GenerateOrderCode();

//            var order = new OrderModel
//            {
//                OrderCode = orderCode,
//                UserId = userId,
//                UserName = user.UserName,
//                UserEmail = user.Email,
//                PhoneNumber = request.PhoneNumber,
//                Address = request.Address,
//                PaymentMethod = request.PaymentMethod,
//                Status = 1, // Pending
//                CreatedDate = DateTime.Now,
//                TotalAmount = totals.TotalAmount,
//                ShippingCost = totals.ShippingCost,
//                DiscountAmount = totals.DiscountAmount,
//                StatusDescription = "Đang chờ duyệt",
//                EstimatedDeliveryDate = DateTime.Now.AddDays(3),
//                VoucherCode = voucher?.Code,
//                VoucherId = voucher?.VoucherID
//            };

//            await _context.Orders.AddAsync(order);
//            await _context.SaveChangesAsync();

//            return order;
//        }

//        private async Task CreateWarrantyRecords(OrderModel order)
//        {
//            var orderDetails = await _context.OrderDetails
//                .Include(od => od.Product)
//                .Include(od => od.ProductVariant)
//                .Where(od => od.OrderCode == order.OrderCode)
//                .ToListAsync();

//            foreach (var detail in orderDetails)
//            {
//                var warranty = new WarrantyModel
//                {
//                    OrderDetailID = detail.OrderDetailId,
//                    ProductID = detail.ProductId,
//                    ProductVariantID = detail.ProductVariantId,
//                    UserID = order.UserId,
//                    WarrantyStartDate = order.CreatedDate,
//                    WarrantyEndDate = order.CreatedDate.AddMonths(
//                        detail.ProductVariant?.Product?.WarrantyPeriod ??
//                        detail.Product?.WarrantyPeriod ??
//                        12), // Default 12 months if not specified
//                    WarrantyStatus = 0, // Active
//                    CreatedDate = DateTime.Now,
//                    UpdatedDate = DateTime.Now
//                };

//                await _context.Warranties.AddAsync(warranty);
//            }

//            await _context.SaveChangesAsync();
//        }

//        private async Task MarkVoucherAsUsed(int voucherId, string userId)
//        {
//            var userVoucher = await _context.UserVouchers
//                .FirstOrDefaultAsync(uv =>
//                    uv.VoucherID == voucherId &&
//                    uv.UserID == userId &&
//                    uv.Status == "Chưa sử dụng");

//            if (userVoucher != null)
//            {
//                userVoucher.Status = "Đã sử dụng";
//                _context.UserVouchers.Update(userVoucher);
//                await _context.SaveChangesAsync();
//            }
//        }

//        private async Task UpdateUserSpinTickets(string userId)
//        {
//            var spinTicket = await _context.UserSpinTickets
//                .FirstOrDefaultAsync(u => u.UserID == userId);

//            if (spinTicket != null)
//            {
//                spinTicket.Tickets += 3; // Reward 3 tickets for purchase
//                _context.UserSpinTickets.Update(spinTicket);
//            }
//            else
//            {
//                spinTicket = new UserSpinTicketModel
//                {
//                    UserID = userId,
//                    Tickets = 3,
//                    LastLoginDate = DateTime.Now
//                };
//                await _context.UserSpinTickets.AddAsync(spinTicket);
//            }

//            await _context.SaveChangesAsync();
//        }

//        private async Task ValidateVoucher(VoucherModel voucher, string userId, List<CartItemModel> cartItems)
//        {
//            if (voucher == null)
//                throw new InvalidOperationException("Voucher không tồn tại");

//            // Check date validity
//            if (DateTime.Now < voucher.StartDate || DateTime.Now > voucher.EndDate)
//                throw new InvalidOperationException("Voucher đã hết hạn hoặc chưa có hiệu lực");

//            // Check quantity
//            if (voucher.Quantity <= 0)
//                throw new InvalidOperationException("Voucher đã hết lượt sử dụng");

//            // Check minimum order value
//            decimal cartTotal = cartItems.Sum(x => x.Price * x.Quantity);
//            if (cartTotal < voucher.MinOrderValue)
//                throw new InvalidOperationException($"Đơn hàng cần tối thiểu {voucher.MinOrderValue:N0} VNĐ để sử dụng voucher này");

//            // Check user usage limit
//            var userUsageCount = await _context.UserVouchers
//                .CountAsync(uv =>
//                    uv.UserID == userId &&
//                    uv.VoucherID == voucher.VoucherID &&
//                    uv.Status == "Đã sử dụng");

//            if (userUsageCount >= voucher.MaxUsagePerUser)
//                throw new InvalidOperationException("Bạn đã sử dụng tối đa số lần cho phép của voucher này");

//            // Check product applicability for product-specific vouchers
//            if (voucher.ApplyScope == "Product" || voucher.ApplyScope == "ProductList")
//            {
//                var applicableProducts = await _context.VoucherProducts
//                    .Where(vp => vp.VoucherID == voucher.VoucherID)
//                    .Select(vp => vp.ProductID)
//                    .ToListAsync();

//                if (!applicableProducts.Any())
//                    throw new InvalidOperationException("Voucher không áp dụng cho bất kỳ sản phẩm nào");

//                bool hasApplicableProduct = cartItems.Any(item => applicableProducts.Contains(item.ProductId));
//                if (!hasApplicableProduct)
//                    throw new InvalidOperationException("Giỏ hàng không có sản phẩm nào được áp dụng voucher này");
//            }
//        }

//        private async Task<string> GenerateOrderCode()
//        {
//            var lastOrder = await _context.Orders
//                .OrderByDescending(o => o.OrderCode)
//                .FirstOrDefaultAsync();

//            string newCode = lastOrder == null
//                ? "DH0001"
//                : $"DH{(int.Parse(lastOrder.OrderCode.Substring(2)) + 1).ToString("D4")}";

//            return newCode;
//        }
//        private async Task ProcessOrderDetailsAndInventory(OrderModel order, List<CartItemModel> cartItems, string userId)
//        {
//            foreach (var item in cartItems)
//            {
//                // Tạo chi tiết đơn hàng
//                var orderDetail = new OrderDetailModel
//                {
//                    OrderCode = order.OrderCode,
//                    ProductId = item.ProductId,
//                    ProductVariantId = item.VariantId,
//                    Quantity = item.Quantity,
//                    Price = item.Price,
                  
//                };
//                var orderModel =new OrderModel
//                {
                    
//                    UserId = userId,
//                    CreatedDate = DateTime.Now,
//                    TotalAmount = cartItems.Sum(x => x.Price * x.Quantity),
//                    Status = 1, // Pending
//                    StatusDescription = "Đang chờ duyệt",
//                    ShippingCost = 0, // Assuming no shipping cost for simplicity
//                    DiscountAmount = 0 // Assuming no discount for simplicity
//                };
//                await _context.OrderDetails.AddAsync(orderDetail);

//                // Cập nhật số lượng tồn kho
//                if (item.VariantId.HasValue)
//                {
//                    var variant = await _context.ProductVariants
//                        .FirstOrDefaultAsync(v => v.VariantID == item.VariantId);
//                    if (variant != null)
//                    {
//                        variant.StockQuantity -= item.Quantity;
//                        _context.ProductVariants.Update(variant);

//                        // Ghi lại giao dịch tồn kho
//                        var inventoryTransaction = new InventoryTransactionModel
//                        {
//                            ProductID = item.ProductId,
//                            ProductVariantID = item.VariantId,
//                            Quantity = item.Quantity,
//                            StockQuantity = variant.StockQuantity,
//                            TransactionType = "out",
//                            Reason = $"Xuất kho cho đơn hàng {order.OrderCode}",
//                            EmployeeID = userId,
//                            TransactionDate = DateTime.Now,
//                            CapitalPrice = item.Price
//                        };
//                        await _context.InventoryTransactions.AddAsync(inventoryTransaction);
//                    }
//                }
//                else
//                {
//                    var product = await _context.Products
//                        .FirstOrDefaultAsync(p => p.ProductID == item.ProductId);
//                    if (product != null)
//                    {
//                        product.Quantity -= item.Quantity;
//                        _context.Products.Update(product);

//                        // Ghi lại giao dịch tồn kho
//                        var inventoryTransaction = new InventoryTransactionModel
//                        {
//                            ProductID = item.ProductId,
//                            Quantity = item.Quantity,
//                            StockQuantity = product.Quantity,
//                            TransactionType = "out",
//                            Reason = $"Xuất kho cho đơn hàng {order.OrderCode}",
//                            EmployeeID = userId,
//                            TransactionDate = DateTime.Now,
//                            CapitalPrice = item.Price
//                        };
//                        await _context.InventoryTransactions.AddAsync(inventoryTransaction);
//                    }
//                }
//            }

//            await _context.SaveChangesAsync();
//        }
//        private async Task<(VoucherModel Voucher, decimal DiscountAmount)> ProcessVoucher(string voucherCode, string userId, List<CartItemModel> cartItems)
//        {
//            var voucher = await _context.Vouchers
//                .FirstOrDefaultAsync(v => v.Code == voucherCode && v.Status);

//            if (voucher == null)
//                throw new InvalidOperationException("Mã giảm giá không hợp lệ");

//            await ValidateVoucher(voucher, userId, cartItems);

//            var discountAmount = CalculateVoucherDiscount(voucher, cartItems);

//            voucher.Quantity -= 1;
//            _context.Vouchers.Update(voucher);
//            await _context.SaveChangesAsync();

//            return (voucher, discountAmount);
//        }
//    }
//}
