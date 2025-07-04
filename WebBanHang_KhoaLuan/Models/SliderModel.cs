using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using WebBanHang_KhoaLuan.Models.Repository.Validation;

namespace WebBanHang_KhoaLuan.Models
{
	public class SliderModel
	{
		public int Id { get; set; }
		[Required(ErrorMessage = "Yêu cầu không được bỏ trống tên slider")]
		public string Name { get; set; }
		[Required(ErrorMessage = "Yêu cầu không được bỏ trống mô tả")]
		public string Description { get; set; }
		public int? Status {  get; set; }
		public string Image {  get; set; }
		[NotMapped]
        [FileExtension]
        public IFormFile? ImageUpload { get; set; }
        // Thêm trường Link đơn giản
        public string? Link { get; set; }  // Trường Link để lưu URL

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

    }
}


