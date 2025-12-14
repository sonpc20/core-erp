using Core.Forms;
using Core.Utility.GoogleApi;
using Core.Extensions;

namespace Core.Sites.Libraries.Business
{
    [PlayInfo(TypePlay = typeof(FireBasePlay), Stt = 3)]
    public partial class WebCenter
    {
        public partial class SettingVariables
        {
            public string FireBaseCredentiaJson { set; get; }
        }

        public FireBasePlay FireBase { set; get; }

        public class FireBasePlay : Play
        {
            public FireBase Sender { set; get; }
            public override void Start()
            {
                Center.FireBase = this;
                Sender = new FireBase { CredentiaJson = Center.Setting.FireBaseCredentiaJson };
                if (Sender.CredentiaJson.IsNotNull()) Sender.Start();
            }

            public void Reload()
            {
                Sender.CredentiaJson = Center.Setting.FireBaseCredentiaJson;
                if (Sender.CredentiaJson.IsNotNull()) Sender.ReStart();
            }
        }
    }
}
