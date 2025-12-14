using Core.Forms;

namespace Core.Utility.Sockets
{
    public partial class SlaveCenter<TThread, TCenter, TConnection>
    {
        public abstract partial class Worker : CenterThread<TCenter>
        {
            sealed protected override void DoWork()
            {
                if (ConditionForQuitWork) return;
                Work();
            }

            protected virtual bool ConditionForQuitWork => !Center.Logged || Center.IsRestarting;
            protected abstract void Work();
        }
    }
}