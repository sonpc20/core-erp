using Core.Forms;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.SelfHost;

namespace Core.Sites.ServerForms.Utilities
{
    [PlayInfo(TypePlay = typeof(HttpSelfHostPlay), Stt = 4)]
    public partial class FormCenter
    {
        public class HttpSelfHostPlay : Play
        {
            private HttpSelfHostServer server = null;

            public class CustomHeaderHandler : DelegatingHandler
            {
                protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
                {
                    return base.SendAsync(request, cancellationToken).ContinueWith((task) =>
                    {
                        HttpResponseMessage response = task.Result;
                        response.Headers.Add("Access-Control-Allow-Origin", "*");
                        return response;
                    });
                }
            }

            public override void Start()
            {
                try
                {
                    var config = new HttpSelfHostConfiguration(Center.Parent.Config.HttpServer_Host);
                    config.Routes.MapHttpRoute("API Default", "api/{controller}/{id}", new { id = RouteParameter.Optional });
                    config.MessageHandlers.Add(new CustomHeaderHandler());

                    server = new HttpSelfHostServer(config);
                    server.OpenAsync().Wait();

                    Center.ShowMessage("Khởi động WebApi thành công");
                }
                catch
                {
                    Center.ShowMessage("Khởi động WebApi không thành công. Vui lòng thực hiện mở cổng hoặc chạy bằng quyền Admistrator");
                }
            }
            public override void Stop()
            {
                if (server == null) return;
                server.CloseAsync().Wait();
            }
        }
    }
}