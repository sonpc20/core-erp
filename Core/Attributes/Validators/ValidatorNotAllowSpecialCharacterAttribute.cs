using System.Text.RegularExpressions;
using Core.Extensions;
namespace Core.Attributes.Validators
{
    public class ValidatorNotAllowSpecialCharacterAttribute : ValidatorAttribute
    {
        //private static readonly Regex rg = new Regex("^[a-zA-Z0-9 ]*$");
        private readonly Regex _specialCharacterRegex = new Regex("^[a-zA-Z0-9.]*$");

        public override object[] GetDataFormats() => new object[] { FieldName };
        public override string GetMessage() => "MB16{0}";

        public override bool Validate()
        {
            if (Value.IsNull()) return true;
            return _specialCharacterRegex.IsMatch(Value.ToString());
        }
    }
}