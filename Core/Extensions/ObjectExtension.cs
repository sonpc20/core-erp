using Core.Attributes;
using Core.Attributes.Validators;
using Core.Types;
using Core.Utility;
using Core.Utility.MsgSerialize;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Reflection;
using System.Web;
using System.Web.UI;

namespace Core.Extensions
{
    public static partial class ObjectExtension
    {
        public static string HtmlEncode(this object value) => HttpUtility.HtmlEncode(value);
        public static string HtmlDecode(this string value) => WebUtility.HtmlDecode(value);
        public static T To<T>(this object obj, T @default)
        {
            if (obj == null) return @default;

            var convert = SqlTypeDescriptor.Inst.GetConverter(typeof(T));
            try
            {
                return convert.CanConvertFrom(obj.GetType()) ? (T)convert.ConvertFrom(obj) : @default;
            }
            catch
            {
                return default;
            }

        }
        public static object To(this object obj, Type type)
        {
            if (obj.IsNull()) return type.GetDefault();
            var convert = SqlTypeDescriptor.Inst.GetConverter(type);
            return convert.CanConvertFrom(obj.GetType()) ? convert.ConvertFrom(obj) : type.GetDefault();
        }
        public static T To<T>(this object obj) => obj.To<T>(default);
        public static ValidatorMessage Validate(this object obj, Dictionary<string, object> values, bool validateFullProperties)
        {
            var type = obj.GetType();

            // Danh sách property có chứa attribute thực hiện validate
            var prs = obj.GetType().GetListPairPropertyListAttribute<ValidatorAttribute>();

            // Bắt buộc phải validate hết dù trường đó ko post lên
            if (validateFullProperties)
                prs.FindNewItems(values, p => p.T1.Name, v => v.Key).ToList().ForEach(p => values[p.T1.Name] = null);

            // Join để thực hiện validate key trùng với tên property
            var list = values.Join(prs, v => v.Key, p => p.T1.Name, (v, p) => new { V = v, P = p }).ToList();

            for (var i = 0; i < list.Count; i++)
            {
                var vm = DoValidate(list[i].P, list[i].V.Value, values, type); // Thực hiện validate với property đang xét
                if (vm != null) return vm;
            }

            // Message thực hiện validate
            return ValidatorMessage.GetDefault();
        }
        public static ValidatorMessage Validate(this object obj, NameValueCollection values, bool validateFullProperties) => obj.Validate(values.ToDic(), validateFullProperties);
        private static ValidatorMessage DoValidate(Pair<PropertyInfo, List<ValidatorAttribute>> pr, object value, Dictionary<string, object> data, Type typeObject)
        {
            // Property quy định alias tên thuộc tính
            var pif = pr.T1.GetAttribute<PropertyInfoAttribute>();

            // Tên alias
            var name = pif == null ? pr.T1.Name : pif.Name;

            // sắp xếp thứ tự các validator
            var list = pr.T2.OrderBy(v => v.Stt).ToList();

            // Duyệt qua các validator của property
            for (var j = 0; j < list.Count; j++)
            {
                var validator = list[j];

                // Thiết lập giá trị cần thực hiện validate
                validator.SetData(value, name);
                validator.Data = data;
                validator.ObjectType = typeObject;

                // Thực hiện valiate
                if (!validator.Validate()) return new ValidatorMessage
                {
                    Status = ValidatorStatus.InValid,
                    Message = validator.GetMessage(),
                    DataFormats = validator.GetDataFormats(),
                    FieldName = pr.T1.Name
                };
            }
            return null;
        }
        public static ValidatorMessage Validate(this object obj, bool validateFullProperties)
        {
            var prs = obj.GetType().GetListPairPropertyListAttribute<ValidatorAttribute>();
            return obj.Validate(prs.ToDictionary(p => p.T1.Name, p => p.T1.GetValue(obj)), validateFullProperties);
        }
        public static void ValidateAndThrowException(this object obj, bool validateFullProperties)
        {
            var vm = obj.Validate(validateFullProperties);
            if (vm.IsValid) return;
            throw new ValidatorException(vm);
        }

        public static bool Is<T>(this object obj) => obj is T;
        public static List<object> CastToList(this object obj)
        {
            if (obj.Is<string>()) return null;
            if (obj.Is<IListSource>()) return obj.As<IListSource>().GetList().Cast<object>().ToList(); // Nếu là IListSource 
            if (obj.Is<IEnumerable>()) return obj.As<IEnumerable>().Cast<object>().ToList(); // Nếu là IEnumerable thì lấy object
            return null;
        }
        public static bool IsNull(this object obj) => obj == null;
        public static bool IsNotNull(this object obj) => obj != null;
        public static T As<T>(this object obj) => obj.IsNull() ? default : (T)obj;
        public static void As<T>(this object obj, Action<T> action) 
        {
            if (!obj.Is<T>()) return;
            var t = obj.As<T>();
            if (t != null) action(t);
        }
            
        public static void Parse(this object obj, NameValueCollection values, bool ignoreCase) => obj.Parse(values.ToDic(), ignoreCase);
        public static void Parse(this object obj, DataRow dr, bool ignoreCase)
        {
            var dic = new Dictionary<string, object>(); // Dùng dic để lưu các giá trị
            dr.Table.Columns.Cast<DataColumn>().ToList().ForEach(c => dic[c.ColumnName] = dr[c]); // Duyệt qua từng Column
            obj.Parse(dic, ignoreCase);
        }
        public static void Parse(this object obj, Dictionary<string, object> dic, bool ignoreCase)
        {
            if (ignoreCase) obj.Parse(dic, p => p.Name.ToLower(), name => name.ToLower());
            else obj.Parse(dic, p => p.Name, name => name);
        }
        private static void Parse(this object obj, Dictionary<string, object> dic, Func<PropertyInfo, string> getPropertyName, Func<string, string> getKeyName)
        {
            var type = obj.GetType();
            var pis = type.GetListProperties().Where(p => p.CanWrite);
            pis.Join(dic, p => getPropertyName(p), d => getKeyName(d.Key), (p, d) => { p.SetValue(obj, d.Value.ConvertToType(p.PropertyType)); return false; }).Count();
        }
        public static object ConvertToType(this object obj, Type type)
        {
            var converter = SqlTypeDescriptor.Inst.GetConverter(type);
            var ctype = converter.GetType();

            if (ctype.Name == typeof(EnumConverter).Name && (obj.IsNull() || obj.ToString().IsNull())) return Enum.GetValues(type).GetValue(0);
            else if (converter.CanConvertFrom(obj.IsNull() ? typeof(DBNull) : obj.GetType())) return converter.ConvertFrom(obj);
            else if (obj.IsNotNull() && obj != DBNull.Value)
            {
                if (ctype.Name == typeof(EnumConverter).Name) return converter.ConvertFrom(obj.ToString());
                else if (ctype.Name == typeof(NullableConverter).Name && (converter as NullableConverter).UnderlyingType.IsEnum) return Enum.ToObject((converter as NullableConverter).UnderlyingType, obj);
            }
            return type.GetDefault();
        }

        /// <summary>
        /// Hàm thiết lập giá trị cho propertyName của đối tượng mà không có validate
        /// Chỉ dùng khi chắc chắn propertyName là có và value là giá trị gán được
        /// </summary>
        public static void SetValueToProperty(this object obj, string propertyName, object value) => obj.GetType().GetProperty(propertyName).SetValue(obj, value, null);

        public static T WhenNull<T>(this T t, Func<T> action) => t.IsNull() ? action() : t;
        public static T WhenValue<T>(this T t, T when, Func<T> action) => t.Equals(when) ? action() : t;
        public static TResult WhenNotNull<T, TResult>(this T t, Func<T, TResult> action) => t.IsNotNull() ? action(t) : default;
        public static object Eval            (this object obj, string member) => DataBinder.Eval(obj, member);
        public static object EvalField       (this object obj, string field) => obj.GetType().GetField(field).GetValue(obj);
        public static object GetPropertyValue(this object obj, string propertyName)
        {
            if (obj.IsNull()) return null;
            var pi = obj.GetType().GetProperty(propertyName);
            return pi.IsNull() ? null : pi.GetValue(obj, null);
        }
        public static string ToJson(this object obj) => JsonConvert.SerializeObject(obj);
        /// <summary>
        /// Return property value is not null
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="action"></param>
        /// <returns></returns>
        public static string ToJson2(this object obj, Action<JsonSerializerSettings> action = null)
        {
            var setting = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
            action?.Invoke(setting);
            return JsonConvert.SerializeObject(obj, setting);
        }

        public static T JsonToObject<T>(this string json)
        {
            if (json.IsNull()) return default;
            return JsonConvert.DeserializeObject<T>(json);
        }
        public static void Deserialize<T>(this byte[] bytes, T t) where T : class
        {
            var length = bytes.Length;
            var i = 0;

            TypePropertyIndex.Inst[t.GetType()].ForEach(p =>
            {
                if (i >= length) return;

                var provider = SerializeLibrary.GetByTypeCode(p.T1.PropertyType);
                var value = provider.Deserialize(bytes, p.T1.PropertyType, p.T2, ref i);
                p.T1.SetValue(t, value);
            });
        }
        public static byte[] Serialize<T>(this T t) // where T : class
        {
            return TypePropertyIndex.Inst[t.GetType()].SelectMany(p =>
            {
                var provider = SerializeLibrary.GetByTypeCode(p.T1.PropertyType);
                return provider.Serialize(p.T1.GetValue(t, null), p.T1.PropertyType, p.T2);
            }).ToArray();
        }

        public static string SerializeFormatString<T>(this T t) => TypePropertyIndex.Inst[t.GetType()].JoinString(p => SerializeLibrary.GetByTypeCode(p.T1.PropertyType).SerializeToString(p.T1.GetValue(t, null), p.T1.PropertyType, p.T2), "_");
        public static byte[] SerializeAnyType(this object t, Type type, TypeCode typeCode = TypeCode.Empty)
        {
            var provider = SerializeLibrary.GetByTypeCode(type);
            return provider.Serialize(t, type, typeCode == TypeCode.Empty ? null : new PropertyIndexAttribute { TypeCode = typeCode });
        }
        public static string SerializeToString<T>(this T t) where T : class, new() => Convert.ToBase64String(t.Serialize());
        public static string SerializeToString<T>(this T t, byte[] extend) where T : class, new() => Convert.ToBase64String(t.Serialize().Concat(extend).ToArray());
        public static T Deserialize<T>(this string content) where T : class, new()
        {
            var bytes = Convert.FromBase64String(content);
            var t = new T();
            bytes.Deserialize(t);
            return t;
        }
        public static bool IsNull<T>(this T? value) where T : struct => value == null || Equals(value, default(T));
        public static Dictionary<string, object> GetDictionary(this object obj)
        {
            if (obj == null) return null;
            return obj.GetType().GetProperties().Where(p => p.GetAttribute<PropertyInfoAttribute>() != null).ToDictionary(p => p.Name, p => p.GetValue(obj));
        }
        public static Dictionary<string, object> ToDictionary(this object obj)
        {
            if (obj == null) return null;
            return obj.GetType().GetProperties().ToDictionary(p => p.Name, p => p.GetValue(obj));
        }
        //public static string FormatMoney(this decimal? money) => (money == null || money == 0) ? "0₫" : money.Value.FormatMoney();
        //public static string FormatMoney(this decimal money) => money == 0 ? "" : money.ToString("###,###₫");

        public static string FormatNumber(this decimal? num) => num == null ? string.Empty : num.Value.ToString("###,###");
        public static string FormatNumber(this decimal num) => num.ToString("###,###");

        public static string FormatNumber2(this decimal? num) => num == null ? string.Empty : num.Value.ToString("###,###.##");
        public static string FormatNumber2(this decimal num) => num.ToString("###,###.##");
        public static string FormatNumber20(this decimal num) => num == 0 ? "0" : num.ToString("###,###.##");

        public static string FormatCurrency(this object obj, bool prefix = true, string symbols = "₫", string textWhenZero = "")
        {
            if (obj.IsNull() || obj.IsZero()) return textWhenZero;
            string value = obj.ToString().Trim();
            if (!decimal.TryParse(value, out decimal dec)) return value;
            string currency = dec.ToString("###,###.##");
            var result = prefix ? $"{symbols} {currency}" : $"{currency} {symbols}";
            return result;
        }

        public static List<Value<object>> SetAndCheckChange<T>(this T t, params Expression<Func<T, bool>>[] funcs) => funcs.Select(func =>
        {
            object value = null;
            object oldValue = null;
            string name = string.Empty;

            BinaryExpression be = null;

            if (func.Body.Is<BinaryExpression>()) be = func.Body.As<BinaryExpression>();
            else if (func.Body.Is<ConditionalExpression>()) be = func.Body.As<ConditionalExpression>().Test.As<BinaryExpression>();

            MemberExpression me = null;
            if (be.Left.Is<UnaryExpression>()) me = be.Left.As<UnaryExpression>().Operand.As<MemberExpression>();
            else me = be.Left.As<MemberExpression>();

            var mi = (PropertyInfo)me.Member;
            name = mi.Name;

            value = be.Right.GetValue();
            oldValue = t.Eval(name);

            if (value != null && value.GetType() != mi.PropertyType) value = value.To(mi.PropertyType);

            if (Equals(oldValue, value)) return null;

            t.SetValueToProperty(name, value);
            return new Value<object> { PropertyName = name, New = value, Old = oldValue };
        }).Where(v => v != null).ToList();
        public static void On<T, TValue>(this List<Value<object>> values, Expression<Func<T, object>> exp, Action<Value<TValue>> action)
        {
            var propertyName = exp.GetMemberInfo().Name;
            var valueObject = values.FirstOrDefault(v => v.PropertyName == propertyName);
            if (valueObject == null) return;

            var value = new Value<TValue> { PropertyName = propertyName, New = (TValue)valueObject.New, Old = (TValue)valueObject.Old };
            action(value);
        }
        public static bool IsZero(this object obj) => obj.IsNotNull() && "0".Equals(obj.ToString().Trim());
        public static bool IsTrue(this object obj) => obj.IsNotNull() && (bool)obj;
        public static dynamic ToDynamic(this object obj)
        {
            IDictionary<string, object> expando = new ExpandoObject();
            foreach (var property in obj.GetType().GetProperties())
                expando[property.Name] = property.GetValue(obj);
            return expando;
        }
        public static decimal? ToNull(this decimal t) => t == 0 ? (decimal?)null : t;

        public static T2 CopyTo<T1, T2>(this T1 from, T2 to, params string[] exclueProperties)
        {
            if (from == null) return to;
            var propertiesOfFrom = from.GetType().GetProperties().ToList(); //ReflectTypeListProperty.Inst[typeof(T1)];
            var propertiesOfTo   = typeof(T2).GetProperties(); // ReflectTypeListProperty.Inst[typeof(T2)];
            if (exclueProperties.Length > 0) propertiesOfFrom = propertiesOfFrom.FindNewItems(exclueProperties, p => p.Name, ex => ex).ToList();
            propertiesOfFrom.SJoin(propertiesOfTo, f => f.Name, t => t.Name, (pFrom, pTo) => 
            {
                if (!pTo.CanWrite) return;
                if (pFrom.PropertyType != pTo.PropertyType) return;
                pTo.SetValue(to, pFrom.GetValue(from));
            });
            return to;
        }
        public static T2 CopyTo<T2>(this object from, params string[] exclueProperties) where T2 : new() => from.CopyTo(new T2(), exclueProperties);
        public static void SetField<T, TValue>(Expression<Func<T, TValue>> field, TValue value)
        {
            var parameter = field.Parameters.Single();
            var body = field.Body;

            var lambda = Expression.Lambda<Action<T>>(
                Expression.Assign(body, Expression.Constant(value, typeof(TValue))),
                parameter);

            var setter = lambda.Compile();
        }

    }

    public class Value<T>
    {
        public T Old { set; get; }
        public T New { set; get; }
        public string PropertyName { set; get; }
    }
}