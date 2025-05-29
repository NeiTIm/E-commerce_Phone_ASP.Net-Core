$(document).ready(function () {
    // Kết nối SignalR
    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/chatHub")
        .build();

    connection.on("ReceiveMessage", function (message) {
        const messageClass = message.isCurrentUserSender ? "text-end text-primary" : "text-start";
        $("#conversation").append(`
            <div class="${messageClass}">
                <strong>${message.senderName}:</strong> ${message.content} <small>(${message.timestamp})</small>
            </div>
        `);
        $("#conversation").scrollTop($("#conversation")[0].scrollHeight);
    });

    connection.start().catch(err => console.error(err));

    // Tải danh sách liên hệ gần đây
    $.get("/api/chat/recent-contacts", function (data) {
        $("#contact-list").empty();
        data.forEach(contact => {
            $("#contact-list").append(`
                <a href="#" class="list-group-item list-group-item-action" onclick="loadConversation('${contact.id}')">
                    <img src="${contact.imageUserProfile || '/images/default-avatar.png'}" alt="Avatar" width="30" class="rounded-circle me-2">
                    ${contact.name}
                </a>
            `);
        });
    });

    // Hàm tải cuộc trò chuyện
    window.loadConversation = function (otherUserId) {
        $.get(`/api/chat/conversation/${otherUserId}`, function (data) {
            $("#conversation").empty();
            $("#conversation-title").text(`Trò chuyện với ${data[0]?.receiverName || data[0]?.senderName}`);
            data.forEach(message => {
                const messageClass = message.isCurrentUserSender ? "text-end text-primary" : "text-start";
                $("#conversation").append(`
                    <div class="${messageClass}">
                        <strong>${message.senderName}:</strong> ${message.content} <small>(${message.timestamp})</small>
                    </div>
                `);
            });
            $("#conversation").scrollTop($("#conversation")[0].scrollHeight);
        });
    };

    // Hàm gửi tin nhắn
    window.sendMessage = function () {
        const message = $("#message-input").val();
        if (message.trim()) {
            // Giả định có API gửi tin nhắn
            $.post("/api/chat/send", { content: message, receiverId: $("#conversation").data("otherUserId") }, function () {
                $("#message-input").val("");
                loadConversation($("#conversation").data("otherUserId"));
            });
            connection.invoke("SendMessage", message, $("#conversation").data("otherUserId")).catch(err => console.error(err));
        }
    };
});