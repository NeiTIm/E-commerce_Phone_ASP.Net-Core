using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace WebBanHang_KhoaLuan.Hubs
{
    public class NotificationHub : Hub
    {
        public override Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;
            if (!string.IsNullOrEmpty(userId))
            {
                Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
            }

            // Nếu có nhóm
            var group = Context.GetHttpContext()?.Request.Query["group"];
            if (!string.IsNullOrEmpty(group))
            {
                Groups.AddToGroupAsync(Context.ConnectionId, $"group_{group}");
            }

            return base.OnConnectedAsync();
        }
    }


}
