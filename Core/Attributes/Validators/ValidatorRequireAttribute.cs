namespace Core.Attributes.Validators
{
    public class ValidatorRequireAttribute : ValidatorAttribute
    {
        public override bool Validate()
        {
            if (Value == null) return false;
            if (string.IsNullOrEmpty(Value.ToString().Trim())) return false;
            return true;
        }
        public override string GetMessage() => "MB1{0}";
        public override object[] GetDataFormats() => new object[] { FieldName };
    }
}