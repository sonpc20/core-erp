using Core.Business.Entities;
using Core.Business.Entities.Send;
using Core.Business.Entities.Send.Enum;
using Core.Sites.Libraries.Business.CompanyCenter;

namespace Core.Sites.Libraries.Business
{
    public partial class WebCenter
    {
        public partial class SettingVariables
        {
            public int RunWorkerSms_Time { set; get; }
        }

        public partial class Worker
        {
            public partial class Send
            {
                public class WorkerSms : WorkerControl<Sms.Source, Sms>
                {
                    protected override int Time => Worker.Center.Setting.RunWorkerSms_Time;

                    protected override int GetTotalMaxFail(CompanySettingInWorker setting) => 1; // setting.ConfigByCompany.Sms_TotalMaxFail;
                    protected override SendResult Send(Sms item, CompanySettingInWorker setting)
                    {
                        return SendResult.Ok;
                    }
                }
            }
        }
    }
}