

    let debounceTimeout;

    // Hàm để điều khiển việc hiển thị hoặc ẩn gợi ý
    function toggleSuggestions(show) {
            const suggestions = document.getElementById('suggestions');
    if (suggestions) {
        suggestions.style.display = show && suggestions.children.length > 0 ? 'block' : 'none';
            }
        }

    // Hàm xử lý khi người dùng chọn một gợi ý
    function selectSuggestion(suggestion) {
        console.log("Gợi ý đã chọn:", suggestion);
    const searchInput = document.getElementById('searchTerm');
    const form = document.getElementById('searchForm');
    if (searchInput && form) {
        searchInput.value = suggestion;
    toggleSuggestions(false);
    const searchUrl = `/Home/Search?searchTerm=${encodeURIComponent(suggestion)}`;
    form.action = searchUrl;
    form.submit();
            }
        }



    // Hàm lấy gợi ý thông qua AJAX
    async function fetchSuggestions(query) {
            try {
                // Sử dụng 'searchTerm' thay vì 'query' trong URL
                const url = query
    ? `/Home/Search?searchTerm=${encodeURIComponent(query)}`
    : `/Home/Search`;
    const response = await fetch(url);
    if (!response.ok) {
                    throw new Error('Phản hồi từ mạng không hợp lệ');
                }
    return await response.json();
            } catch (error) {
        console.error('Lỗi khi lấy gợi ý:', error);
    return [];
            }
        }

    // Hàm hiển thị gợi ý với debounce
    async function showSuggestions() {
            const searchInput = document.getElementById('searchTerm');
    const suggestionsList = document.getElementById('suggestions');

    if (!searchInput || !suggestionsList) {
        console.error('searchInput or suggestionsList not found');
    return;
            }

    clearTimeout(debounceTimeout);

            debounceTimeout = setTimeout(async () => {
                const query = searchInput.value.trim();
    console.log('Fetching suggestions for query:', query);

    const suggestions = await fetchSuggestions(query);
    console.log('Suggestions received:', suggestions);

    suggestionsList.innerHTML = '';

                if (suggestions.length > 0) {
                    const header = document.createElement('p');
    header.style.textAlign = 'center';
    Heading = 'Lịch sử tìm kiếm';
    suggestionsList.appendChild(header);

                    suggestions.forEach(suggestion => {
                        const li = document.createElement('li');
    li.className = 'list-group-item list-group-item-action';
    li.style.cursor = 'pointer';
    li.textContent = suggestion;
                        li.onclick = () => selectSuggestion(suggestion);
    suggestionsList.appendChild(li);
                    });
    toggleSuggestions(true);
                } else {
        toggleSuggestions(false);
                }
            }, 300);
        }

        // Điều hướng bằng bàn phím cho các gợi ý
        document.addEventListener('keydown', (e) => {
            const suggestions = document.getElementById('suggestions');
    if (!suggestions || suggestions.style.display === 'none') return;

    const items = suggestions.getElementsByTagName('li');
    if (!items.length) return;

    let currentIndex = -1;
    for (let i = 0; i < items.length; i++) {
                if (items[i].classList.contains('active')) {
        currentIndex = i;
    break;
                }
            }

    if (e.key === 'ArrowDown') {
        e.preventDefault();
    if (currentIndex < items.length - 1) {
                    if (currentIndex >= 0) {
        items[currentIndex].classList.remove('active');
                    }
    items[currentIndex + 1].classList.add('active');
    items[currentIndex + 1].scrollIntoView({block: 'nearest' });
                }
            } else if (e.key === 'ArrowUp') {
        e.preventDefault();
                if (currentIndex > 0) {
        items[currentIndex].classList.remove('active');
    items[currentIndex - 1].classList.add('active');
    items[currentIndex - 1].scrollIntoView({block: 'nearest' });
                }
            } else if (e.key === 'Enter' && currentIndex >= 0) {
        e.preventDefault();
    selectSuggestion(items[currentIndex].textContent);
            }
        });

    // Thêm kiểu dáng cho trạng thái active
    const style = document.createElement('style');
    style.textContent = `
    .list-group-item.active {
        background - color: #e9ecef;
    color: #000;
            }
    `;
    document.head.appendChild(style);
        // Ẩn gợi ý khi không còn trong tiêu điểm
                document.addEventListener('DOMContentLoaded', () => {
            const suggestions = document.getElementById('suggestions');
    if (suggestions) {
        suggestions.style.display = 'none'; // Ẩn ban đầu
            }
        });


function clearSearchHistory() {
    // Gửi yêu cầu xóa lịch sử tìm kiếm tới server
    fetch('/Home/ClearSearchHistory', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        }
    })
        .then(response => {
            if (response.ok) {
                // Sau khi xóa, ẩn gợi ý và cập nhật lại danh sách gợi ý
                document.getElementById('suggestions').style.display = 'none';
                alert('Lịch sử tìm kiếm đã được xóa.');
            }
        })
        .catch(error => {
            console.error('Lỗi khi xóa lịch sử tìm kiếm:', error);
        });
}

