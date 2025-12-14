using Core.Business.Entities;

namespace Core.Sites.Libraries.Business
{
    public interface IContext
    {
        GlobalConfig GlobalConfig { get; }
    }

    public class ContextFromPortalContext : IContext
    {
        public GlobalConfig GlobalConfig => PortalContext.GlobalConfig.Config;
    }

    public class ContextFromWebCenter : IContext
    {
        public GlobalConfig GlobalConfig => WebCenter.Inst.GlobalConfig;
    }
}
