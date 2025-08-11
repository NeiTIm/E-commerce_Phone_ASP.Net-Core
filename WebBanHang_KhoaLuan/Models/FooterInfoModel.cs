using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class FooterInfoModel
    {
        [Key]
        public int Id { get; set; }
        public string BrandName { get; set; }
        public string BrandLogo { get; set; }
        public string Description { get; set; }
        public string Address { get; set; }
        public string Hotline { get; set; }
        public string Email { get; set; }
        public string OpeningHours { get; set; }
        public string MapLink { get; set; }

    }

}
