using Core.Business.Entities;
using Core.Extensions;
using System.Collections.Concurrent;
using System.Collections.Generic;
namespace Core.Sites.Libraries.Business
{
    public partial class WebCenter
    {
        public GlobalConfig GlobalConfig { private set; get; }
        public void SetGlobalConfig(GlobalConfig config) => GlobalConfig = config;

        private ConcurrentQueue<Label.QueueItem> LabelNewQueue { set; get; } = new ConcurrentQueue<Label.QueueItem> { };
        public void SendNewLabel(List<Label.QueueItem> items) => items.ForEach(item => { if (item.Lexicon.Trim().IsNotNull()) LabelNewQueue.Enqueue(item); });
        public void SendNotification(Notification.Data data) => AppSetting.HubHelper.PushNotification(data);        
    }
}