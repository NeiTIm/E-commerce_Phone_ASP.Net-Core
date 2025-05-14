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
        public decimal Total
        {
            get { return Quantity * Price; }
        }

        public CartItemModel() { }

        // Constructor cho sản phẩm chính
        public CartItemModel(ProductModel product)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "Product cannot be null");
            }

            ProductId = product.ProductID;
            ProductName = product.Name;

            // Kiểm tra nếu Price và CapitalPrice bằng nhau
            if (product.Price == product.CapitalPrice)
            {
                Price = product.Price;  // Nếu Price và CapitalPrice bằng nhau, lấy Price
            }
            else
            {
                Price = product.CapitalPrice ?? 0;  // Nếu CapitalPrice là null, sử dụng giá trị mặc định là 0

            }

            Quantity = 1;  // Mặc định số lượng là 1 khi thêm vào giỏ
            Image = product.Image;  // Lấy hình ảnh sản phẩm chính
        }


        // Constructor cho biến thể
        // Constructor cho biến thể
        public CartItemModel(ProductVariantModel variant, AppDbContext context)
        {
            // Sử dụng thông tin của sản phẩm chính từ variant (sản phẩm chính đã được liên kết với biến thể)
            var product = variant.Product; // Đảm bảo rằng Product đã được nạp từ trước, có thể sử dụng eager loading
            if (variant == null)
            {
                throw new ArgumentNullException(nameof(variant), "Variant cannot be null");
            }

            ProductId = variant.ProductID;
            ProductName = $"{product.Name ?? "Tên sản phẩm không có"} - {variant.VariantName}: {variant.VariantValue}"; // Tên sản phẩm + tên và giá trị biến thể

            // Kiểm tra giá của biến thể
            Price = variant.VariantPrice;

            Quantity = 1;  // Mặc định số lượng là 1 khi thêm vào giỏ
            Image = variant.ImageURL; // Lấy hình ảnh biến thể

            VariantId = variant.VariantID; // Lưu ID biến thể vào giỏ hàng
        }

    }
}
