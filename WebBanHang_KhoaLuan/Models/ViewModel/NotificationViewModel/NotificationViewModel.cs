namespace WebBanHang_KhoaLuan.Models.ViewModel.NotificationViewModel
{
    public class NotificationViewModel
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public IFormFile? ImageFile { get; set; }
        public string Link { get; set; }
    }
}
