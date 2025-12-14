using Core.Extensions;
namespace Core.Attributes.Validators
{
    public class ValidatorLengthAttribute : ValidatorAttribute
    {
        public int Min { set; get; }
        public int Max { set; get; }

        public override bool Validate()
        {
            if (Value.As<string>().IsNull()) return true;

            var length = Value == null ? 0 : Value.ToString().Length;

            var isMinValid = Min == 0 || length >= Min;
            var isMaxValid = Max == 0 || length <= Max;

            return isMaxValid && isMinValid;
        }
        public override string GetMessage()
        {
            if (Min == 0 && Max != 0) return "MB19_{0}_{1}";
            if (Min != 0 && Max == 0) return "MB20_{0}_{1}";
            return "MB21_{0}_{1}_{2}";
        }

        public override object[] GetDataFormats()
        {
            if (Min == 0 && Max != 0) return new object[] { FieldName, Max };
            if (Min != 0 && Max == 0) return new object[] { FieldName, Min };
            return new object[] { FieldName, Min, Max };
        }
    }
}
