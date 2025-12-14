using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Core.Utility
{
    public class ExpressionParser
    {
        public static decimal Evaluate(string expression, Dictionary<string, decimal> variables)
        {
            // Thay thế các biến trong biểu thức bằng giá trị thực
            foreach (var variable in variables)
            {
                string value = variable.Value.ToString();
                // Nếu giá trị là số âm, thêm dấu ngoặc để đảm bảo cú pháp đúng
                if (variable.Value < 0)
                {
                    value = $"({value})";
                }
                expression = expression.Replace(variable.Key, value);
            }

            // Xử lý mệnh đề ba ngôi trước
            expression = HandleTernaryOperators(expression);

            Stack<decimal> numbers = new Stack<decimal>();
            Stack<char> operators = new Stack<char>();

            for (int i = 0; i < expression.Length; i++)
            {
                if (char.IsDigit(expression[i]) || expression[i] == '.' || (expression[i] == '-' && (i == 0 || expression[i - 1] == '(')))
                {
                    int start = i;
                    if (expression[i] == '-') i++; // Nếu là số âm, bỏ qua dấu '-'
                    while (i < expression.Length && (char.IsDigit(expression[i]) || expression[i] == '.'))
                    {
                        i++;
                    }
                    numbers.Push(decimal.Parse(expression.Substring(start, i - start)));
                    i--;
                }
                else if (expression[i] == '(')
                {
                    operators.Push(expression[i]);
                }
                else if (expression[i] == ')')
                {
                    while (operators.Peek() != '(')
                    {
                        numbers.Push(ApplyOperation(operators.Pop(), numbers.Pop(), numbers.Pop()));
                    }
                    operators.Pop();
                }
                else if (IsOperator(expression[i]))
                {
                    while (operators.Count > 0 && Precedence(operators.Peek()) >= Precedence(expression[i]))
                    {
                        numbers.Push(ApplyOperation(operators.Pop(), numbers.Pop(), numbers.Pop()));
                    }
                    operators.Push(expression[i]);
                }
            }

            while (operators.Count > 0)
            {
                numbers.Push(ApplyOperation(operators.Pop(), numbers.Pop(), numbers.Pop()));
            }

            return numbers.Pop();
        }

        private static readonly Regex R = new Regex(@"(\(([^()]+)\s*\?\s*([^()]+)\s*:\s*([^()]+)\))");
        private static string HandleTernaryOperators(string expression)
        {
            // Regex để tìm mệnh đề ba ngôi            
            while (R.IsMatch(expression))
            {
                expression = R.Replace(expression, match =>
                {
                    var condition = match.Groups[2].Value.Trim();
                    var truePart  = match.Groups[3].Value.Trim();
                    var falsePart = match.Groups[4].Value.Trim();

                    // Đánh giá điều kiện
                    var conditionValue = Evaluate(condition, new Dictionary<string, decimal>());
                    var result = conditionValue != 0 ? truePart : falsePart;
                    return $"({result})";
                });
            }

            return expression;
        }
        private static decimal ApplyOperation(char operation, decimal b, decimal a)
        {
            switch (operation)
            {
                case '+': return a + b;
                case '-': return a - b;
                case '*': return a * b;
                case '/': return a / b;
                default: throw new InvalidOperationException("Không hợp lệ");
            }
        }
        private static bool IsOperator(char c) => c == '+' || c == '-' || c == '*' || c == '/';
        private static int Precedence(char op)
        {
            switch (op)
            {
                case '+':
                case '-': return 1;
                case '*':
                case '/': return 2;
                default : return 0;
            }
        }
    }
}
