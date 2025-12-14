using Core.Business.Entities;
using Core.Business.Entities.Send;
using Core.Business.Entities.Send.Enum;
using Core.Extensions;
using Core.Sites.Libraries.Business.CompanyCenter;
using System;
using System.Linq;
namespace Core.Sites.Libraries.Business
{
    public partial class WebCenter
    {
        public partial class SettingVariables
        {
            public int RunWorkerFireBase_Time { set; get; }
        }

        public partial class Worker
        {
            public partial class Send
            {
                public class WorkerFireBase : WorkerControl<FireBase.Source, FireBase>
                {
                    protected override int Time => Worker.Center.Setting.RunWorkerFireBase_Time;

                    protected override int GetTotalMaxFail(CompanySettingInWorker setting) => 1; // setting.ConfigByCompany.FireBase_TotalMaxFail;

                    protected override SendResult Send(FireBase item, CompanySettingInWorker setting)
                    {
                        var json = item.Body.JsonToObject<Notification.Json>();
                        if (json == null) return SendResult.Ok;                        

                        var data = json.Data.ToDictionary(t => t.Key, t => Convert.ToString(t.Value));
                        data["ScreenCode"] = json.Module;

                        var result = Worker.Center.FireBase.Sender.Send(item.TokenFireBase, item.Title, json.Body, data);
                        if (result.Exception != null) item.Exception = result.Exception.Message;
                        return result.Ok ? SendResult.Ok : SendResult.Fail;
                    }
                }
            }
        }
    }
}
