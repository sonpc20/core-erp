using Core.Attributes.Validators;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Reflectors;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.UI;
namespace Core.Web.WebBase
{
    public class PageAjax : PageAjaxBase, IAjax
    {
        protected override void DoOnPageLoad()
        {
            // Type của đối tượng chứa phương thức Ajax mà client đang yêu cầu
            var typeAjaxable = "{0}.{1},{0}".Frmat(GetAssemblyOfMethod(), Request.QueryString["_o"]);
            var typeAjax = Type.GetType(typeAjaxable);

            // Lấy phương thức cần thực hiện
            var method = typeAjax.GetMethod(Request.QueryString["_m"]);

            // Lấy ra điều kiện gọi phương thức và kiểm tra có được phép gọi phương thức hay không
            var conditions = method.GetAttributes<AjaxRequestConditionAttribute>().OrderBy(a => a.Stt).ToList();//.FirstOrDefault(c => !c.Condition);
            if (conditions.Count != 0)
            {
                var condition = conditions.FirstOrDefault(c => !c.Condition);
                if (condition != null) throw new ErrorMessageException(condition.Msg, condition.DataFormats);
            }

            BeforeRequest(conditions);

            // Tìm attribute bound method
            // Trước khi thực hiện gọi phương thức ajax
            var abr = ReflectMethodInfo<AjaxBoundRequestAttribute>.Inst[method];
            abr?.Before();

            object result = null;

            if (Request.ContentType.Contains("application/json"))
            {
                string json = null;

                using (var reader = new StreamReader(Request.InputStream))
                {
                    json = reader.ReadToEnd();
                }

                Context.Items["JsonPost"] = json;

                var dict = JsonConvert.DeserializeObject<Dictionary<string, object>>(json);

                // Lấy danh sách tham số của method
                var @params = method.GetParameters().Select(p =>
                {
                    object value = null;

                    // Nếu json có key trùng tên tham số, parse sang đúng kiểu
                    if (dict.TryGetValue(p.Name, out var rawValue))
                    {
                        if (rawValue != null)
                        {
                            // Nếu tham số là kiểu đơn giản (int, bool, string, v.v...)
                            if (rawValue is JToken token) value = token.ToObject(p.ParameterType);
                            else if (p.ParameterType.IsEnum)
                            {
                                var enumUnderlyingType = Enum.GetUnderlyingType(p.ParameterType);
                                object convertedValue = Convert.ChangeType(rawValue, enumUnderlyingType);
                                value = Enum.ToObject(p.ParameterType, convertedValue);
                            }
                            else value = Convert.ChangeType(rawValue, p.ParameterType);
                        }
                    }

                    // Nếu không có trong JSON, dùng default(T)
                    else value = p.ParameterType.GetDefault();

                    // Validate
                    if (value != null)
                    {
                        var nva = p.GetCustomAttribute<NeedValidateAttribute>();
                        if (nva != null)
                        {
                            if (nva is INeedBuildValue) value = nva.As<INeedBuildValue>().BuildValue(value);
                            var vm = value.Validate(nva.FullProperties);
                            if (!vm.IsValid) throw new ValidatorException(vm);
                        }
                    }

                    return value;

                }).ToArray();

                result = method.Invoke(Activator.CreateInstance(typeAjax), @params);
            }
            else
            {
                result = method.Invoke(Activator.CreateInstance(typeAjax), null);
            }             
            
            if (result != null) this.SetData("Output", result);
            EndCallMethod(method, result);

            // Sau khi thực hiện phương thức ajax
            abr?.After();
        }
        protected virtual void EndCallMethod(MethodInfo method, object result) { }
        protected virtual void BeforeRequest(List<AjaxRequestConditionAttribute> conditions) { }
        protected virtual void OnValidateParam(object obj) { }
        protected virtual string GetAssemblyOfMethod() => Request.QueryString["_n"];
    }

    public class PageAjaxBase : Page, IAjax
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.HttpMethod != "POST")
            {
                Response.StatusCode = 405; // Method Not Allowed
                Response.Write("Method Not Allowed. Please use POST method.");
                Response.End();
            }

            Exception exp1 = null, exp2 = null;
            try { DoOnPageLoad(); }
            catch (Exception ex)
            {
                // Lấy ra Exception ở bên trong
                var exInner = ex.InnerException;

                // Chừng nào mà Exception bên trong không phải null thì kiểm tra lấy tiếp
                Exception exTemp = null;
                while (exInner != null)
                {
                    exTemp = exInner;
                    exInner = exInner.InnerException;
                }

                // Lấy ra Exeption 
                exTemp = exTemp ?? ex;

                // Thông báo
                string msg;
                if (exTemp.Is<IExceptionMessage>())
                {
                    msg = exTemp.As<IExceptionMessage>().GetMsg();
                    this.SetData("IsMessageAlert", true);
                }
                else
                {
                    msg = exTemp.Message;
                    OnLogError(exTemp);
                }

                this.SetData("MessageError", msg);

                this.SetData("ErrorType", ex.GetType().Name);
                if (exTemp.Is<ValidatorException>())
                    this.SetData("FieldError", exTemp.As<ValidatorException>().ValidatorMessage.FieldName);

                if (exTemp != null) this.SetData("ErrorTypeInner", exTemp.GetType().Name);

                exp1 = ex;
                exp2 = exTemp;
            }
            finally
            {
                OnWriteResponse(exp1, exp2);
                if ((exp1 != null && exp1.GetType().Name == typeof(EndException).Name) || (exp2 != null && exp2.GetType().Name == typeof(EndException).Name)) { }
                else EndRequest();
            }
        }

        protected virtual void OnLogError(Exception ex) { }
        protected virtual void OnWriteResponse(Exception e1, Exception e2) => Response.Write(ResponseMessage.Current.ToJson2());
        protected virtual void EndRequest() { }
        protected virtual void DoOnPageLoad() { }
    }

    public interface IExceptionMessage
    {
        string Message { get; }
        object[] DataFormats { get; }
    }
    public class ErrorMessageException : Exception, IExceptionMessage
    {
        public object[] DataFormats { private set; get; }
        public ErrorMessageException(string msg, params object[] dataFormats) : base(msg) => DataFormats = dataFormats;
    }
    public class Error : ErrorMessageException
    {
        public Error(string msg, params object[] dataFormats):base(msg, dataFormats) { }
    }

    public class StringFormat
    {
        public string String { private set; get; }
        public object[] DataFormats { private set; get; }

        public StringFormat(string str, params object[] dataFormats)
        {
            String = str;
            DataFormats = dataFormats;
        }
    }
    public static class IExceptionMessageExtension
    {
        public static string GetMsg(this IExceptionMessage em)
        {
            var msg = em.Message;
            var labelItem = msg.GetLabelItem();

            msg = labelItem == null || labelItem.Label == null ? msg.Translate() : $"{labelItem.Label.Code}: {labelItem.Value}";

            var dataFormats = em.DataFormats;
            if (dataFormats != null && dataFormats.Length > 0) msg = msg.Frmat(dataFormats);
            return msg;
        }
    }

    public interface ILabel
    {
        string Value { get; }
        string Code { get; }
    }
    public class LabelItemForCache
    {
        public ILabel Label { get; set; } // Đây là Attribute Label của Const. Có giá trị ở Db nhưng chưa chắc đã có ILabel (vì ILabel phục vụ cho việc throw exception)
        public string Value { set; get; } // Giá trị được lưu trữ ở Db
    }
}