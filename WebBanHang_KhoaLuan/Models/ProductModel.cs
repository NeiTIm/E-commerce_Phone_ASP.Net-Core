using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebBanHang_KhoaLuan.Models.Repository.Validation;


namespace WebBanHang_KhoaLuan.Models
{
    public class ProductModel
    {
        [Key]
        public int ProductID { get; set; }
        [Required, Range(1, int.MaxValue, ErrorMessage = "Chọn 1 thương hiệu ")]
        [ForeignKey("Brand")]
        public int BrandID { get; set; }
        [Required, Range(1, int.MaxValue, ErrorMessage = "Chọn 1 danh mục")]
        [ForeignKey("Category")]
        public int CategoryID { get; set; }

        public BrandModel? Brand { get; set; }
        public CategoryModel? Category { get; set; }
        public string? Slug { get; set; }
        [Required(ErrorMessage = "Yêu cầu nhập tên sản phẩm")]
        [StringLength(255)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Yêu cầu nhập giá sản phẩm")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? DiscountPrice { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal? CapitalPrice { get; set; }
        [Required(ErrorMessage = "Yêu cầu nhập mô tả sản phẩm")]
        public string Description { get; set; }

    
        public int? Quantity { get; set; }

   
        public int? SoldQuantity { get; set; }

     
        public DateTime CreatedDate { get; set; }

    
        public DateTime? UpdatedDate { get; set; }
        public string? Image { get; set; }
        [NotMapped]
        [FileExtension]
        [Required(ErrorMessage = "Yêu cầu chọn hình ảnh sản phẩm")]
        public IFormFile? ImageUpload { get; set; }
        public ICollection<ProductImageModel>? ProductImages { get; set; } = new List<ProductImageModel>();

        public string? VideoUrl { get; set; }  // Để lưu URL video
       
        public ICollection<ProductVariantModel>? Variants { get; set; }
    }
}
