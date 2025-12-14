using Core.Forms;
using System.Net.Sockets;

namespace Core.Utility.Sockets
{
    public abstract partial class SlaveCenter<TThread, TCenter, TConnection> : Center<TThread, TCenter>
            where TThread : CenterThread<TCenter>
            where TCenter : class, ICenter, ISlaveCenter, ISlaveCenter<TConnection>
            where TConnection : Connection<TCenter>, ISlaveConnection, new()
    {
        public class PlayConnection : Play
        {
            public override void Start() => Center.StartConnection();
            public override void Stop() => Center.StopConnection();
        }
        
        public void StopConnection()
        {
            try
            {
                logged = false;
                Connection?.Stop();
            }
            catch { }
            finally { Connection = null; }
        }
        public void StartConnection()
        {
            ShowMessage($"Đang thực hiện kết nối {IPAddress}:{Port}");
            var client = new TcpClient { NoDelay = true };
            client.Connect(IPAddress, Port);
            Connection = new TConnection { TcpClient = client, Center = this as TCenter };
            OnNewConnection();
            Connection.Start();
            Login();
        }
        protected virtual void OnNewConnection() { }
    }
}