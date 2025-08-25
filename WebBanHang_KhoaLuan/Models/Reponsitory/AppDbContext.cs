using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;



namespace WebBanHang_KhoaLuan.Models.Reponsitory
{
	public class AppDbContext : IdentityDbContext<AppUserModel>
	{
		public AppDbContext(DbContextOptions<AppDbContext> options):base(options) 
		{
		
		}

        public DbSet<BrandModel> Brands { get; set; }// thương hiệu sản phẩm
        public DbSet<CategoryModel> Categories { get; set; }// danh mục sản phẩm
        public DbSet<ProductModel> Products { get; set; }// sản phẩm
        public DbSet<ProductImageModel> ProductImages { get; set; }// hình ảnh của sản phẩm
        public DbSet<ProductVariantModel> ProductVariants { get; set; }// biến thể sản phẩm
        public DbSet<ProductVariantImageModel> ProductVariantImages { get; set; }// hình ảnh của biến thể sản phẩm
     
        public DbSet<SliderModel> Sliders { get; set; }// thanh trượt hiển thị sản phẩm nổi bật

        public DbSet<OrderDetailModel> OrderDetails { get; set; }// chi tiết đơn hàng
        public DbSet<OrderModel> Orders { get; set; }// đơn hàng của người dùng
        public DbSet<VoucherModel> Vouchers { get; set; }// voucher áp dụng cho sản phẩm hoặc đơn hàng
        public DbSet<SearchHistoryModel> SearchHistories { get; set; } // DbSet cho SearchHistory
        public DbSet<ProductViewHistoryModel> ProductViewHistories { get; set; }// lịch sử xem sản phẩm của người dùng
        public DbSet<FavoriteModel> Favorites { get; set; }// yêu thích sản phẩm của người dùng
        public DbSet<SpinRewardModel> SpinRewards { get; set; }// phần thưởng quay thưởng
        public DbSet<UserSpinLogModel> UserSpinLogs { get; set; }// nhật ký quay thưởng của người dùng
        public DbSet<UserVoucherModel> UserVouchers { get; set; }// voucher của người dùng
        public DbSet<UserPointWalletModel> UserPointWallets { get; set; }// ví điểm của người dùng
        public DbSet<PointToVoucherExchangeModel> PointToVoucherExchanges { get; set; }// đổi điểm lấy voucher
        public DbSet<VoucherProductModel> VoucherProducts { get; set; }// sản phẩm áp dụng voucher
        public DbSet<UserSpinTicketModel> UserSpinTickets { get; set; }// vé quay thưởng của người dùng

        public DbSet<MessageModel> Messages { get; set; }// tin nhắn giữa người dùng và quản trị viên
        public DbSet<WarrantyModel> Warranties { get; set; }// bảo hành sản phẩm

        //
        public DbSet<RatingModel> Ratings { get; set; }// đánh giá sản phẩm
        public DbSet<CommentModel> Comments { get; set; }// bình luận

        //
        public DbSet<SupplierModel> Suppliers { get; set; }//nhà cung cấp
        public DbSet<InventoryTransactionModel> InventoryTransactions { get; set; } // giao dịch kho
        public DbSet<DiscountModel> Discounts { get; set; }//giảm giá
        //
        public DbSet<CompareModel> Compare { get; set; }// so sánh
        //
        public DbSet<ProductPerformanceModel> ProductPerformances { get; set; }// hiệu năng sản phẩm
        public DbSet<ProductBatteryModel> ProductBatteries { get; set; } // hiệu năng pin sản phẩm
        public DbSet<ProductCameraModel> ProductCameras { get; set; } // camera sản phẩm
        public DbSet<ProductSpecialFeaturesModel> ProductSpecialFeatures { get; set; } // tính năng đặc biệt sản phẩm
        //
        public DbSet<NotificationModel> Notifications { get; set; }// thông báo cho người dùng
        public DbSet<NotificationUserModel> NotificationUsers { get; set; }// thông báo cho người dùng
        public DbSet<NotificationTargetUserModel> TargetUsers { get; set; }// thông báo cho người dùng mục tiêu

        //
        public DbSet<VnPayModel> VnPayInfos { get; set; } // thông tin thanh toán VnPay
        public DbSet<MomoInfoModel> MomoInfos { get; set; } // thông tin thanh toán Momo

        public DbSet<StoreInfoModel> StoreInfos { get; set; }
        public DbSet<CommitmentModel> Commitments { get; set; }
        public DbSet<WhyChooseUsModel> WhyChooseUs { get; set; } // Lý do chọn chúng tôi
        public DbSet<FooterInfoModel> FooterInfos { get; set; } // Thông tin chân trang
        //
        public DbSet<OfferModel> Offers { get; set; } // các ưu đãi trên trang chủ
        public DbSet<SpecialOfferModel> SpecialOffers { get; set; } // các ưu đãi đặc biệt trên trang chủ
    }
}
