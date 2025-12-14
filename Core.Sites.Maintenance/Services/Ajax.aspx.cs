using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Web.UI;

namespace Core.Sites.Maintenance.Services
{
    public partial class Ajax : Page
    {
        private static readonly JsonSerializerSettings Setting = new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };
        private static readonly string ResponseData = CreateResponse();
        public static string CreateResponse()
        {
            var rm = new ResponseMessage { };
            rm.Data["SiteMaintenance"] = Global.SiteUrl;
            return JsonConvert.SerializeObject(rm, Setting);
        }
        protected void Page_Load(object sender, EventArgs e) => Response.Write(ResponseData);
    }

    public class ResponseMessage
    {
        public string JavaScript { set; get; }
        public Dictionary<string, object> Data { get; } = new Dictionary<string, object>();
    }
}