<script>
    $(document).ready(function () {
        // Khi nhấn vào liên kết "Xem Chi Tiết"
        $(".view-product").click(function () {
            var productId = $(this).data("productid");

            // Gửi yêu cầu Ajax đến phương thức AddToViewHistory
            $.ajax({
                url: '@Url.Action("AddToViewHistory", "ProductViewHistory")',  // Địa chỉ API
                type: 'POST',
                data: { productId: productId },
                success: function (response) {
                    // Kiểm tra kết quả trả về từ Ajax
                    if (response.success) {
                        // Hiển thị thông báo thành công
                        alert(response.message);
                    }

                    // Sau khi đã gửi yêu cầu Ajax thành công, chuyển hướng đến trang chi tiết sản phẩm
                    window.location.href = '@Url.Action("Details", "Product")' + "?id=" + productId;
                },
                error: function () {
                    // Xử lý lỗi nếu có
                    alert("Đã xảy ra lỗi khi lưu lịch sử xem sản phẩm.");
                }
            });
        });
        });
</script>