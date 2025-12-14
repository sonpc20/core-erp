using Core.Attributes.Validators;
using Core.Business.Entities;
using Core.Extensions;
using Core.Sites.Libraries.Business;

namespace Core.Sites.Libraries.Attributes
{
    public class NeedValidateCompanyAttribute : NeedValidateAttribute, INeedBuildValue
    {
        public virtual object BuildValue(object value)
        {
            if (value.Is<int>()) return PortalContext.CurrentUser.GetCompanyId((int)value);
            if (value.Is<ICompanyNeedDefault>()) value.As<ICompanyNeedDefault>().CompanyId = PortalContext.CurrentUser.GetCompanyId(value.As<ICompanyNeedDefault>().CompanyId);
            return value;
        }
    }

    public class NeedValidateCompanyAllowZeroAttribute : NeedValidateCompanyAttribute
    {
        sealed public override object BuildValue(object value)
        {
            if (value.Is<int>() && value.As<int>() == 0 && PortalContext.CurrentUser.IsCompanyAdmin) return value;
            if (value.Is<ICompanyValidate>() && value.As<ICompanyValidate>().CompanyId == 0 && PortalContext.CurrentUser.IsCompanyAdmin) return value;
            return base.BuildValue(value);
        }
    }
}