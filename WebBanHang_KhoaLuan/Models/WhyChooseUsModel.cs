using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class WhyChooseUsModel
    {
        [Key]
        public int Id { get; set; }
        public string SectionTitle { get; set; }
        public string IconClass { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
