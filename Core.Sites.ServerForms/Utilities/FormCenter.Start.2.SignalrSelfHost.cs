using Core.Forms;
using Core.Sites.Hubs;
using Microsoft.Owin.Hosting;
using System;

namespace Core.Sites.ServerForms.Utilities
{
    [PlayInfo(TypePlay = typeof(SignalrSelfHostPlay), Stt = 2)]
    public partial class FormCenter
    {   
        public class SignalrSelfHostPlay : Play
        {
            private IDisposable host = null;

            protected string IpAddress { get => Center.Parent.Config.SignalRSelfHostIP; set => Center.Parent.Config.SignalRSelfHostIP = value; }

            public override void Start() => host = WebApp.Start<Startup>($"{IpAddress}");
            public override void Stop() => host?.Dispose();
        }
    }
}