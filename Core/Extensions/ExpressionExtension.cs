using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
namespace Core.Extensions
{    
    public static class ExpressionExtension
    {        
        public static object GetValue(this Expression me)
        {            
            var objectMember = Expression.Convert(me, typeof(object));            
            return Expression.Lambda<Func<object>>(objectMember).Compile()();
        }

        /// <summary>
        /// Lấy ra tên thuộc tính nếu sử dụng lamda
        /// a => a.Name 
        /// </summary>
        /// <param name="propertyLamda"></param>
        /// <returns></returns>
        public static string GetName(this LambdaExpression propertyLamda)
        {
            var me = propertyLamda.GetMemberInfo();
            return me.IsNull() ? string.Empty : me.Name;
        }

        public static MemberInfo GetMemberInfo(this LambdaExpression propertyLamda)
        {
            var me = propertyLamda.Body is MemberExpression ? propertyLamda.Body as MemberExpression : (propertyLamda.Body as UnaryExpression).Operand as MemberExpression;
            return me.IsNull() ? null : me.Member;
        }

        public static string GetVariableName<T, TValue>(this Expression<Func<T, TValue>> expression)
        {
            if (expression.Body is MemberExpression memberExpression)
            {
                // Lấy tên biến từ thành phần biểu thức
                return memberExpression.Expression.ToString();
            }
            else if (expression.Body is UnaryExpression unaryExpression && unaryExpression.Operand is MemberExpression operand)
            {
                // Nếu thành phần biểu thức là một unary expression (vd: Convert), chúng ta lấy tên biến từ operand
                return operand.Expression.ToString();
            }

            throw new ArgumentException("Invalid expression");
        }

        /// <summary>
        /// Lấy ra danh sách dữ liệu dạng Key Value từ một biểu thức dạng phương thức
        /// </summary>
        /// <param name="propertyLamda"></param>
        /// <returns></returns>
        public static Dictionary<string, object> GetValues(this LambdaExpression propertyLamda)
        {
            // Tạo dic lưu trữ kết quả trả ra
            var dic = new Dictionary<string, object>();

            // Nếu Null và không phải MethodCallExpression
            if (propertyLamda.IsNull() || !(propertyLamda.Body is MethodCallExpression)) return dic;

            // Mảng Expression tham số 
            var arg = (propertyLamda.Body as MethodCallExpression).Arguments[0] as NewArrayExpression;

            // Duyệt qua từng Expression tham số để lọc lấy thông tin Field và Value
            for (int i = 0; i < arg.Expressions.Count; i++)
            {
                // Lấy ra MemberExpression
                var me = arg.Expressions[i] is MemberExpression ? arg.Expressions[i] as MemberExpression : (arg.Expressions[i] as UnaryExpression).Operand as MemberExpression;

                // Nếu không có MemberExpression thì tiếp tục
                if (me.IsNull()) continue;

                // Lấy giá trị cho Param
                dic[me.Member.Name] = me.GetValue();
            }

            // return
            return dic;
        }
    }

    /// <summary>
    /// Mở rộng cho ExpressionType
    /// </summary>
    public static class ExpressionTypeExtender
    {
        /// <summary>
        /// Convert ExpressionType thành ExpressionType của Sql
        /// </summary>
        /// <param name="et"></param>
        /// <returns></returns>
        public static string GetExpression(this ExpressionType et)
        {
            switch (et)
            {
                case ExpressionType.Equal: return "=";
                case ExpressionType.GreaterThan: return ">";
                case ExpressionType.GreaterThanOrEqual: return ">=";
                case ExpressionType.LessThan: return "<";
                case ExpressionType.LessThanOrEqual: return "<=";
                case ExpressionType.NotEqual: return "<>";
                case ExpressionType.AndAlso: return "AND";
                case ExpressionType.OrElse: return "OR";
                case ExpressionType.Add: return "+";
                case ExpressionType.Subtract: return "-";
                case ExpressionType.Divide: return "/";
                case ExpressionType.Power: return "*";
            }

            return string.Empty;
        }
    }

    /// <summary>
    /// Thêm các phương thức cho MethodCallExpression
    /// </summary>
    public static class MethodCallExpressionExtender
    {
        /// <summary>
        /// Lấy mảng giá trị của tham số truyền vào
        /// </summary>
        /// <param name="mce"></param>
        /// <returns></returns>
        public static object[] GetValueOfParameter(this MethodCallExpression mce) => mce.Arguments.Select(c => Expression.Lambda(c is UnaryExpression ? ((UnaryExpression)c).Operand : c).Compile().DynamicInvoke()).ToArray();
    }
}