using System.ComponentModel.DataAnnotations;

namespace WebBanHang_KhoaLuan.Models
{
    public class OfferModel
    {
        [Key]
        public int Id { get; set; }
        public string Icon { get; set; }        // Example: "fas fa-gift"
        public string Color { get; set; }       // Example: "bg-danger"
        public string Title { get; set; }       // Example: "Save up to 2,000,000đ"
        public string Description { get; set; } // Example: "when paying online"
    }
}
