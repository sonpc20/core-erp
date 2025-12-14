using Core.Api.Drivers.WebHub.Entities;
using Core.Web.Api;

namespace Core.Sites.WebHubs.Controllers.WebHub
{
    public class TestController : CoreApiController<Test.Request, Test.Response>
    {
        protected override void FillResponse(Test.Request request, Test.Response response)
        {

        }
    }
}