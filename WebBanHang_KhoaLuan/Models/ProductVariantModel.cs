using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Repository.Validation;

namespace WebBanHang_KhoaLuan.Models
{
    public class ProductVariantModel
    {

        [Key]
        public int VariantID { get; set; }

        [ForeignKey("Product")]
        public int ProductID { get; set; }

        [Required]
        [StringLength(255)]
        public string VariantName { get; set; }

        [Required]
        [StringLength(255)]
        public string VariantValue { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal VariantPrice { get; set; }

     
        public int? StockQuantity { get; set; }

       
        public int? SoldQuantity { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

      
        public DateTime? UpdatedDate { get; set; }
       
        [NotMapped]
        [FileExtension]
        public IFormFile? ImageUpload { get; set; }
        public string? ImageURL { get; set; }

        public ICollection<ProductImageModel>? ProductImages { get; set; } = new List<ProductImageModel>();
        public ProductModel? Product { get; set; }
        public ICollection<ProductVariantImageModel>? VariantImages { get; set; }


    }
}
