using Core.Extensions;

namespace Core.Attributes.Validators
{
    public class ValidatorIntAttribute : ValidatorAttribute
    {
        public override bool Validate()
        {
            try
            {
                var s = Value.To<int>();
                if (s > int.MaxValue) return false;
                else return true;
            }
            catch
            {
                return false;
            }
        }
        public override string GetMessage() => "MB24_{0}_{1}";
        public override object[] GetDataFormats() => new object[] { FieldName, int.MaxValue };
    }
}