using Core.Extensions;
using System;
namespace Core.Attributes.Validators
{
    public class ValidatorIsDateAttribute : ValidatorAttribute
    {
        public override bool Validate()
        {
            try
            {
                if (Value != null && Value.ToString().Trim().IsNotNull()) Value.To<DateTime>();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public override string GetMessage() => "MB23_{0}";
        public override object[] GetDataFormats() => new object[] { FieldName };
    }
}
