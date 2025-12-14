using Core.Extensions;
using System.Collections.Generic;
using System.Web;
namespace Core.Web.WebBase
{
    public class ResponseMessage
    {
        private string javaScript = string.Empty;
        public string JavaScript
        {
            get => javaScript;
            set => javaScript += value + ";";
        }
        public Dictionary<string, object> Data    {              get; } = new Dictionary<string, object>();
        public List<string>               Extends { private set; get; }

        public static ResponseMessage Current
        {
            get
            {
                if (!(HttpContext.Current.Items["ResponseMessage"] is ResponseMessage response)) HttpContext.Current.Items["ResponseMessage"] = response = new ResponseMessage();
                return response;
            }
        }
        public static void SetExtend(string extend)
        {
            if (Current.Extends == null) Current.Extends = new List<string> { };
            Current.Extends.Add(extend);
        }

        public static void NotifyWarning(string msg) => Current.JavaScript = "Core.notifyWarning({0})".Frmat(msg.ToJson());
        public static void NotifySuccess(string msg) => Current.JavaScript = "Core.notifySuccess({0})".Frmat(msg.ToJson());
        public static void NotifyError  (string msg) => Current.JavaScript = "Core.notifyError({0})".Frmat(msg.ToJson());
        public static void NotifyInfo   (string msg) => Current.JavaScript = "Core.notifyInfo({0})".Frmat(msg.ToJson());
        public static void SetTimeout(string func, int miliseconds) => Current.JavaScript = "setTimeout(function() { " + func + ";}, " + miliseconds + ")";
    }
}