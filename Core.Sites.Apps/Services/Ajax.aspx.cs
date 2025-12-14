using Core.Business.Entities;
using Core.Extensions;
using Core.Reflectors;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities;
using Core.Utility;
using Core.Web.Extensions;
using Core.Web.WebBase;
using log4net;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web;

namespace Core.Sites.Apps.Services
{
    public partial class Ajax : PageAjax
    {
        FileResult fileResult = null;
        FileDownloadAttribute fd = null;
        private readonly ILog _log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        protected override void BeforeRequest(List<AjaxRequestConditionAttribute> conditions)
        {
            PortalContext.IsAjax = true;
            var path = Request.Query<string>("path");
            if (path.IsNotNull())
            {
                path = path.ToLower();
                PortalContext.CurrentPage = PortalContext.Page.GetPage(path, PortalContext.Session.SessionType);
            }

            if (conditions.Count == 0 && !PortalContext.IsValidSession(Request.Query<string>("sessionId"))) throw new NotAuthenException();
        }
        protected override void EndCallMethod(MethodInfo method, object result)
        {
            fd = ReflectMethodInfo<FileDownloadAttribute>.Inst[method];
            if (fd != null) fileResult = result as FileResult;
        }
        protected override void OnWriteResponse(Exception e1, Exception e2)
        {
            if (fd == null) base.OnWriteResponse(e1, e2);
            else
            {
                Response.ContentEncoding = Encoding.Unicode;
                var mimeInfo = EnumHelper<MimeType, MimeTypeInfoAttribute>.Inst.GetAttribute(fd.MimeType);
                Response.ContentType = mimeInfo.Type;
                using (var memStream = new MemoryStream())
                {
                    fileResult.Stream.CopyTo(memStream);
                    Response.BinaryWrite(memStream.ToArray());
                    try { fileResult.Stream.Dispose(); }
                    catch { }
                    finally { fileResult.End?.Invoke(); }
                }
                Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });
                Response.AddHeader("content-disposition", string.Format("attachment; filename = {0}", $"{fileResult.FileName}.{mimeInfo.Name}"));
            }
        }
        protected override void EndRequest()
        {
            if (PortalContext.Session.IsLoging) PortalContext.Session.ExtendTimeCookie();
        }
        protected override void OnValidateParam(object obj)
        {
            if (obj == null) return;
            if (obj.Is<ICompanyValidate>())
                obj.As<ICompanyValidate>().CompanyId = PortalContext.CurrentUser.GetCompanyId(obj.As<ICompanyValidate>().CompanyId);
        }
        protected override void OnLogError(Exception ex) => _log.Error(ex);
    }
}