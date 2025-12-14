namespace Core.Utility.Sockets
{
    public partial class SlaveCenter<TThread, TCenter, TConnection> : ISlaveCenter<TConnection>
    {
        public virtual int TotalFailForRestart { set; get; } = 10;         // 10
        public virtual int TotalFailForShow { set; get; } = 5;             // 5
        public virtual int TotalSecondsTimeoutRestart { set; get; } = 10;  // 10
        public virtual int CheckingRestartAfterSeconds { set; get; } = 3;  // 3

        public virtual string IPAddress { set; get; }
        public virtual int Port { set; get; }
        public TConnection Connection { get; private set; }
    }

    public interface ISlaveCenter<TConnection> where TConnection : class, ISlaveConnection
    {
        TConnection Connection { get; }
        void StartConnection();
        void StopConnection();
    }
}