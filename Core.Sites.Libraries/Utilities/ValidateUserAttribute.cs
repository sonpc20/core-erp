using Core.Attributes.Validators;
using Core.Business.Entities;
using Core.Extensions;
using Core.Sites.Libraries.Business;
namespace Core.Sites.Libraries.Utilities
{
    public class ValidateUserAttribute : ValidatorAttribute
    {
        public override bool Validate()
        {
            if (Value == null) return false;

            var userId = Value.To<int>();
            if (userId == 0) return true;
            var user = new User { UserId = userId };
            if (user.GetByKey()) return PortalContext.CurrentUser.IsValidCompanyIdWithCurrentUser(user.CompanyId);

            return false;
        }

        public override string GetMessage() => "{0} không hợp lệ";
        public override object[] GetDataFormats() => new object[] { FieldName };
    }
}