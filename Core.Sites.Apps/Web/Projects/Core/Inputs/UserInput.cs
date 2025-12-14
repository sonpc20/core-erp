using Core.Business.Entities;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Sites.Libraries.Helpers;
using Core.Sites.Libraries.SControls;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Apps.Web.Projects.Core.Inputs
{
    [SelectFireField(nameof(User.UserId))]
    public class UserInput : SSelectModel<UserInput.UserItem, UserInput>
    {
        [SelectData("ByType")] protected Type byType { set; get; } public UserInput ByType(Type byType) => Chain(t => t.byType = byType);

        #region Lấy theo nhóm quyền
        /// <summary>
        /// Chú ý: Nhân viên cần phải được phân vào phòng ban nào rồi thì mới có thể xét là có quyền hay không
        /// Chú ý chú ý đỡ mất công debug
        /// </summary>
        [SelectData("PermissionIds")] protected string permissionIds
        {
            set => listPermission = value.SplitTo<int>();
            get => listPermission.JoinString(p => p);
        }
        protected List<int> listPermission { set; get; } public UserInput PermissionIds(params int[] permissionIds) => Chain(t => t.listPermission = permissionIds.ToList());
        #endregion
        #region Lấy theo Công ty
        [CompanyInput.SelectData] protected int companyId { set; get; } public UserInput CompanyId(int companyId) => Chain(t => t.companyId = companyId);
        #endregion

        #region Lấy theo phòng ban
        [SelectData("DepartmentId")] protected int DepartmentId { set; get; }
        public UserInput SetDepartmentId(int departmentId) => Chain(t => t.DepartmentId = departmentId);
        #endregion

        protected int fixUserId { set; get; }
        public UserInput FixUserId(int fixUserId) => Chain(t => t.fixUserId = fixUserId);

        protected override List<UserItem> GetData()
        {
            var data = GetDataHelper();
            if (fixUserId > 0)
            {
                var findUser = data.FirstOrDefault(u => u.UserId == fixUserId);
                if (findUser == null)
                {
                    findUser = new User { UserId = fixUserId };
                    findUser.GetByKey();
                    data.Insert(0, findUser);
                }
            }
            return data.Select(u => u.CopyTo<UserItem>()).ToList();
        }

        protected List<User> GetDataHelper()
        {
            switch (byType)
            {
                case Type.ByPermisson: return listPermission == null ? new List<User> { } : UserHelper.GetUsersHasPers(companyId, listPermission.ToArray());
                case Type.ByDepartment: return new User.QueryByDepartment { CompanyId = companyId, DepartmentId = DepartmentId }.GetList();
                default: return User.Inst.SelectToList(u => u.CompanyId == companyId);
            }
        }

        protected override string Module => "ManageUsers";        

        public enum Type : byte
        {
            Normal       = 0,
            ByDepartment = 1,
            ByPermisson  = 2
        }

        public class UserItem : ModelBase, IModel<int>
        {
            [DataValueField0] public int    UserId       { set; get; }
                              public string FullName     { set; get; }
                              public string UserName     { set; get; }
                              public string EmployeeCode { set; get; }

            [DataTextField("Nhân viên")] public string FulleNameEmployeeCode => $"{EmployeeCode} - {FullName}";

            [JsonIgnore] public int Key { get => UserId; set => UserId = value; }
        }
    }
}