using Core.Api.Drivers.WebHub;
using Core.Business;
using Core.Business.Entities;
using Core.Extensions;
using Core.Forms;

namespace Core.Sites.Libraries.Business
{
    [PlayInfo(TypePlay = typeof(ApiWebHubDriverPlay), Stt = 10)]
    public partial class WebCenter
    {
        public ApiWebHubDriverPlay ApiWebHub { set; get; }

        public partial class SettingVariables
        {
            public string WebHubApi { set; get; }
        }

        public class ApiWebHubDriverPlay : Play
        {
            private CenterHubHelper HubHelper { set; get; }
            private IHubHelper DefaultHelper { set; get; }

            public override void Start()
            {
                Center.ApiWebHub = this;
                DefaultHelper = AppSetting.HubHelper;
                HubHelper = new CenterHubHelper { };
                Reload();
            }

            public void Reload()
            {
                if (Center.Setting.WebHubApi.IsNull()) AppSetting.HubHelper = DefaultHelper;
                else
                {
                    HubHelper.Driver = new WebHubDriver { BaseUrl = Center.Setting.WebHubApi };
                    AppSetting.HubHelper = HubHelper;
                }
            }

            public class CenterHubHelper : IHubHelper
            {
                public WebHubDriver Driver { set; get; }
                public void PushNotification(Notification.Data data) => Driver.PushNotification(data);                
            }
        }
    }
}