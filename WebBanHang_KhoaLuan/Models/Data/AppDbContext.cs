using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;



namespace WebBanHang_KhoaLuan.Models.Repository
{
	public class AppDbContext : IdentityDbContext<AppUserModel>


	{
		public AppDbContext(DbContextOptions<AppDbContext> options):base(options) 
		{
		
		}

        public DbSet<BrandModel> Brands { get; set; }
        public DbSet<CategoryModel> Categories { get; set; }
        public DbSet<ProductModel> Products { get; set; }
        public DbSet<ProductImageModel> ProductImages { get; set; }
        public DbSet<ProductVariantModel> ProductVariants { get; set; }
        public DbSet<ProductVariantImageModel> ProductVariantImages { get; set; }
        public DbSet<ProductQuantityModel> ProductQuantities { get; set; }
        public DbSet<SliderModel> Sliders { get; set; }
   
        public DbSet<OrderDetailModel> OrderDetails { get; set; }
        public DbSet<OrderModel> Orders { get; set; }
        public DbSet<VoucherModel> Vouchers { get; set; }
        public DbSet<SearchHistoryModel> SearchHistories { get; set; } // DbSet cho SearchHistory
        public DbSet<ProductViewHistoryModel> ProductViewHistories { get; set; }
        public DbSet<FavoriteModel> Favorites { get; set; }
        public DbSet<SpinRewardModel> SpinRewards { get; set; }
        public DbSet<UserSpinLogModel> UserSpinLogs { get; set; }
        public DbSet<UserVoucherModel> UserVouchers { get; set; }
        public DbSet<UserPointWalletModel> UserPointWallets { get; set; }
        public DbSet<PointToVoucherExchangeModel> PointToVoucherExchanges { get; set; }
        public DbSet<VoucherProductModel> VoucherProducts { get; set; }
        public DbSet<UserSpinTicketModel> UserSpinTickets { get; set; }

        public DbSet<MessageModel> Messages { get; set; }
        public DbSet<WarrantyModel> Warranties { get; set; }

        //
        public DbSet<RatingModel> Ratings { get; set; }
        public DbSet<CommentModel> Comments { get; set; }

        //
        public DbSet<SupplierModel> Suppliers { get; set; }
        public DbSet<InventoryTransactionModel> InventoryTransactions { get; set; }
        public DbSet<DiscountModel> Discounts { get; set; }

    }
}
