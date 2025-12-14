using Core.Extensions;
using Core.Utility;
using Core.Web;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Hubs
{
    public partial class AppHub
    {
        protected void OnUserState(Action<UserState> action)
        {
            var userState = Server.GetByConnectionId(Context.ConnectionId);
            if (userState == null) return;
            action(userState);
        }
        protected T OnUserState<T>(Func<UserState, T> action, T defaultWhenNull = default)
        {
            var userState = Server.GetByConnectionId(Context.ConnectionId);
            if (userState == null) return defaultWhenNull;
            return action(userState);
        }

        public class UserState
        {
            public string ConnectionId { set; get; }
            public int CompanyId { set; get; }
            public int UserId { set; get; }
            public string UserName { set; get; }
            public string Avatar { set; get; }
            public bool WindowFocus { set; get; }
            public string ModuleName { set; get; }
            public string Browser { set; get; }
            public string Ip { set; get; }
            public string SessionId { set; get; }
            public DateTime DateConnected { set; get; }
            public int UserId2 { set; get; }
            public SessionType SessionType { set; get; }

            public bool WantFollowForViewUserState { set; get; }
        }

        private void NotifyUserStateChange(UserState u, bool remove = false)
        {
            if (u.UserId == 1) return;
            // Gửi thông tin trạng thái User vừa thay đổi xuống Client (của người quản lý)
            Server.GetUsers(u.CompanyId)
                .Where(us => us.SessionType == u.SessionType)
                .Where(us => us.WantFollowForViewUserState)
                .ForEach(us => NotifyUserStateChange(us.ConnectionId, u, remove));
        }

        public class Room<T>
        {
            protected ConcurrentDictionary<int, T> DicRegisters { set; get; } = new ConcurrentDictionary<int, T> { };
            public int TotalRegister => DicRegisters.Count;
            public int Registry(T t)
            {
                var registryId = Singleton<Random>.Inst.Next(99999);
                DicRegisters[registryId] = t;
                return registryId;
            }
            public void UnRegistry(int registryId) => DicRegisters.TryRemove(registryId, out _);
            public IEnumerable<T> Registers => DicRegisters.Select(d => d.Value);
        }
    }
}