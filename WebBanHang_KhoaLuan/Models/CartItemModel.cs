using WebBanHang_KhoaLuan.Models.Repository;

namespace WebBanHang_KhoaLuan.Models
{
    public class CartItemModel
    {
        public int ProductId { get; set; }
        public int VariantId { get; set; } // ID của biến thể
        public string ProductName { get; set; }
        public string VariantName { get; set; } // Thêm thuộc tính này để lưu tên biến thể
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
        public string VariantImage { get; set; } // Hình ảnh của biến thể
        public decimal Discount { get; set; }
        public decimal Total
        {
            get { return Quantity * Price; }
        }

        public CartItemModel() { }

        // Constructor cho sản phẩm chính
        public CartItemModel(ProductModel product, AppDbContext context)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "Product cannot be null");
            }

            ProductId = product.ProductID;
            ProductName = product.Name;
            Image = product.Image; // Lấy hình ảnh sản phẩm chính
            Quantity = 1; // Mặc định số lượng là 1 khi thêm vào giỏ

            // Kiểm tra chương trình giảm giá từ DiscountModel
            var activeDiscount = context.Discounts
                .Where(d => d.ProductID == product.ProductID
                            && d.DiscountStartDate <= DateTime.Now
                            && d.DiscountEndDate >= DateTime.Now)
                .OrderByDescending(d => d.CreatedDate)
                .FirstOrDefault();

            if (activeDiscount != null && activeDiscount.DiscountPrice.HasValue)
            {
                Price = activeDiscount.DiscountPrice.Value; // Ép kiểu rõ ràng
                Discount = product.Price - activeDiscount.DiscountPrice.Value;
            }
            else
            {
                Price = product.Price;
                Discount = 0;
            }
        }

        // Constructor cho biến thể
        public CartItemModel(ProductVariantModel variant, AppDbContext context)
        {
            if (variant == null)
            {
                throw new ArgumentNullException(nameof(variant), "Variant cannot be null");
            }

            // Sử dụng thông tin của sản phẩm chính từ variant
            var product = variant.Product; // Đảm bảo Product đã được nạp
            if (product == null)
            {
                throw new InvalidOperationException("Product information is missing for the variant");
            }

            ProductId = variant.ProductID;
            ProductName = $"{product.Name} - {variant.VariantName}"; // Tên sản phẩm + tên biến thể
            VariantId = variant.VariantID; // Lưu ID biến thể
            VariantImage = variant.ImageURL; // Lấy hình ảnh biến thể
            Quantity = 1; // Mặc định số lượng là 1 khi thêm vào giỏ

            // Kiểm tra chương trình giảm giá cho biến thể từ DiscountModel
            var activeDiscount = context.Discounts
                .Where(d => d.ProductID == variant.ProductID
                            && d.ProductVariantID == variant.VariantID
                            && d.DiscountStartDate <= DateTime.Now
                            && d.DiscountEndDate >= DateTime.Now)
                .OrderByDescending(d => d.CreatedDate)
                .FirstOrDefault();

            if (activeDiscount != null && activeDiscount.DiscountPrice.HasValue)
            {
                Price = activeDiscount.DiscountPrice.Value; // decimal, không cần ép kiểu
                Discount = variant.VariantPrice - activeDiscount.DiscountPrice.Value; // Tính giảm giá
            }
            else
            {
                Price = variant.VariantPrice; // Giá gốc của biến thể
                Discount = 0; // Không có giảm giá
            }
        }
    }
}
