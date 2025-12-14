using System.Text.RegularExpressions;
namespace Core.Attributes.Validators
{
    /// <summary>
    /// Không được phép nhiều khoảng trắng liên tiếp nhau
    /// </summary>
    public class ValidatorNotMultipleWhiteSpaceAttribute : ValidatorAttribute
    {
        /// <summary>
        /// regex kiểm tra có 2 ký tự trắng liên tiếp hay không
        /// </summary>
        private static readonly Regex regex = new Regex("\\s\\s");

        public override bool Validate()
        {
            if (Value == null) return true;
            return !regex.Match(Value.ToString()).Success;
        }

        public override string GetMessage() => "MB15{0}";
        public override object[] GetDataFormats() => new object[] { FieldName };
    }
}