using Core.Business;
using Core.Business.Entities;
using Core.Business.Entities.Workers;
using Core.Business.Enums;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Forms;
using Core.Sites.Libraries.Business.CompanyCenter;
using Core.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Core.Sites.Libraries.Business
{
    public partial class WebCenter : Center<WebCenter.Worker, WebCenter>
    {
        public bool RunFromWeb { get; set; } = true;

        public abstract partial class Worker : CenterThread<WebCenter> 
        {
            public abstract class WorkerControl : WorkerOneSecond.Control
            {
                public override bool Condition => (!Worker.Center.RunFromWeb || Worker.Center.GlobalConfig.RunWorkerInWeb == YesNo.Yes) && base.Condition;
            }

            /// <summary>
            /// Job này bước đầu sẽ lấy toàn bộ Data của toàn bộ DataBase
            /// Xong sau đó Group data lấy được theo Công ty
            /// Từ đó theo mỗi group của Công ty sẽ được xử lý với cấu hình của Công ty đó
            /// 
            /// Job này thường được dùng khi Job xử lý trên một data phát sinh toàn hệ thống nhưng dữ liệu ko lớn
            /// Ví dụ lấy ra danh sách các tin nhắn cần gửi => lấy tất của cả hệ thống => rùi gửi theo từng Công ty
            /// </summary>
            /// <typeparam name="TEntity"></typeparam>
            public abstract class JobGroupByCompany<TEntity> : WorkerControl where TEntity: ICompanyValidate
            {
                protected abstract List<TEntity> GetData();
                protected abstract void Process(IEnumerable<TEntity> data, CompanySettingInWorker setting);
                sealed protected override void Work()
                {
                    var data = GetData();
                    if (data.Count == 0) return;

                    BeforeRunWork();
                    data.GroupBy(item => item.CompanyId).SJoin(Worker.Center.Companies.Settings, g => g.Key, cs => cs.Key, (g, cs) => Process(g, cs.Value));
                    AfterRunWorker();
                }

                protected virtual void BeforeRunWork()  { }
                protected virtual void AfterRunWorker() { }
            }
            /// <summary>
            /// Tương tự như JobGroupByCompany
            /// Nhưng sẽ xử lý từng bản ghi + setting của Công ty đi kèm
            /// </summary>
            /// <typeparam name="TEntity"></typeparam>
            public abstract class JobByCompany<TEntity> : WorkerControl where TEntity : ICompanyValidate
            {
                protected abstract List<TEntity> GetData();
                protected abstract void Process(TEntity item, CompanySettingInWorker setting);
                sealed protected override void Work() => GetData().SJoin(Worker.Center.Companies.Settings, item => item.CompanyId, cs => cs.Key, (item, cs) => Process(item, cs.Value));
            }
            /// <summary>
            /// Job này bước đầu sẽ lấy data theo từng Công ty. Chứ không lấy toàn bộ như JobGroupByCompany
            /// Xong sau đó sẽ xử lý theo từng data lấy theo Công ty + setting của Công ty đi kèm
            /// 
            /// Thường xử lý với dữ liệu lớn của từng Công ty hoặc dữ liệu bắt buộc phải lấy theo Công ty chứ ko lấy tất cả hệ thống được. 
            /// Sẽ lấy lần lượt data theo Công ty để xử lý.
            /// Ví dụ gửi email cảnh báo công nợ => từng Công ty lấy dữ liệu ra => rùi xử lý + setting
            /// </summary>
            /// <typeparam name="TEntity"></typeparam>
            public abstract class JobGroupByGetCompany<TEntity> : WorkerControl where TEntity : ICompanyValidate
            {
                protected abstract List<TEntity> GetData(int companyId);
                protected abstract void Process(List<TEntity> data, CompanySettingInWorker setting);
                sealed protected override void Work() => Worker.Center.Companies.Settings.ForEach(cs => Process(GetData(cs.Key), cs.Value));
            }
            public abstract class JobByGetCompany<TEntity> : WorkerControl where TEntity : ICompanyValidate
            {
                protected abstract List<TEntity> GetData(int companyId);
                protected abstract void Process(TEntity item, CompanySettingInWorker setting);
                sealed protected override void Work() => Worker.Center.Companies.Settings.ForEach(cs => GetData(cs.Key).ForEach(item => Process(item, cs.Value)));
            }
            public abstract class JobByConfig : WorkerControl
            {
                protected abstract void Process(CompanySettingInWorker setting);
                sealed protected override void Work() => Worker.Center.Companies.Settings.ForEach(cs => Process(cs.Value));
            }

            public abstract class JobTrigger<TContext, TTrigger, TBarrel> : JobByCompany<TTrigger> 
                where TTrigger : Trigger<TTrigger>, new() 
                where TContext : FireTrigger.Context<TTrigger>, new()
                where TBarrel  : FireTrigger.Barrel<TContext, TTrigger>, new()
            {
                sealed protected override List<TTrigger> GetData() => new Trigger<TTrigger>.Query { States = new List<WorkState> { WorkState.Waiting, WorkState.Error } }.GetList();
                sealed protected override void Process(TTrigger item, CompanySettingInWorker setting)
                {
                    try
                    {
                        ShTransaction.Do<MainDb.Service>(service =>
                        {
                            item.Set(f => f.State, WorkState.Doing).Update(service);
                            Process(item, setting, service);
                            item.Set(f => f.State, WorkState.Done).Update(service);
                        });
                    }
                    catch (Exception ex)
                    {
                        item.Set(f => f.State, WorkState.Error).Set(f => f.Error, ex.GetMessage(980)).Update();
                    }
                }
                protected void Process(TTrigger item, CompanySettingInWorker setting, IDataBaseService service)
                {
                    using (var context = new TContext { ET = item, Service = service, Setting = setting})
                    {
                        context.Init();
                        Singleton<TBarrel>.Inst.Processes.Where(p => p.CanRun(context)).ForEach(p => p.Work(context, service));
                    }
                }
            }
        }
        public SettingVariables Setting { set; get; } = new SettingVariables();
        public void OnChangeSetting(PropertyInfo pi)
        {
            switch(pi.Name)
            {
                case nameof(SettingVariables.WebHubApi)            : ApiWebHub?.Reload(); break;
                case nameof(SettingVariables.FireBaseCredentiaJson): FireBase?.Reload();  break;
            }
        }
        public partial class SettingVariables { }
    }

    #region Cấu hình cho WebCenter
    public static class IWorkerSettingExtension
    {
        public static void CopyTo(this WebCenter.SettingVariables from, WebCenter.SettingVariables to, Action<PropertyInfo> actionChanged) => typeof(WebCenter.SettingVariables).GetProperties().ForEach(p => 
        {
            var oldValue = p.GetValue(to);
            var newValue = p.GetValue(from);

            p.SetValue(to, newValue);
            if (!Equals(oldValue, newValue)) actionChanged(p);
        });
    }
    #endregion
}