using Core.Business;
using Core.Business.Entities;
using Core.Extensions;
using Core.Web;
using Core.Web.WebBase;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Hubs
{
    public partial class AppHub
    {
        private void Doconnected()
        {
            var token = Context.QueryString["token"];
            // var userIds = SAccountSession.UserCookie.Decrypt(token, false).SplitTo<int>().Distinct().ToList();
            var tokenDecrypt = UserCookie.Decrypt(token, false);
            List<UserDevice> users = tokenDecrypt.IsNull() ? new List<UserDevice> { } : tokenDecrypt.Split(',').Select(v => (UserDevice)v).ToList();
            var sessionType = Context.QueryString["sessionType"].To<SessionType>();

            var userId = users.Count > 1 ? users[1].UserId : users[0].UserId;
            if (userId == 0) userId = users[0].UserId;

            IUserLogin user = null;
            if (users.Count > 0)
            {
                switch(sessionType)
                {
                    case SessionType.Account: 
                        user = new User { UserId = userId }; 
                        break;
                }
                if (!user.GetByKey()) return;
            }
            Groups.Add(Context.ConnectionId, $"{user.UserId}.{sessionType}");

            Server.RemoveByConnectionId(Context.ConnectionId);
            var newUser = Server.NewConnectionId(Context.ConnectionId, user.CompanyId, new UserState
            {
                ConnectionId = Context.ConnectionId,
                UserId = user.UserId,
                UserName = user.UserName,
                Avatar = user.Avatar,
                CompanyId = user.CompanyId,
                Browser = Context.QueryString["browser"],
                Ip = Convert.ToString(Context.Request.Environment["server.RemoteIpAddress"]),
                SessionId = Context.QueryString["appSession"],
                DateConnected = Stw.DateNow,
                UserId2 = users.Count > 1 ? users[1].UserId : 0,
                SessionType = sessionType
            });

            // Gửi yêu cầu logout khỏi hệ thống với các người cùng tài khoản
            if (sessionType == SessionType.Partner) return;

            //var uu = Server.GetUsers(newUser.CompanyId).Where(u => u.UserId == newUser.UserId && u.SessionType == newUser.SessionType && u.SessionId != newUser.SessionId && u.ConnectionId != newUser.ConnectionId).ToList();
            //var uu = Server.GetUsers(newUser.CompanyId).Where(u => u.UserId == users[0].UserId && u.SessionType == newUser.SessionType && u.SessionId != newUser.SessionId && u.ConnectionId != newUser.ConnectionId).ToList();
            //LogoutClient(uu.Where(u =>
            //{
            //    if (u.SessionType == SessionType.Account && u.UserId == 1) return false;
            //    return true;
            //}).Select(u => u.ConnectionId).ToList(), "Tài khoản đang sử dụng đã được dùng ở một máy khác!");
        }
        private void RemoveByConnectionId(string connectionId)
        {
            var u = Server.RemoveByConnectionId(connectionId);
            if (u != null) NotifyUserStateChange(u, true);
        }
    }
}