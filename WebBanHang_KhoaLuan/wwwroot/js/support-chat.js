$(document).ready(function () {
    // Kết nối SignalR
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/chatHub")
        .build();

    connection.on("ReceiveSupportMessage", function (message) {
        // Cập nhật danh sách chat khi nhận tin nhắn mới
        loadActiveChats();
        loadUnassignedChats();
    });

    connection.start().catch(err => console.error(err));

    // Tải danh sách chat đang hoạt động
    function loadActiveChats() {
        $.get("/api/support-chat/active-chats", function (data) {
            $("#active-chats-list").empty();
            data.forEach(chat => {
                $("#active-chats-list").append(`
                    <div class="list-group-item">
                        <img src="${chat.avatarUrl || '/images/default-avatar.png'}" alt="Avatar" width="30" class="rounded-circle me-2">
                        <strong>${chat.userName}</strong>: ${chat.lastMessage} 
                        <small>(${chat.lastMessageTime})</small>
                        <span class="badge bg-danger">${chat.unreadCount > 0 ? chat.unreadCount : ""}</span>
                    </div>
                `);
            });
        });
    }

    // Tải danh sách chat chưa phân công
    function loadUnassignedChats() {
        $.get("/api/support-chat/unassigned-chats", function (data) {
            $("#unassigned-chats-list").empty();
            data.forEach(chat => {
                $("#unassigned-chats-list").append(`
                    <div class="list-group-item">
                        <img src="${chat.avatarUrl || '/images/default-avatar.png'}" alt="Avatar" width="30" class="rounded-circle me-2">
                        <strong>${chat.userName}</strong>: ${chat.lastMessage} 
                        <small>(${chat.lastMessageTime})</small>
                        <button class="btn btn-sm btn-primary float-end" onclick="assignChat('${chat.userId}')">Nhận</button>
                    </div>
                `);
            });
        });
    }

    loadActiveChats();
    loadUnassignedChats();

    // Hàm phân công chat
    window.assignChat = function (userId) {
        $.post(`/api/support-chat/assign-to-me/${userId}`, function () {
            Swal.fire("Thành công!", "Chat đã được phân công!", "success");
            loadActiveChats();
            loadUnassignedChats();
        });
    };
});