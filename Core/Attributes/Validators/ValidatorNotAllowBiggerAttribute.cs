using Core.Extensions;
using Core.Utility;

namespace Core.Attributes.Validators
{
    public class ValidatorNotAllowBiggerAttribute : ValidatorAttribute
    {
        private readonly string _fieldCompare = string.Empty;

        public ValidatorNotAllowBiggerAttribute(string fieldCompare) => _fieldCompare = fieldCompare;

        public override bool Validate()
        {
            if (!Data.TryGetValue(_fieldCompare, out object valueCompare)) return true;
            if (valueCompare.IsNull() || string.IsNullOrWhiteSpace(valueCompare.ToString())) return true;
            return Value.To<decimal>() <= valueCompare.To<decimal>();
        }

        public override string GetMessage() => "MB18_{0}_{1}";
        public override object[] GetDataFormats()
        {
            string nameAlias = string.Empty;
            var pi = ObjectType.GetProperty(_fieldCompare);
            if (pi != null)
            {
                var fa = MemberInfoHelper.Inst.GetAttribute<PropertyInfoAttribute>(pi, true);
                if (fa != null) nameAlias = fa.Name;
            }
            return new object[] { FieldName, nameAlias ?? _fieldCompare };
        }
    }
}