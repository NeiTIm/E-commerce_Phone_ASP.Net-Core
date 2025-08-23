using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Models
{
    public class CartItemModel
    {
     
        // ID của sản phẩm
        public int ProductId { get; set; }
        // ID của biến thể sản phẩm (nếu có)
        public int? VariantId { get; set; }
        // Tên sản phẩm
        public string ProductName { get; set; }
        // Tên của biến thể sản phẩm
        public string VariantName { get; set; }
        // Số lượng của sản phẩm trong giỏ hàng
        public int Quantity { get; set; }
        // Giá sản phẩm
        public decimal Price { get; set; }
        // Hình ảnh của sản phẩm
        public string Image { get; set; }
        // Hình ảnh của biến thể (nếu có)
        public string VariantImage { get; set; }
        // Mức giảm giá của sản phẩm
        public decimal Discount { get; set; }

        // Tổng tiền của sản phẩm trong giỏ (số lượng x giá)
        public decimal Total
        {
            get { return Quantity * Price; }
        }
        [NotMapped]
        public string VietQrUrl
        {
            get
            {
                string bankCode = "970436"; // Vietcombank
                string accountNo = "1031249530";
                string accountName = "VY TRUNG TIEN";
                string description = $"Thanh toan san pham {ProductName}";

                return $"https://img.vietqr.io/image/{bankCode}-{accountNo}-qr_only.png" +
                       $"?amount={Total}&addInfo={Uri.EscapeDataString(description)}&accountName={Uri.EscapeDataString(accountName)}";
            }
        }
        // Constructor mặc định
        public CartItemModel() { }

        // Constructor cho sản phẩm chính (không có biến thể)
        public CartItemModel(ProductModel product, AppDbContext context)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "Product cannot be null");
            }

            // Lấy thông tin sản phẩm chính từ ProductModel
            ProductId = product.ProductID;
            ProductName = product.Name;
            Image = product.Image; // Lấy hình ảnh sản phẩm chính
            Quantity = 1; // Mặc định số lượng là 1 khi thêm vào giỏ

            // Kiểm tra xem sản phẩm có chương trình giảm giá không
            var activeDiscount = context.Discounts
                .Where(d => d.ProductID == product.ProductID
                            && d.DiscountStartDate <= DateTime.Now
                            && d.DiscountEndDate >= DateTime.Now)
                .OrderByDescending(d => d.CreatedDate)
                .FirstOrDefault();

            if (activeDiscount != null && activeDiscount.DiscountPrice.HasValue)
            {
                // Nếu có giảm giá, áp dụng giá giảm
                Price = product.Price;
                Discount = product.Price - activeDiscount.DiscountPrice.Value;
            }
            else
            {
                // Nếu không có giảm giá, giá sản phẩm là giá gốc
                Price = product.Price;
                Discount = 0;
            }
        }

        // Constructor cho biến thể sản phẩm (có sự khác biệt về kiểu dáng, màu sắc...)
        public CartItemModel(ProductVariantModel variant, AppDbContext context)
        {
            if (variant == null)
            {
                throw new ArgumentNullException(nameof(variant), "Variant cannot be null");
            }

            // Lấy thông tin sản phẩm từ biến thể
            var product = variant.Product; // Lấy thông tin sản phẩm chính từ variant
            if (product == null)
            {
                throw new InvalidOperationException("Product information is missing for the variant");
            }

            // Thiết lập các thuộc tính của sản phẩm và biến thể
            ProductId = variant.ProductID;
            ProductName = $"{product.Name} - {variant.VariantName}"; // Tên sản phẩm + tên biến thể
            VariantId = variant.VariantID; // Lưu ID biến thể
            VariantImage = variant.ImageURL; // Hình ảnh của biến thể
            Quantity = 1; // Mặc định số lượng là 1 khi thêm vào giỏ

            // Kiểm tra xem biến thể có chương trình giảm giá không
            var activeDiscount = context.Discounts
                .Where(d => d.ProductID == variant.ProductID
                            && d.ProductVariantID == variant.VariantID
                            && d.DiscountStartDate <= DateTime.Now
                            && d.DiscountEndDate >= DateTime.Now)
                .OrderByDescending(d => d.CreatedDate)
                .FirstOrDefault();

            if (activeDiscount != null && activeDiscount.DiscountPrice.HasValue)
            {
                // Nếu có giảm giá, áp dụng giá giảm cho biến thể
                Price = variant.VariantPrice;
                Discount = variant.VariantPrice - activeDiscount.DiscountPrice.Value; // Tính mức giảm giá
            }
            else
            {
                // Nếu không có giảm giá, giá của biến thể là giá gốc
                Price = variant.VariantPrice;
                Discount = 0; // Không có giảm giá
            }
        }

        // Hàm kiểm tra số lượng hàng tồn kho có đủ để mua không
        public bool ValidateStock(AppDbContext context)
        {
            // Kiểm tra số lượng tồn kho của sản phẩm hoặc biến thể
            if (VariantId > 0)
            {
                var variant = context.ProductVariants
                    .FirstOrDefault(v => v.VariantID == VariantId);
                return variant?.StockQuantity >= Quantity;
            }
            else
            {
                var product = context.Products
                    .FirstOrDefault(p => p.ProductID == ProductId);
                return product?.Quantity >= Quantity;
            }
        }

        // Hàm tính giá cuối cùng của sản phẩm sau khi áp dụng giảm giá (nếu có)
        // Tham số context: Đối tượng AppDbContext để truy cập cơ sở dữ liệu
        // Trả về: Giá cuối cùng (giá giảm nếu có, hoặc giá gốc nếu không có giảm giá)
        //public async Task<decimal> GetFinalPrice(AppDbContext context)
        //{
        //    // Truy vấn cơ sở dữ liệu để tìm chương trình giảm giá đang hoạt động
        //    // Điều kiện: 
        //    // - Giảm giá áp dụng cho sản phẩm (ProductID trùng khớp)
        //    // - Nếu VariantId là 0 (sản phẩm không có biến thể) hoặc khớp với ProductVariantID
        //    // - Thời gian giảm giá còn hiệu lực (từ DiscountStartDate đến DiscountEndDate)
        //    // Sắp xếp theo CreatedDate giảm dần để lấy chương trình giảm giá mới nhất
        //    var activeDiscount = await context.Discounts
        //        .Where(d => d.ProductID == ProductId &&
        //                   (VariantId == 0 || d.ProductVariantID == VariantId) &&
        //                   d.DiscountStartDate <= DateTime.Now &&
        //                   d.DiscountEndDate >= DateTime.Now)
        //        .OrderByDescending(d => d.CreatedDate)
        //        .FirstOrDefaultAsync();

        //    // Kiểm tra nếu có chương trình giảm giá và giá giảm hợp lệ
        //    if (activeDiscount?.DiscountPrice != null)
        //    {
        //        // Trả về giá giảm từ chương trình giảm giá
        //        return activeDiscount.DiscountPrice.Value;
        //    }

        //    // Nếu không có chương trình giảm giá hoặc giá giảm không hợp lệ, trả về giá gốc
        //    return Price;
        //}
    }
}
