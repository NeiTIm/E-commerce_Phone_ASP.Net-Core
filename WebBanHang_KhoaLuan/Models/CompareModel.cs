using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanHang_KhoaLuan.Models
{
	public class CompareModel
	{
		[Key]
		public int Id { get; set; }
     
        public int ProductId {  get; set; }
     
        public int? ProductVariantId { get; set; }

        public string? SessionId { get; set; } // guest user (cookie)

        public string? UserId { get; set; }
        [ForeignKey("UserId")]
        public AppUserModel? User { get; set; }

        [ForeignKey("ProductId")]
        public ProductModel Product { get; set; }

        [ForeignKey("ProductVariantId")]
        public ProductVariantModel? ProductVariant { get;set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
