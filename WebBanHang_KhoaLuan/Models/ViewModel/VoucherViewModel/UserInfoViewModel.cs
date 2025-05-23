namespace WebBanHang_KhoaLuan.Models.ViewModel.VoucherViewModel
{
    public class UserInfoViewModel
    {
        public List<UserVoucherModel> Vouchers { get; set; }
        public UserPointWalletModel PointWallet { get; set; }
        public string UserName { get; set; } // Optional: for displaying user info
    }

}
