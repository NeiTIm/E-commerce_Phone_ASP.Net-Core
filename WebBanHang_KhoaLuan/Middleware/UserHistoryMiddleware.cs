using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using WebBanHang_KhoaLuan.Models;
using WebBanHang_KhoaLuan.Models.Reponsitory;


namespace WebBanHang_KhoaLuan.Middleware
{
    public class UserHistoryMiddleware
    {
        private readonly RequestDelegate _next;

        public UserHistoryMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, AppDbContext db)
        {
            await _next(context);

            if (context.User.Identity.IsAuthenticated &&
                context.Session.GetString("GuestID") != null)
            {
                var guestId = context.Session.GetString("GuestID");
                var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
                var userName = context.User.Identity.Name;

                if (!string.IsNullOrEmpty(guestId) && !string.IsNullOrEmpty(userId))
                {
                    var guestHistories = await db.ProductViewHistories
                        .Where(h => h.GuestID == guestId)
                        .ToListAsync();

                    foreach (var history in guestHistories)
                    {
                        var existing = await db.ProductViewHistories
                            .FirstOrDefaultAsync(h => h.UserID == userId && h.ProductID == history.ProductID);

                        if (existing != null)
                        {
                            existing.ViewCount += history.ViewCount;
                            existing.ViewedDate = DateTime.UtcNow;
                            db.ProductViewHistories.Remove(history);
                        }
                        else
                        {
                            history.UserID = userId;
                            history.UserName = userName;
                            history.GuestID = null; // clear guest
                        }
                    }

                    await db.SaveChangesAsync();

                    context.Session.Remove("GuestID");
                }
            }
        }
    }

}
