using Core.Api.Drivers.Utilities;
using Core.Api.Drivers.WebHub.Entities;
using Core.Business.Entities;
using Core.Extensions;

namespace Core.Api.Drivers.WebHub
{
    public class WebHubDriver : ApiDriverBase
    {
        public PushNotification.Response PushNotification(Notification.Data data)
        {
            var request = new PushNotification.Request { Data = data.ToJson2() };
            return Call<PushNotification.Request, PushNotification.Response>("api/PushNotification", request);
        }
        public Test.Response Test(Test.Request request) => Call<Test.Request, Test.Response>("api/Test", request);        
    }
}