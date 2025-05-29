using System.Collections.Concurrent;
using System.Collections.Generic;

namespace WebBanHang_KhoaLuan.Services
{
    public interface IUserConnectionManager
    {
        void KeepUserConnection(string userId, string connectionId);
        void RemoveUserConnection(string userId);
        List<string> GetUserConnections(string userId);
    }

    public class UserConnectionManager : IUserConnectionManager
    {
        private static readonly ConcurrentDictionary<string, List<string>> userConnectionMap = new();
        private static readonly string[] emptyList = new string[0];

        public void KeepUserConnection(string userId, string connectionId)
        {
            userConnectionMap.AddOrUpdate(userId, new List<string> { connectionId }, (_, existingList) =>
            {
                if (!existingList.Contains(connectionId))
                {
                    existingList.Add(connectionId);
                }
                return existingList;
            });
        }

        public void RemoveUserConnection(string userId)
        {
            userConnectionMap.TryRemove(userId, out _);
        }

        public List<string> GetUserConnections(string userId)
        {
            if (userConnectionMap.TryGetValue(userId, out var connectionIds))
            {
                return connectionIds;
            }
            return new List<string>();
        }
    }
}