using WebBanHang_KhoaLuan.Models;

namespace WebBanHang_KhoaLuan.Areas.Admin.Models.ViewModel
{
    public class OffersIndexViewModel
    {
        public List<OfferModel> Offers { get; set; }
        public List<SpecialOfferModel> SpecialOffers { get; set; }
    }
}
