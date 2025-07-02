using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;

namespace WebBanHang_KhoaLuan.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly AppDbContext _context;

        public ChatHub(AppDbContext context)
        {
            _context = context;
        }

        public async Task SendMessageToAdmins(string senderId, string content)
        {
            try
            {
                var sender = await _context.Users.FindAsync(senderId);
                if (sender == null)
                {
                    await Clients.Caller.SendAsync("Error", "Người dùng không tồn tại.");
                    return;
                }

                var message = new MessageModel
                {
                    SenderId = senderId,
                    Content = content,
                    Timestamp = DateTime.Now,
                    IsRead = false
                };

                _context.Messages.Add(message);
                await _context.SaveChangesAsync();

                // Trả về tin nhắn vừa gửi cho client gửi
                await Clients.Caller.SendAsync("MessageSent", senderId, sender.UserName, content, message.Id, message.Timestamp);

                // Gửi tin nhắn đến nhóm AdminsAndSupports
                await Clients.Group("AdminsAndSupports").SendAsync("ReceiveMessage",
                    senderId, sender.UserName, content, message.Id, message.Timestamp);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", $"Lỗi khi gửi tin nhắn: {ex.Message}");
            }
        }

        public async Task SendMessageToCustomer(string senderId, string receiverId, string content)
        {
            try
            {
                if (senderId == receiverId)
                {
                    await Clients.Caller.SendAsync("Error", "Không thể gửi tin nhắn cho chính mình.");
                    return;
                }

                var isAssigned = await _context.Messages
                    .AnyAsync(m => m.SenderId == receiverId && m.ReceiverId != null && m.ReceiverId != senderId);

                if (isAssigned && !Context.User.IsInRole("Admin"))
                {
                    await Clients.Caller.SendAsync("Error", "Cuộc trò chuyện đã được phân công cho nhân viên khác.");
                    return;
                }

                var sender = await _context.Users.FindAsync(senderId);
                var receiver = await _context.Users.FindAsync(receiverId);
                if (sender == null || receiver == null)
                {
                    await Clients.Caller.SendAsync("Error", "Người gửi hoặc người nhận không tồn tại.");
                    return;
                }

                var message = new MessageModel
                {
                    SenderId = senderId,
                    ReceiverId = receiverId,
                    Content = content,
                    Timestamp = DateTime.Now,
                    IsRead = false
                };

                _context.Messages.Add(message);
                await _context.SaveChangesAsync();

                await Clients.User(receiverId).SendAsync("ReceiveMessage",
                    senderId, sender.UserName, content, message.Id, message.Timestamp);
                await Clients.Group("AdminsAndSupports").SendAsync("ReceiveMessage",
                    senderId, sender.UserName, content, message.Id, message.Timestamp);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", $"Lỗi khi gửi tin nhắn: {ex.Message}");
            }
        }

        public async Task JoinAdminGroup()
        {
            try
            {
                if (Context.User.IsInRole("Admin") || Context.User.IsInRole("Support"))
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, "AdminsAndSupports");
                }
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", $"Lỗi khi tham gia nhóm: {ex.Message}");
            }
        }

        public async Task AssignConversation(string customerId, string supportId)
        {
            try
            {
                if (!Context.User.IsInRole("Admin"))
                {
                    await Clients.Caller.SendAsync("Error", "Chỉ Admin có quyền phân công.");
                    return;
                }

                var messages = _context.Messages
                    .Where(m => m.SenderId == customerId && m.ReceiverId == null);
                foreach (var message in messages)
                {
                    message.ReceiverId = supportId;
                }
                await _context.SaveChangesAsync();

                await Clients.Group("AdminsAndSupports").SendAsync("ConversationAssigned", customerId, supportId);
            }
            catch (Exception ex)
            {
                await Clients.Caller.SendAsync("Error", $"Lỗi khi phân công: {ex.Message}");
            }
        }

        public override async Task OnConnectedAsync()
        {
            if (Context.User.IsInRole("Admin") || Context.User.IsInRole("Support"))
            {
                await JoinAdminGroup();
            }
            await base.OnConnectedAsync();
        }
    }
}