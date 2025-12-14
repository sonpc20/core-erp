using Core.Extensions;
using Core.Reflectors;
using System;
namespace Core.Utility.WcfManager
{
    public class ServiceManager : Singleton<ServiceManager>
    {
        public Host CreateHost<T>(Action<ServiceInfoAttribute> action = null) where T : ServiceBase
        {            
            var sif = ReflectClassInfo<ServiceInfoAttribute>.Inst[typeof(T)];
            if (sif.IsNull()) return null;
            if (action.IsNotNull()) action(sif);
            Host host = new Host();
            host.SetServiceInfo(sif);
            return host;
        }
        public Host CreateHost<T>(int httpPort, int tcpPort, string ip = "") where T : ServiceBase => CreateHost<T>(sif =>
        {
            sif.Ip = ip;            
            if (httpPort != 0) sif.HttpPort = httpPort;
            if (tcpPort != 0) sif.TcpPort = tcpPort;
        });
    }
}