using Core.Extensions;
using System;

namespace Core.Attributes.Validators
{
    public class ValidatorIsTimeAttribute : ValidatorAttribute
    {
        public override string GetMessage() => "MB22_{0}";
        public override object[] GetDataFormats() => new object[] { FieldName };

        public override bool Validate()
        {
            try
            {
                if (Value != null && Value.ToString().Trim().IsNotNull()) Value.To<TimeSpan>();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}