//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using WebBanHang_KhoaLuan.Models;
//using Microsoft.EntityFrameworkCore;

//using WebBanHang_KhoaLuan.Models.Repository;

//namespace WebBanHang_KhoaLuan.Services
//{
//    public interface IChatService
//    {
//        Task SaveMessageAsync(MessageModel message);
//        Task<List<MessageModel>> GetConversationAsync(string currentUserId, string otherUserId);
//        Task MarkMessageAsReadAsync(int messageId);
//        Task<AppUserModel> GetUserByIdAsync(string userId);
//        Task<List<object>> GetOnlineUsersAsync(string currentUserId);
//        Task<List<AppUserModel>> GetRecentContactsAsync(string userId);
//        Task<List<MessageModel>> GetSupportConversationsAsync(string supportUserId);
//        Task<List<MessageModel>> GetUnassignedConversationsAsync();
//        Task AssignChatToSupportAsync(string userId, string supportUserId);
//    }

//    public class ChatService : IChatService
//    {
//        private readonly AppDbContext _context;

//        public ChatService(AppDbContext context)
//        {
//            _context = context;
//        }

//        public async Task SaveMessageAsync(MessageModel message)
//        {
//            _context.Messages.Add(message);
//            await _context.SaveChangesAsync();
//        }

//        public async Task<List<MessageModel>> GetConversationAsync(string currentUserId, string otherUserId)
//        {
//            return await _context.Messages
//                .Where(m => (m.SenderId == currentUserId && m.ReceiverId == otherUserId) ||
//                            (m.SenderId == otherUserId && m.ReceiverId == currentUserId))
//                .OrderBy(m => m.Timestamp)
//                .Include(m => m.Sender)
//                .Include(m => m.Receiver)
//                .ToListAsync();
//        }

//        public async Task MarkMessageAsReadAsync(int messageId)
//        {
//            var message = await _context.Messages.FindAsync(messageId);
//            if (message != null)
//            {
//                message.IsRead = true;
//                await _context.SaveChangesAsync();
//            }
//        }

//        public async Task<AppUserModel> GetUserByIdAsync(string userId)
//        {
//            return await _context.Users.FindAsync(userId);
//        }

//        public async Task<List<object>> GetOnlineUsersAsync(string currentUserId)
//        {
//            // Trong thực tế, bạn sẽ kết hợp với UserConnectionManager để lấy danh sách online
//            // Đây là ví dụ đơn giản
//            var users = await _context.Users
//                .Where(u => u.Id != currentUserId)
//                .Select(u => new
//                {
//                    u.Id,
//                    Name = u.FullName ?? u.UserName,
//                    u.ImageUserProfile,
//                    IsOnline = false // Sẽ được cập nhật từ UserConnectionManager
//                })
//                .ToListAsync();

//            return users.Cast<object>().ToList();
//        }

//        public async Task<List<AppUserModel>> GetRecentContactsAsync(string userId)
//        {
//            var recentContacts = await _context.Messages
//                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
//                .Select(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
//                .Distinct()
//                .ToListAsync();

//            return await _context.Users
//                .Where(u => recentContacts.Contains(u.Id))
//                .ToListAsync();
//        }

//        public async Task<List<MessageModel>> GetSupportConversationsAsync(string supportUserId)
//        {
//            return await _context.Messages
//                .Where(m => m.SenderId == supportUserId || m.ReceiverId == supportUserId)
//                .Include(m => m.Sender)
//                .Include(m => m.Receiver)
//                .OrderByDescending(m => m.Timestamp)
//                .ToListAsync();
//        }

//        public async Task<List<MessageModel>> GetUnassignedConversationsAsync()
//        {
//            // Giả sử chúng ta có cách xác định cuộc trò chuyện chưa được gán
//            // Ví dụ: tin nhắn gửi đến support@domain.com hoặc có cờ IsAssigned = false

//            return await _context.Messages
//                .Where(m => !m.IsAssigned && m.ReceiverId == "support@domain.com") // Thay bằng logic thực tế của bạn
//                .Include(m => m.Sender)
//                .OrderByDescending(m => m.Timestamp)
//                .ToListAsync();
//        }

//        public async Task AssignChatToSupportAsync(string userId, string supportUserId)
//        {
//            // Lấy tất cả tin nhắn chưa được gán từ người dùng này
//            var messages = await _context.Messages
//                .Where(m => m.SenderId == userId && !m.IsAssigned)
//                .ToListAsync();

//            // Cập nhật các tin nhắn này thành đã gán cho support staff
//            foreach (var message in messages)
//            {
//                message.IsAssigned = true;
//                message.ReceiverId = supportUserId;
//            }

//            await _context.SaveChangesAsync();
//        }
//    }
//}