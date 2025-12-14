using Core.Utility;
namespace Core.Attributes.Validators
{
    public class ValidatorNotAllowEqualAttribute : ValidatorAttribute
    {
        private readonly string _fieldCompare = string.Empty;

        public ValidatorNotAllowEqualAttribute(string fieldCompare) => _fieldCompare = fieldCompare;

        public override bool Validate()
        {
            if (!Data.TryGetValue(_fieldCompare, out object valueCompare)) return true;
            if (valueCompare == null || Value == null) return true;
            return !Value.ToString().Equals(valueCompare.ToString());
        }

        public override string GetMessage() => "MB17{0}_{1}";
        public override object[] GetDataFormats()
        {
            string nameAlias = string.Empty;
            var pi = ObjectType.GetProperty(_fieldCompare);
            if (pi != null)
            {
                var fa = MemberInfoHelper.Inst.GetAttribute<PropertyInfoAttribute>(pi, true);
                if (fa != null)
                    nameAlias = fa.Name;
            }
            return new object[] { FieldName, nameAlias ?? _fieldCompare };
        }
    }
}