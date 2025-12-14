using Core.Api.Drivers.Utilities;
using Core.Api.Drivers.Web.Entities;
using Core.Business.Entities;
using Core.Web.WebBase;

namespace Core.Api.Drivers.Web
{
    public class WebDriver : ApiDriverBase
    {
        public int UserId { set; get; }

        public string GetToken() => new LoginByToken { UserId = UserId, Date = Stw.DateNow, Device = Device.Browser, SecondsExpire = 60 }.Encryt();

        public UploadFile.Response UploadFile(UploadFile.Request request) => Call<UploadFile.Request, UploadFile.Response>("/api/UploadFile", request, GetToken());
    }
}