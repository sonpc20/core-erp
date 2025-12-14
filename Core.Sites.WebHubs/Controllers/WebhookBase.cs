using Core.Business.Entities;
using Newtonsoft.Json;

namespace Core.Sites.WebHubs.Controllers
{
    public class WebhookBase
    {
        public class ProcessWH
        {
            public virtual void Process(string json, Company.Config.WebhookToken token) { }
        }
        public class ProcessWH<T> : ProcessWH
        {
            sealed public override void Process(string json, Company.Config.WebhookToken token)
            {
                var t = JsonConvert.DeserializeObject<T>(json);
                Process(t, token);
            }

            protected virtual void Process(T data, Company.Config.WebhookToken token) { }
        }
    }
}