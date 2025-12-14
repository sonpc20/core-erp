using Core.Extensions;
namespace Core.Attributes.Validators
{
    public class ValidatorPhoneNumberAttribute : ValidatorAttribute
    {
        public override bool Validate()
        {
            if (Value.IsNull()) return true;
            var phoneNumber = Value.ToString().Replace(" ", string.Empty).Replace(".", string.Empty);
            if (string.IsNullOrEmpty(phoneNumber)) return true;
            phoneNumber = phoneNumber.Replace("(+84)", "0");
            phoneNumber = phoneNumber.Replace("+84", "0");
            phoneNumber = phoneNumber.Replace("0084", "0");

            return phoneNumber.IsValidVietNamPhoneNumber();
        }
        public override string GetMessage() => "MB14{0}";
        public override object[] GetDataFormats() => new object[] { FieldName };
    }
}