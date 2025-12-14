using Core.Attributes;
using Core.Attributes.Validators;
using Core.Business;
using Core.Business.Entities;
using Core.Sites.Libraries;
using Core.Sites.Libraries.Business;
using Core.Web.Api;
using Core.Web.WebBase;

namespace Core.Sites.WebHubs.Controllers.App.Users
{
    public class GetTokenController : ApiController<GetTokenController.RequestInfo, GetTokenController.Response>
    {
        protected override void OnFillResponse(RequestInfo request, Response response)
        {
            var session = new AccountSession { };
            var loginInfo = new LoginInfo
            {
                UserName            = request.UserName,
                Password            = request.Password,
                IsPasswordApi       = true,
                IP                  = request.DeviceId,
                Device              = request.Device,
                PortalContextDomain = AppSetting.Domain,
                EncryptPassword     = false,
                OnOk                = user => response.TokenRequest = LoginByToken.GetToken(user.UserId, request.Device, string.Empty, Stw.DateNow, 120)
            };

            var loginOk = session.Login(loginInfo);
            if (!loginOk) throw new Error(Const.APP_1);
        }

        public class RequestInfo : RequestBase
        {
            [PropertyInfo(Name = "Tài khoản đăng nhập"), ValidatorRequire] public string UserName { set; get; }
            [PropertyInfo(Name = "Mật khẩu"), ValidatorRequire]            public string Password { set; get; }
        }
        public class Response : ResponseBase
        {
            public string TokenRequest { set; get; }
        }
    }
}