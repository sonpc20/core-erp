using Core.Business;
using Core.Business.Entities;
using Core.Business.Entities.Admin;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase;

namespace Core.Sites.Apps.Web.Projects.Core.Users
{
    public partial class FormUpdateUser : FormUpdateUser<User, UserChangePassword>
    {

    }

    [Module]
    [Js("/Web/Projects/Core/Users/FormUpdateUser.js")]
    public class FormUpdateUser<TUser, TUserChangePassword> : PortalModule<UserChangePassword>
        where TUser               : class, IUserLogin, new()
        where TUserChangePassword : TUser, IUserChangePassword, new()
    {
        [SetData] public string Title     { set; get; } = "Cập nhật thông tin".Translate();
        [SetData] public string SaveTitle { set; get; } = "Lưu".Translate();

        protected override void OnInitData()
        {
            var user = new TUser { UserId = PortalContext.CurrentUser.User.UserId };
            user.GetByKey();
            user.Set("User");
        }
        protected virtual int PermissionChangePassword => 0;
        public void Save()
        {
            var t = this.ParseParamTo<TUserChangePassword>(false);

            if (t.UserId != PortalContext.CurrentUser.User.UserId) throw new ErrorMessageException(Const.MS67);
            var needChangePassword = PortalContext.Session.IAccountInfo.NeedChangePassword;

            if (t.OldPassword.IsNull() && (needChangePassword || t.Password   .IsNotNull() || t.RePassword.IsNotNull())) throw new ErrorMessageException(Const.MB1, Label("Mật khẩu cũ"));
            if (t.Password   .IsNull() && (needChangePassword || t.OldPassword.IsNotNull() || t.RePassword.IsNotNull())) throw new ErrorMessageException(Const.MB1, Label("Mật khẩu mới"));
            if (t.RePassword .IsNull() && (needChangePassword || t.OldPassword.IsNotNull() || t.Password  .IsNotNull())) throw new ErrorMessageException(Const.MB1, Label("Nhập lại mật khẩu mới"));
            if (t.Password   .IsNotNull())
            {
                if (WeakPassword.Inst.Exists(wp => wp.Password == t.Password)) throw new ErrorMessageException(Const.MS70, t.Password);
                if (PermissionChangePassword == 0 || PortalContext.HasPers(PermissionChangePassword))
                {
                    if (t.Password != t.RePassword) throw new ErrorMessageException(Const.MS68);

                    var user = new TUser { UserId = t.UserId }; user.GetByKey();
                    if (t.OldPassword.EncryptPassword() != user.Password) throw new ErrorMessageException(Const.MS69);
                    t.Password = t.Password.EncryptPassword();
                }
                else t.Password = string.Empty;
            }
            t.UpdateInfo();
            if (needChangePassword)
            {
                PortalContext.Session.IAccountInfo.Reset();
                ResponseMessage.Current.JavaScript = "window.location.reload()";
            }

            this.AlertActionOk("Cập nhật thông tin".Translate());
        }
    }
}