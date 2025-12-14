using System;
using System.Data;
using System.Text.RegularExpressions;

namespace Core.Attributes.Validators
{
    public class ValidatorExpressionMathAttribute : ValidatorAttribute
    {
        private static readonly Regex R1 = new Regex(@"^(@\d+|\+|\-|\*|\/|\s|\d+|\(|\))+$");
        private static readonly Regex R2 = new Regex(@"@\d+");

        public override object[] GetDataFormats() => new object[] { FieldName };
        public override string GetMessage() => "MB27_{0}";
        public override bool Validate()
        {
            if (Value == null) return false;
            var expression = Convert.ToString(Value);

            // Bước 1: Kiểm tra cú pháp cơ bản
            if (!R1.IsMatch(expression)) return false;

            // Bước 2: Kiểm tra cặp ngoặc
            if (!AreParenthesesBalanced(expression)) return false;            

            var exp = R2.Replace(expression, "1");

            // Bước 3: Kiểm tra cú pháp tính toán
            try
            {
                var result = new DataTable { }.Compute(exp, string.Empty);
            }
            catch
            {
                return false; // Nếu có lỗi cú pháp, biểu thức không hợp lệ
            }

            return true; // Biểu thức hợp lệ
        }

        // Hàm kiểm tra cặp ngoặc có cân bằng hay không
        private bool AreParenthesesBalanced(string expression)
        {
            int balance = 0;
            foreach (char c in expression)
            {
                if (c == '(') balance++;
                if (c == ')') balance--;
                if (balance < 0) return false; // Nếu ngoặc đóng trước ngoặc mở
            }
            return balance == 0; // Đảm bảo tất cả ngoặc đều cân bằng
        }
    }
}