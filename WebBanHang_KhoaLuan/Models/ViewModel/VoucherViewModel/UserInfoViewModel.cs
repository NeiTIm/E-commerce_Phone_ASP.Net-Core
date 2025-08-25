namespace WebBanHang_KhoaLuan.Models.ViewModel.VoucherViewModel
{
    public class UserInfoViewModel
    {
        /// <summary>
        /// Danh sách voucher mà user đã nhận (có thể trùng với UserVouchers)
        /// </summary>
        public List<UserVoucherModel> Vouchers { get; set; } = new List<UserVoucherModel>();

        /// <summary>
        /// Danh sách quan hệ Voucher - Product (dùng để lấy sản phẩm cụ thể của voucher)
        /// </summary>
        public List<VoucherProductModel> VoucherProducts { get; set; } = new List<VoucherProductModel>();

        /// <summary>
        /// Danh sách user vouchers (thường là quan hệ giữa user và voucher)
        /// </summary>
        public List<UserVoucherModel> UserVouchers { get; set; } = new List<UserVoucherModel>();

        /// <summary>
        /// Ví điểm thưởng của user
        /// </summary>
        public UserPointWalletModel PointWallet { get; set; }

        /// <summary>
        /// Tên người dùng (tuỳ chọn, chỉ để hiển thị)
        /// </summary>
        public string UserName { get; set; }
    }
}
