using Core.Sites.Libraries.Business;
using Core.Web.WebBase;

namespace Core.Sites.Libraries.Utilities
{
    public class AjaxRequireHasPersAttribute : AjaxRequestConditionAttribute
    {
        private readonly int[] permissions = null;

        public AjaxRequireHasPersAttribute(params int[] permissions) => this.permissions = permissions;

        public override bool Condition => PortalContext.Session.IsLoging && PortalContext.Session.HasPers(permissions);

        public override string Msg => "Bạn không có quyền thực hiện chức năng này";
        public override object[] DataFormats => null;
    }

    public class RequirePersAttribute : AjaxRequireHasPersAttribute
    {
        public RequirePersAttribute(params int[] permissions) : base(permissions) { }
    }
}