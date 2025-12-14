using Core.Business.Entities;
using Core.Extensions;
using Core.Sites.Libraries.Utilities;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase;

namespace Core.Sites.Apps.Web.Projects.Core.Users
{
    [Js("/Web/Projects/Core/Users/ManageUsers.js")]
    [ManageModulePers(Add = Per.P_11, Edit = Per.P_12, Delete = Per.P_13)]
    public partial class ManageUsers : GridModule<User, User.DataSource>
    {
        [SetData] public string TitleAdmin  { set; get; } = "Tài khoản quản trị" .Translate();
        [SetData] public string TitleIsUser { set; get; } = "Tài khoản đăng nhập".Translate();
        [SetData] public string TitleIsBoss { set; get; } = "Boss"               .Translate();
        [SetData] public string TitleIsLock { set; get; } = "Bị khóa"            .Translate();

        protected override void ValidateDelete(DataDelete<User> data) => ManageUsers_FormEdit.CanEditUser(data.Entity);

        [RequirePers(Per.P_14)]
        public void ResetLogin(int userId)
        {
            var user = Get<User>(userId);
            User.Db.UpdateResetTotalLoginFail(user.UserId);
            this.AlertActionOk("Reset số lần đăng nhập lỗi về 0 thành công".Translate());
        }

        [RequirePers(Per.P_14)]
        public override void UpdateBit(int key, string field, bool value) => base.UpdateBit(key, field, value);
        protected override void BeforeUpdateBit(User entity)              => ManageUsers_FormEdit.CanEditUser(entity);
    }
}