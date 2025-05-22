$(document).ready(function () {
    // Xử lý sự kiện xóa sản phẩm khỏi lịch sử
    $(document).on('click', '.delete-history', function () {
        var productId = $(this).data('product-id');
        var $productCard = $(this).closest('.product-card-wrapper');
        var $carouselItem = $productCard.closest('.carousel-item');
        var $carousel = $('#bestseller-carousel');
        var $indicators = $carousel.find('.carousel-indicators');

        Swal.fire({
            title: 'Xác nhận',
            text: 'Bạn có chắc chắn muốn xóa sản phẩm này khỏi lịch sử xem?',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Xóa',
            cancelButtonText: 'Hủy'
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    type: "POST",
                    url: deleteViewHistoryUrl, // Sử dụng URL từ biến JavaScript
                    data: { productId: productId },
                    success: function (response) {
                        if (response.success) {
                            // Xóa product card khỏi DOM
                            $productCard.remove();

                            // Kiểm tra nếu slide không còn sản phẩm
                            if ($carouselItem.find('.product-card-wrapper').length === 0) {
                                var slideIndex = $carouselItem.data('slide-index');
                                $carouselItem.remove();
                                $indicators.find(`button[data-bs-slide-to="${slideIndex}"]`).remove();

                                // Cập nhật lại active slide và indicators
                                if ($carousel.find('.carousel-item').length > 0) {
                                    $carousel.find('.carousel-item').first().addClass('active');
                                    $indicators.find('button').first().addClass('active').attr('aria-current', 'true');
                                } else {
                                    // Nếu không còn sản phẩm nào, ẩn toàn bộ section
                                    $('.best-sellers-section').remove();
                                }

                                // Khởi động lại carousel
                                $carousel.carousel('dispose').carousel();
                            }

                            Swal.fire('Đã xóa!', response.message, 'success');
                        } else {
                            Swal.fire('Lỗi', response.message, 'error');
                        }
                    },
                    error: function () {
                        Swal.fire('Lỗi', 'Không thể xóa sản phẩm khỏi lịch sử', 'error');
                    }
                });
            }
        });
    });

    // Xử lý sự kiện xóa tất cả lịch sử sản phẩm
    $(document).on('click', '.delete-all-history', function () {
        Swal.fire({
            title: 'Xác nhận',
            text: 'Bạn có chắc chắn muốn xóa tất cả lịch sử xem của mình?',
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: 'Xóa tất cả',
            cancelButtonText: 'Hủy'
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    type: "POST",
                    url: deleteAllViewHistoryUrl, // Sử dụng URL từ biến JavaScript
                    success: function (response) {
                        if (response.success) {
                            // Xóa toàn bộ các sản phẩm trong carousel
                            $('.product-card-wrapper').remove();
                            Swal.fire('Đã xóa!', response.message, 'success');

                            // Kiểm tra và ẩn section nếu không còn sản phẩm nào
                            if ($('.product-card-wrapper').length === 0) {
                                $('.best-sellers-section').remove(); // Ẩn toàn bộ section
                            }
                        } else {
                            Swal.fire('Lỗi', response.message, 'error');
                        }
                    },
                    error: function () {
                        Swal.fire('Lỗi', 'Không thể xóa toàn bộ lịch sử', 'error');
                    }
                });
            }
        });
    });
});
