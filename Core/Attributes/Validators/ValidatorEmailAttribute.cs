using Core.Extensions;
namespace Core.Attributes.Validators
{
    public class ValidatorEmailAttribute : ValidatorAttribute
    {
        public override bool Validate()
        {
            if (Value.IsNull() || (Value is string && Value.ToString().IsNull())) return true;
            return Value.ToString().IsValidEmail();
        }
        public override string GetMessage() => "MB10{0}"; //"{0} không đúng định dạng email";
        public override object[] GetDataFormats() => new object[] { FieldName };
    }
}
