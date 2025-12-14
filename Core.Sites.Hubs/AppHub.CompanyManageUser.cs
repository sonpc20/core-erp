using System;
using System.Collections.Concurrent;

namespace Core.Sites.Hubs
{
    public partial class AppHub
    {
        public class CompanyManageUser
        {
            public int CompanyId { set; get; }
            public ConcurrentDictionary<string, UserState> Users { get; } = new ConcurrentDictionary<string, UserState>();

            public UserState NewConnectionId(string connectionId, UserState u) => Users[connectionId] = u;
            public UserState GetByConnectionId(string connectionId)
            {
                Users.TryGetValue(connectionId, out UserState u);
                return u;
            }
            public UserState UpdateByConnectionId(string connectionId, Action<UserState> action)
            {
                if (Users.TryGetValue(connectionId, out UserState u))
                    action(u);
                return u;
            }
        }
    }

    public static class AppHubCompanyExtension
    {
        public static AppHub.UserState FindByConnectionId(this ConcurrentDictionary<int, AppHub.CompanyManageUser> Companies, string connectionId)
        {
            foreach (var kv in Companies)
            {
                var u = kv.Value.GetByConnectionId(connectionId);
                if (u != null) return u;
            }
            return null;
        }
        public static AppHub.UserState RemoveByConnectionId(this ConcurrentDictionary<int, AppHub.CompanyManageUser> Companies, string connectionId)
        {
            foreach (var kv in Companies)
            {
                if (kv.Value.Users.TryRemove(connectionId, out AppHub.UserState u))
                    return u;
            }
            return null;
        }
    }
}