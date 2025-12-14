using System.Linq;
using Core.Business;
using Core.Extensions;
using Core.Web.Api;
using Core.Web.WebBase;

namespace Core.Sites.Libraries.Business
{
    public abstract class ApiController<TRequest, TResponse> : CoreApiController<TRequest, TResponse>
        where TRequest : RequestBase, new()
        where TResponse : ResponseBase, new()
    {
        private LabelContext labelContext = null;
        public LabelContext Label
        {
            get
            {
                if (labelContext == null) labelContext = new LabelContext { };
                return labelContext;
            }
        }

        protected virtual bool RequireToken => false;

        sealed protected override void FillResponse(TRequest request, TResponse response)
        {
            request.ValidateAndThrowException(true);

            if (RequireToken)
            {
                var token = Request.Headers.GetValues("Token").FirstOrDefault();
                if (token.IsNull()) throw new Error(Const.CORE_26);
                if (!PortalContext.Session.Authen(token)) throw new Error(Const.CORE_26);

                Label.CompanyId = PortalContext.CurrentUser.CurrentCompanyId;
            }

            Label.LanguageId = request.LanguageId;
            OnFillResponse(request, response);
        }
        protected abstract void OnFillResponse(TRequest request, TResponse response);

        protected string Translate(string lexicon) => Label.Get(lexicon).Value;
        sealed protected override void OnError(TResponse response, IExceptionMessage ex) => Alert(response, ex.Message, ex.DataFormats);
        public void Alert(TResponse response, string msg, params object[] dataFormats)
        {
            var msgLabel  = Label.Get(msg, true);
            response.Code = msgLabel.Label?.Code;

            if (msgLabel.Label != null) msg = msgLabel.Label.Value;
            response.Message = dataFormats == null ? msg : msg.Frmat(dataFormats);
        }

        public abstract class Authen : ApiController<TRequest, TResponse>
        {
            sealed protected override bool RequireToken => true;
        }
    }
}