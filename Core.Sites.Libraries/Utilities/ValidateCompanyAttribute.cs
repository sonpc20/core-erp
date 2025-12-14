using Core.Attributes.Validators;
using Core.Extensions;
using Core.Sites.Libraries.Business;
namespace Core.Sites.Libraries.Utilities
{
    public class ValidateCompanyAttribute : ValidatorAttribute
    {
        public override bool Validate()
        {
            if (Value == null) return false;
            return PortalContext.CurrentUser.IsValidCompanyIdWithCurrentUser(Value.To<int>());
        }

        public override string GetMessage() => "{0} không hợp lệ";
        public override object[] GetDataFormats() => new object[] { FieldName };
    }
}