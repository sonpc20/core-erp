//using Core.Forms;
//using Job.Hangfire.Server;

//namespace Core.Sites.ServerForms.Utilities
//{
//    [PlayInfo(TypePlay = typeof(HangfirePlay), Stt = 5)]
//    public partial class FormCenter
//    {
//        public class HangfirePlay : Play
//        {
//            private PlayHelper helper = new PlayHelper();

//            public override void Start()
//            {
//                helper.JobDashboardUrl = Center.Parent.Config.JobDashboardUrl;
//                helper.JobAutomaticRetry = Center.Parent.Config.JobAutomaticRetry;
//                helper.Play();
//            }

//            public override void Stop() => helper.Stop();
//        }
//    }
//}