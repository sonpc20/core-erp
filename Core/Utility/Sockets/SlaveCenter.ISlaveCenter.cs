using Core.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Core.Utility.Sockets
{
    public partial class SlaveCenter<TThread, TCenter, TConnection> : ISlaveCenter
    {
        public void Login() => DoLogin();

        protected abstract void DoLogin();

        private bool logged = false;
        public bool Logged
        {
            get { return logged; }
            set
            {
                if (logged = value)
                {
                    Connection.SendMsgFails();
                    IsRestarting = false; LastRestart = null;
                    OnLoginSuccess();
                }
            }
        }

        protected virtual void OnLoginSuccess() { }

        public bool IsRestarting { get; private set; }

        public void Restart()
        {
            Restarting();
            IsRestarting = true;
            LastRestart = Stw.DateNow;
            StopConnection();
            StartConnection();
        }

        protected virtual void Restarting() { }

        public DateTime? LastRestart { get; private set; }

        [Browsable(false)]
        private readonly List<IMsgInfo> msgFails = new List<IMsgInfo>();

        [Browsable(false)]
        public List<IMsgInfo> MsgFails => msgFails;
    }

    public interface ISlaveCenter : ICenter
    {
        bool Logged { get; }
        void Login();
        bool IsRestarting { get; }
        void Restart();
        DateTime? LastRestart { get; }

        List<IMsgInfo> MsgFails { get; }

        int TotalFailForRestart { set; get; }
        int TotalFailForShow { set; get; }
        int TotalSecondsTimeoutRestart { set; get; }
        int CheckingRestartAfterSeconds { set; get; }
    }
}