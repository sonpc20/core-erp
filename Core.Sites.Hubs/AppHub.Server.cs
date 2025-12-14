using Core.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Core.Sites.Hubs
{
    public partial class AppHub
    {
        public override Task OnConnected() { Doconnected(); return base.OnConnected(); }
        public override Task OnReconnected() { Doconnected(); return base.OnReconnected(); }
        public override Task OnDisconnected(bool stopCalled) { RemoveByConnectionId(Context.ConnectionId); return base.OnDisconnected(stopCalled); }
        public void SendMessage(List<string> connectionIds, string msg) => connectionIds.ForEach(connectionId => 
        {
            if (connectionId != Context.ConnectionId) ReceiveMessage(connectionId, msg);                
        });
        public void SendAllUserMessage(string msg) => OnUserState(userState => Server.GetUsers(userState.CompanyId)
            .Where(us => us.UserId != 1)
            .Where(us => us.SessionType == userState.SessionType)
            .Where(us => us.ConnectionId != Context.ConnectionId)
            .ForEach(us => ReceiveMessage(us.ConnectionId, msg)));
        public void SendUserState(bool windowFocus, string moduleName) => Server.UpdateByConnectionId(Context.ConnectionId, u =>
        {
            u.WindowFocus = windowFocus;
            u.ModuleName = moduleName;
            NotifyUserStateChange(u);
        });

        #region Đăng ký theo dõi hoạt động của nhân viên
        public List<UserState> SendRegistryRoomViewUserState() => OnUserState(userState =>
        {
            userState.WantFollowForViewUserState = true;
            return Server.GetUsers(userState.CompanyId).Where(us => us.UserId != 1).Where(us => us.SessionType == userState.SessionType).ToList();
        });
        public void SendUnRegistryRoomViewUserState() => OnUserState(userState => userState.WantFollowForViewUserState = false);
        #endregion
        public void LogoutClient(List<string> connectionIds, string msg) => connectionIds.ForEach(connectionId =>
        {
            if (connectionId != Context.ConnectionId)
            {
                Logout(connectionId, msg);                
                RemoveByConnectionId(connectionId);
            }
        });
    }
}