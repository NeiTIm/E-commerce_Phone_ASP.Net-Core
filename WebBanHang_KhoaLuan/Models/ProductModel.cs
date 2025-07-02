    using System.ComponentModel.DataAnnotations.Schema;
    using System.ComponentModel.DataAnnotations;
    using WebBanHang_KhoaLuan.Models.Repository.Validation;


    namespace WebBanHang_KhoaLuan.Models
    {
        public class ProductModel
        {
            [Key]
            public int ProductID { get; set; }
            [Required, Range(1, int.MaxValue, ErrorMessage = "Chọn 1 thương hiệu ")]
            [ForeignKey("Brand")]
            public int BrandID { get; set; }
            [Required, Range(1, int.MaxValue, ErrorMessage = "Chọn 1 danh mục")]
            [ForeignKey("Category")]
            public int CategoryID { get; set; }

            public BrandModel? Brand { get; set; }
            public CategoryModel? Category { get; set; }
            public string? Slug { get; set; }
            [Required(ErrorMessage = "Yêu cầu nhập tên sản phẩm")]
            [StringLength(255)]
            public string Name { get; set; }

            [Required(ErrorMessage = "Yêu cầu nhập giá sản phẩm")]
            [Column(TypeName = "decimal(18,2)")]
            public decimal Price { get; set; }
         

         [Required(ErrorMessage = "Yêu cầu nhập mô tả sản phẩm")]
            public string Description { get; set; }

            public int? Quantity { get; set; }
   
            public int? SoldQuantity { get; set; }

     
            public DateTime CreatedDate { get; set; }

    
            public DateTime? UpdatedDate { get; set; }
            public string? Image { get; set; }
            [NotMapped]
            [FileExtension]
            [Required(ErrorMessage = "Yêu cầu chọn hình ảnh sản phẩm")]
            public IFormFile? ImageUpload { get; set; }
            public ICollection<ProductImageModel>? ProductImages { get; set; } = new List<ProductImageModel>();

            public string? VideoUrl { get; set; }  // Để lưu URL video
       
            public ICollection<ProductVariantModel>? Variants { get; set; }
            // Thêm một danh sách bình luận
            public ICollection<CommentModel>? Comments { get; set; }  // Liên kết với các bình luận và đánh giá của sản phẩm
            public ICollection<RatingModel>? Ratings { get; set; }  // Liên kết với các đánh giá của sản phẩm
                                                                    // Thêm thuộc tính ProductViewHistories để lưu lịch sử xem sản phẩm
            public ICollection<ProductViewHistoryModel> ProductViewHistories { get; set; } = new List<ProductViewHistoryModel>();
            // Thêm danh sách các chương trình giảm giá
            public ICollection<DiscountModel> Discounts { get; set; } = new List<DiscountModel>();
            public ICollection<ProductBatteryModel>? ProductBatteries { get; set; } = new List<ProductBatteryModel>();
            public ICollection<ProductCameraModel>? ProductCameras { get; set; } = new List<ProductCameraModel>();
            public ICollection<ProductPerformanceModel>? ProductPerformances { get; set; } = new List<ProductPerformanceModel>();
            public ICollection<ProductSpecialFeaturesModel>? ProductSpecialFeatures { get; set; } = new List<ProductSpecialFeaturesModel>();
            public ICollection<InventoryTransactionModel>? InventoryTransactions { get; set; } = new List<InventoryTransactionModel>();
        // Thông số kỹ thuật sản phẩm
        //public string? ProductSpecifications { get; set; }
        //    // Ví dụ: "6.1 inch Super Retina XDR OLED, Độ phân giải: 2532 x 1170 px, Mật độ điểm ảnh: 460 ppi, Độ sáng tối đa: 800 nits"

        //// Hiệu năng sản phẩm
        //public string? ProductPerformance { get; set; }
        //// Ví dụ: "Chip xử lý: Apple A15 Bionic, RAM: 4 GB LPDDR4X, Bộ nhớ trong: 128 GB, 256 GB, 512 GB"

        //// Thông số camera sản phẩm
        //public string? ProductCamera { get; set; }
        //// Ví dụ: "Camera sau: 12 MP, khẩu độ f/1.6, Cảm biến lớn 1,7 µm, Quay video 4K HDR với Dolby Vision, Camera trước: 12 MP, khẩu độ f/2.2"

        //// Thông số pin và sạc sản phẩm
        //public string? ProductBattery { get; set; }
        //// Ví dụ: "Dung lượng pin: 3,227 mAh, Thời gian phát video: lên đến 19 giờ, Thời gian phát nhạc: lên đến 75 giờ, Sạc nhanh: 20W"

        //// Các tính năng nổi bật (Face ID, Cinematic Mode,...)
        //public string? SpecialFeatures { get; set; }
        //// Ví dụ: "Face ID, Cinematic Mode, Photographic Styles, Chế độ quay video 4K với Dolby Vision"

        // Các chức năng khác
        public string? OtherFeatures { get; set; }
            // Ví dụ: "Sạc nhanh 20W, Màn hình 120Hz, Chống bám vân tay, Chống ồn chủ động"

            public int? WarrantyPeriod { get; set; }  // Thời gian bảo hành mặc định cho sản phẩm (tính bằng tháng)
        }
    }
