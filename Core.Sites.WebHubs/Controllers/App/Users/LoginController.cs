using Core.Attributes;
using Core.Attributes.Validators;
using Core.Business;
using Core.Business.Entities;
using Core.Sites.Libraries;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Caches;
using Core.Sites.Libraries.Helpers;
using Core.Web.Api;
using Core.Web.WebBase;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.WebHubs.Controllers.App.Users
{
    public class LoginController : ApiController<LoginController.RequestInfo, LoginController.Response>
    {
        protected override void OnFillResponse(RequestInfo request, Response response)
        {
            var session = new AccountSession { };
            var loginInfo = new LoginInfo
            {
                UserName            = request.UserName,
                Password            = request.Password,
                IP                  = request.DeviceId,
                Device              = request.Device,
                PortalContextDomain = AppSetting.Domain,
                EncryptPassword     = true,
                OnOk = user =>
                {
                    var deviceSession = new User.DeviceSession
                    {
                        UserId        = user.UserId,
                        TokenFireBase = request.TokenFirebase,
                        DateLogin     = Stw.DateNow,
                        Device        = request.Device,
                        DeviceId      = request.DeviceId,                        
                    };
                    deviceSession.SessionKey = deviceSession.CreateSessionKey();

                    deviceSession.Token = response.TokenRequest = LoginByToken.GetToken(user.UserId, request.Device, deviceSession.SessionKey, deviceSession.DateLogin, 36000); // 10 * 60 * 60
                    response.FullName   = user.FullName;
                    response.Avatar     = $"{user.Avatar}";
                    response.Domain     = AppSetting.Domain;
                    response.Mobile     = user.Mobile;

                    var persOfUser = UserHelper.GetPermissions(user.UserId);
                    response.Pers = persOfUser.Join(Per.ListOfMobile, pou => pou, lom => lom.PermissionId, (pou, lom) => pou).ToList();

                    var global = CacheGlobalConfig.GetData();
                    switch (request.Device)
                    {
                        case Device.Android: response.CurrentVersion = global.Config.VersionMobileAndroid; break;
                        case Device.IOS:     response.CurrentVersion = global.Config.VersionMobileIOS;     break;
                    }
                    response.IsUpdateApp = false;
                                        
                    new User.DeviceSession.QueryByUser { UserId = user.UserId }.Delele(); // Xóa token cũ
                    deviceSession.Insert(); // Lưu trữ session
                }
            };

            var loginOk = session.Login(loginInfo);
            if (!loginOk) throw new ErrorMessageException(Const.APP_1);
        }

        public class RequestInfo : RequestBase
        {
            [PropertyInfo(Name = "Tài khoản đăng nhập"), ValidatorRequire] public string UserName      { set; get; }
            [PropertyInfo(Name = "Mật khẩu"), ValidatorRequire]            public string Password      { set; get; }
                                                                           public string TokenFirebase { set; get; }
                                                                           public string Version       { set; get; }
        }
        public class Response : ResponseBase
        {
            public string    CurrentVersion { set; get; }
            public bool      IsUpdateApp    { set; get; }
            public string    TokenRequest   { set; get; }
            public string    FullName       { set; get; }
            public string    Avatar         { set; get; }
            public string    Mobile         { set; get; }
            public string    Domain         { set; get; }
            public List<int> Pers           { set; get; }
        }
    }
}