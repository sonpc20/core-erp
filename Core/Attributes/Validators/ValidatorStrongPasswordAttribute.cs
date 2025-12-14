using Core.Extensions;
using System;

namespace Core.Attributes.Validators
{
    public class ValidatorStrongPasswordAttribute : ValidatorAttribute
    {
        public override bool Validate()
        {
            var value = Convert.ToString(Value).Trim();

            if (value.IsNull()) return true;
            return value.ToString().Length >= 6;
        }

        public override string GetMessage() => "MB26_{0}";
        public override object[] GetDataFormats() => new object[] { FieldName };
    }
}