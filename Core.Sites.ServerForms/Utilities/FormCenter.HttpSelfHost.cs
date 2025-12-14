using Core.Web.Api;

namespace Core.Sites.ServerForms.Utilities
{
    public partial class FormCenter
    {
        public abstract class Controller<TRequest, TResponse> : CoreApiController<TRequest, TResponse>
            where TRequest : class, new()
            where TResponse : ResponseBase, new()
        {
            protected FormCenter Center => Inst;
        }
    }
}