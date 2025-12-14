using Core.Api.Drivers.Server.Entities;
using Core.Sites.Libraries.Business;

namespace Core.Sites.ServerForms.Utilities
{
    public partial class FormCenter
    {
        public class SendNewLabelController : Controller<SendNewLabel.Request, SendNewLabel.Response>
        {
            protected override void FillResponse(SendNewLabel.Request request, SendNewLabel.Response response) => WebCenter.Inst.SendNewLabel(request.Items);
        }
    }
}