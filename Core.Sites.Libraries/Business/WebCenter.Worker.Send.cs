using Core.Business.Entities;
using Core.Business.Entities.Send;
using Core.Business.Entities.Send.Enum;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Sites.Libraries.Business.CompanyCenter;
using Core.Utility;
using System.Collections.Generic;
using System.Linq;
namespace Core.Sites.Libraries.Business
{
    public partial class WebCenter
    {
        public partial class Worker
        {
            public partial class Send : WorkerOneSecond.With<Send.WorkerEmail, Send.WorkerFireBase, Send.SendNotification>
            {
                public abstract class WorkerControl<TSource, TSend> : JobGroupByCompany<TSend> where TSource : ISourceSend<TSend>, new() where TSend : ISendCmd, IModel<int>
                {
                    protected override List<TSend> GetData() => Singleton<TSource>.Inst.GetData();
                    protected override void Process(IEnumerable<TSend> data, CompanySettingInWorker setting)
                    {
                        data.GroupBy(item => $"{item.ObjectId}.{item.ObjectType}").ForEach(g =>
                        {
                            g.ForEach(item =>
                            {
                                var sr = Send(item, setting);

                                switch (sr)
                                {
                                    case SendResult.Ok: item.SendOk = true; item.Exception = string.Empty; break;
                                    case SendResult.Fail:
                                        item.TotalFail++;
                                        item.Cancel = item.TotalFail > GetTotalMaxFail(setting);
                                        break;
                                    case SendResult.Cancel: item.Cancel = true; break;
                                }

                                item.TotalSend++;
                                item.DateSend = Stw.DateNow;
                                
                                item.SaveResult();
                                item.ObjectType.OnCallbackProvider(callback => callback.DoCallback(item.Key, item, sr, setting));
                            });
                        });
                    }

                    protected abstract int GetTotalMaxFail(CompanySettingInWorker setting);
                    protected abstract SendResult Send(TSend item, CompanySettingInWorker setting);
                }
            }
        }
    }
}