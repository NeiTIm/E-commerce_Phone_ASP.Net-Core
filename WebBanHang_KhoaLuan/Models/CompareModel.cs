using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebBanHang_KhoaLuan.Models
{
	public class CompareModel
	{
		[Key]
		public int Id { get; set; }
        [ForeignKey("ProductId")]
        public int ProductId {  get; set; }
        [ForeignKey("UserId")]
        public string UserId { get; set; }
        
        public AppUserModel User { get; set; }
        public ProductModel Product { get; set; }
	}
}
