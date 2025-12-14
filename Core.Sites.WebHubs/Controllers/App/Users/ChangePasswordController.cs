using Core.Business;
using Core.Business.Entities;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Web.Api;
using Core.Web.WebBase;
namespace Core.Sites.WebHubs.Controllers.App.Users
{
    public class ChangePasswordController : ApiController<ChangePasswordController.RequestInfo, ChangePasswordController.Response>.Authen
    {
        protected override void OnFillResponse(RequestInfo request, Response response)
        {
            // Kiểm tra mật khẩu cũ có đúng hay không
            var user = new User { UserId = PortalContext.CurrentUser.User.UserId }.GetOneByKeyThrowIfNotExist();
            if (user.Password != request.OldPassword.EncryptPassword()) throw new Error(Const.MS69);

            // Thiết lập mật khẩu mới
            user.Set(f => f.Password, request.NewPassword.EncryptPassword()).Update();

            Alert(response, Const.MC1, Translate("Đổi mật khẩu"));
        }

        public class RequestInfo : RequestBase
        {
            public string OldPassword { set; get; }
            public string NewPassword { set; get; }
        }

        public class Response : ResponseBase { }
    }
}