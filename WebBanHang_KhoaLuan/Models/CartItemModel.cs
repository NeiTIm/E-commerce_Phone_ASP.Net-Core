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
        public CartItemModel(ProductModel product)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "Product cannot be null");
            }

            ProductId = product.ProductID;
            ProductName = product.Name;

            decimal price;

            // Kiểm tra giảm giá sản phẩm
            if (product.Price == product.DiscountPrice)
            {
                // Nếu Price và DiscountPrice bằng nhau, lấy Price
                price = product.Price;
                Discount = 0;  // Nếu không có giảm giá, Discount = 0
            }
            else
            {
                // Nếu DiscountPrice có giá trị, lấy DiscountPrice, nếu không thì lấy 0
                price = product.DiscountPrice.HasValue && product.DiscountPrice.Value > 0
                    ? product.DiscountPrice.Value
                    : product.Price;

                Discount = product.Price - price;  // Tính toán giảm giá nếu có
            }

            Price = price;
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
            ProductName = $"{product.Name} - {variant.VariantName}"; // Tên sản phẩm + tên biến thể

            // Kiểm tra giá của biến thể
            Price = variant.VariantPrice;

            Quantity = 1;  // Mặc định số lượng là 1 khi thêm vào giỏ
            VariantImage = variant.ImageURL; // Lấy hình ảnh biến thể

            VariantId = variant.VariantID; // Lưu ID biến thể vào giỏ hàng
        }
        
    }
}
