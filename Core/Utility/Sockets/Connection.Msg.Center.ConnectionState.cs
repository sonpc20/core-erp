using Core.Forms;

namespace Core.Utility.Sockets
{
    public abstract class Connection<TMsg, TConnection, TCenter, TState> : Connection<TMsg, TConnection, TCenter>
        where TMsg : Msg<TConnection>
        where TConnection : Connection
        where TCenter : ICenter
        where TState : ConnectionState, new()
    {
        protected override ConnectionState CreateConnectionState() => new TState();
        new public TState State
        {
            set => base.State = value;
            get => base.State as TState;
        }
    }
}