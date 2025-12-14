using Core.Forms;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Utility;
using Core.Utility.Xml;
using System;
using System.Linq;
using System.Xml.Serialization;
namespace Core.Sites.ServerForms.Utilities
{
    public class FormServer : Messagable, ICenter
    {
        public Setting Config { get; } = new Setting();
        public void ResetConfig()
        {
            Reset(Web);
            Reset(Form);
            
            Config.WebCenterSetting.CopyTo(Web.Setting, Web.OnChangeSetting);
            Web.Workers.OfType<IWorkerOneSecond>().ToList().ForEach(worker => worker.ResetWorkersCanRun());
        }
        private void Reset(ICenter center)
        {
            if (center == null) return;

            center.IsDebug = Config.IsDebug;
            center.IsNeedShowMessage = Config.IsNeedShowMessage;
            center.NeedWriteLogError = Config.NeedWriteLogError;
        }

        [Serializable, XmlRoot("root")] public class Setting : ConfigBase
        {
            [XmlElement] public string ServerName { set; get; }

            [XmlElement] public bool IsDebug { set; get; }
            [XmlElement] public bool IsNeedShowMessage { set; get; }
            [XmlElement] public bool NeedWriteLogError { set; get; }

            [XmlElement] public string SignalRSelfHostIP { set; get; }
            [XmlElement] public string HttpServer_Host { set; get; } = "http://localhost:5002";

            [XmlElement] public WebCenter.SettingVariables WebCenterSetting { set; get; } = new WebCenter.SettingVariables { };

            [XmlElement] public int JobAutomaticRetry { set; get; }
            [XmlElement] public string JobDashboardUrl { set; get; }
        }

        public FormCenter Form { private set; get; }
        public WebCenter Web { private set; get; }
        public void Start()
        {
            Form = new FormCenter { Parent = this };
            Web = new WebCenter { RunFromWeb = false };

            Form.Message += msg => ShowMessage(msg);
            Web.Message += msg => ShowMessage(msg);

            ResetConfig();
            Web.Start();
            Form.Start();            
        }
        public void Stop()
        {
            if (Form != null) Form.Stop();
            if (Web != null) Web.Stop();
        }
        public bool IsDebug
        {
            get => Config.IsDebug;
            set => Config.IsDebug = value;
        }
        public bool IsNeedShowMessage
        {
            get => Config.IsNeedShowMessage;
            set => Config.IsNeedShowMessage = value;
        }
        public bool NeedWriteLogError
        {
            get => Config.NeedWriteLogError;
            set => Config.NeedWriteLogError = value;
        }
    }
}