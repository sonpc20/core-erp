using System;

namespace Core.Attributes.Validators
{
    public class ValidatorDenyValueAttribute : ValidatorAttribute
    {
        public override bool Validate() => !Convert.ToString(Value).Equals(Convert.ToString(valueDeny));
        private readonly object valueDeny = null;
        public ValidatorDenyValueAttribute(object valueDeny) => this.valueDeny = valueDeny;
        public override string GetMessage() => "MB2{0}"; //"Vui lòng chọn {0}";
        public override object[] GetDataFormats() => new object[] { FieldName };
    }
    public class ValidatorDenyValue0Attribute : ValidatorDenyValueAttribute
    {
        public ValidatorDenyValue0Attribute() : base("0") { }
    }
}