document.addEventListener("DOMContentLoaded", function () {
    // Khởi tạo Intersection Observer để theo dõi hình ảnh
    const images = document.querySelectorAll('img.lazyload');

    const observer = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const img = entry.target;
                // Khi hình ảnh xuất hiện trong viewport, thay đổi src thành data-src
                img.src = img.dataset.src;
                img.classList.remove("lazyload"); // Loại bỏ lớp lazyload sau khi hình ảnh đã được tải
                observer.unobserve(img); // Ngừng theo dõi khi hình ảnh đã được tải
            }
        });
    }, {
        rootMargin: "0px 0px 200px 0px", // Khi hình ảnh đến gần 200px, bắt đầu tải
        threshold: 0.1
    });

    // Bắt đầu theo dõi tất cả các hình ảnh có class 'lazyload'
    images.forEach(image => {
        observer.observe(image); // Bắt đầu quan sát hình ảnh
    });
});
