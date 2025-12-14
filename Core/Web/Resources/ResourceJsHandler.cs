namespace Core.Web.Resources
{
    public class ResourceJsHandler : ResourceHandler<ResourcesConfig>
    {
        protected override HandlerType ContentType => HandlerType.Js;
    }
}