using Core.Sites.Apps.Web.Projects.Core.Users;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Apps.Web.Controls
{
    public class HeaderSearch_User : HeaderSearchSource<HeaderSearchItem>
    {
        protected override string Icon           => "bi bi-person-lines-fill";
        protected override string StartKeySearch => "nv";
        protected override string Label          => "Nhân viên";
        protected override bool   CanSearch      => true;

        protected override IEnumerable<HeaderSearchItem> DoSearchs(string keySearch)
        {
            var query = new ManageUsers { }.CreateQuery();
            query.KeySearch = keySearch;
            query.Length    = 20;
            return query.Cast<Item>().Select(u => 
            {
                u.Title = $"{u.EmployeeCode} - {u.FullName} - {u.UserName}@{u.SubDomain}";
                u.Icon  = Icon;
                return u;
            });
        }

        public class Item : HeaderSearchItem
        {
            public string FullName     { set; get; }
            public string EmployeeCode { set; get; }
            public string UserName     { set; get; }
            public string SubDomain    { set; get; }
            public int    UserId       { set; get; }
        }
    }
}