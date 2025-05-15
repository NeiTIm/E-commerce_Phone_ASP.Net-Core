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
        public DbSet<ReviewModel> Reviews { get; set; }
    }
}
