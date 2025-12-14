using Core.Business;
using Core.Business.Entities;
using Core.Caching;
using Core.Extensions;
using Core.Sites.Libraries;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web.UI;

namespace Core.Sites.Apps.Services
{
    public partial class JsLabel : Page, IAjax
    {
        public void Page_Load(object sender, EventArgs e)
        {
            var langId = this.Query<int>("lang");
            var data = new Dictionary<string, string> { };
            Label.GetAllLabelItems(1, langId).Where(l => l.ForJs).ForEach(l => data[l.Lexicon] = l.Value);
            try
            {
                var companyId = PortalContext.CurrentUser.CurrentCompanyId;
                if (companyId != 1)
                    Label.GetAllLabelItems(companyId, langId).Where(l => l.ForJs).ForEach(l => data[l.Lexicon] = l.Value);
            }
            catch { }

            if (PortalContext.Session.IAccountInfo != null && PortalContext.Session.IAccountInfo.UserLogin != null)
            {
                Response.Write("var currentUser = " + PortalContext.Session.IAccountInfo.UserLogin.UserId + ";\n");
                Response.Write("var sessionType = " + (byte)PortalContext.Session.SessionType + ";\n");
            }

            Response.Write("var hubServer = '" + AppSetting.HubServer + "';\n");
            Response.Write("var langId = " + langId + ";\n");
            Response.Write("var langs = " + data.ToJson2() + ";\n");
            Response.Write("var verJs = " + ResourceAttribute.VerJs + ";\n");

            try
            {                
                Response.Write("function AppConfig() { };");
                Response.Write("AppConfig.User = " + PortalContext.CurrentUser.Config.ToJson2() + ";");
                // Response.Write($"AppConfig.UrlHome = {UrlHelper.Home.ToJson()};");
            }
            catch { }

            Response.Write(CacheEnum.GetData());
        }

        public class CacheEnum : CacheByWebCacheFactory<string, CacheEnum>
        {
            protected override string LoadForCache()
            {
                var builder = new StringBuilder();
                builder.AppendLine("var Enums = {}");
                EnumCenter.Inst.Types.ForEach(type =>
                {
                    if (!type.IsEnum) return;

                    var typeNames = type.FullName.Split('.');
                    var typeName = typeNames[typeNames.Length - 1].Replace("+", "_");

                    var fields = type.GetFields();
                    builder.AppendLine($"Enums.{typeName} = {{}};");

                    for (var i = 1; i < fields.Length; i++)
                    {
                        builder.AppendLine($"Enums.{typeName}.{fields[i].Name} = {fields[i].GetRawConstantValue()};");
                    }
                });

                return builder.ToString();
            }
        }
    }
}