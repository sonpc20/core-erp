using Core.Business;
using Core.Business.Entities;
using Core.Business.Entities.Workers;
using Core.Business.Enums;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Sites.Libraries.Business.CompanyCenter;
using System;
using System.Collections.Generic;

namespace Core.Sites.Libraries.Business
{
    public partial class WebCenter
    {
        public partial class Worker
        {
            public partial class CreateLog : WorkerOneSecond.With<                
                CreateLog.CreateLogDate,
                CreateLog.CreateLogMonth>
            {

            }

            public abstract class CreateLogMonth<TLogMonth, TLogMonthCompany> : WorkerControl
                where TLogMonth : LogMonth<TLogMonth>, new()
                where TLogMonthCompany : LogMonthCompany<TLogMonthCompany>, new()
            {
                protected abstract int DayWork { get; }
                protected abstract bool ForNext { get; }

                private TLogMonth      LastLog { set; get; } // Lưu lại Log lần cuối cùng
                protected sealed override void Work()
                {
                    // Chưa đến ngày thực hiện thì không chạy worker
                    if (DateTime.Today.Day != DayWork) return;

                    if (LastLog == null)
                        LastLog = new LogMonth<TLogMonth>.QueryLastestLog { }.GetFirst();

                    // Nếu như tháng tiếp theo mà lớn hơn Log tạo tháng lần cuối cùng => tạo log mới
                    var nextMonth = DateTime.Today.AddMonths(ForNext ? 1 : 0);
                    if (LastLog == null || nextMonth.Month + nextMonth.Year * 12 > LastLog.Month + LastLog.Year * 12)
                    {
                        TLogMonth newLog = null;
                        ShTransaction.Do<MainDb.Service>(service =>
                        {
                            newLog = new TLogMonth { Month = nextMonth.Month, Year = nextMonth.Year, CreatedDate = Stw.DateNow };
                            newLog.InService(service).Insert();
                            Worker.Center.Companies.Settings.ForEach(setting => new TLogMonthCompany { Month = nextMonth.Month, Year = nextMonth.Year, CompanyId = setting.Key }.InService(service).Insert());
                        });

                        LastLog = newLog;
                    }
                }
            }
            public abstract class JobByLogMonth<TLogMonthCompany> : JobByCompany<TLogMonthCompany>
                where TLogMonthCompany : LogMonthCompany<TLogMonthCompany>, new()
            {
                protected sealed override List<TLogMonthCompany> GetData() => new LogMonthCompany<TLogMonthCompany>.Query { States = new List<WorkState> { WorkState.Waiting, WorkState.Error }, FieldState = FieldState }.GetList();

                protected virtual string FieldState => nameof(LogMonthCompany<TLogMonthCompany>.State);
                protected virtual string FieldError => nameof(LogMonthCompany<TLogMonthCompany>.Error);

                protected sealed override void Process(TLogMonthCompany item, CompanySettingInWorker setting)
                {
                    item.SetValueToProperty(FieldState, WorkState.Doing);
                    item.Update(FieldState);

                    try
                    {
                        WorkJob(item, setting);

                        item.SetValueToProperty(FieldState, WorkState.Done);
                        item.SetValueToProperty(FieldError, string.Empty);
                        item.Update(FieldState, FieldError);
                    }
                    catch (Exception ex)
                    {
                        item.SetValueToProperty(FieldState, WorkState.Error);
                        item.SetValueToProperty(FieldError, ex.GetMessage(1900));
                        item.Update(FieldState, FieldError);
                    }
                }
                protected abstract void WorkJob(TLogMonthCompany item, CompanySettingInWorker setting);
            }
            public abstract class CreateLogDate<TLogDate, TLogDateCompany> : WorkerControl
                where TLogDate        : LogDate<TLogDate>,               new()
                where TLogDateCompany : LogDateCompany<TLogDateCompany>, new()
            {
                private TLogDate LastLog { set; get; } // Lưu lại Log lần cuối cùng

                protected sealed override void Work()
                {
                    if (Stw.DateNow.Hour <= 1) return; // Nếu như chưa qua 1h sáng thì chưa tính

                    if (LastLog == null)
                        LastLog = new LogDate<TLogDate>.QueryLastestLog { }.GetFirst();

                    //var previousDate = DateTime.Today.AddDays(-1);
                    var previousDate = DateTime.Today;
                    if (LastLog == null || previousDate != LastLog.Date)
                    {
                        TLogDate newLog = null;

                        ShTransaction.Do<MainDb.Service>(service =>
                        {
                            newLog = new TLogDate { Date = previousDate, CreatedDate = Stw.DateNow };
                            newLog.InService(service).Insert();
                            Worker.Center.Companies.Settings.ForEach(setting => new TLogDateCompany { CompanyId = setting.Key, Date = previousDate }.InService(service).Insert());
                            OnWork(service);
                        });

                        LastLog = newLog;
                    }
                }
                protected virtual void OnWork(MainDb.Service service) { }
            }

            public abstract class JobByWorkerItem<TWorkerItem> : JobByCompany<TWorkerItem> where TWorkerItem : WorkerItem<TWorkerItem>, new()
            {
                protected override List<TWorkerItem> GetData() => new WorkerItem<TWorkerItem>.Query { States = new List<WorkState> { WorkState.Waiting, WorkState.Error }, FieldState = FieldState }.GetList();

                protected virtual string FieldState => nameof(WorkerItem<TWorkerItem>.State);
                protected virtual string FieldError => nameof(WorkerItem<TWorkerItem>.Error);

                protected virtual bool UseTransaction => true;

                protected sealed override void Process(TWorkerItem item, CompanySettingInWorker setting)
                {
                    item.SetValueToProperty(FieldState, WorkState.Doing);
                    item.Update(FieldState);

                    try
                    {
                        IDataBaseService service = null;
                        if (UseTransaction) service = item.GetDataBaseService();

                        bool isOkSave = true;
                        try
                        {
                            service?.BeginTransaction();

                            var updater = item.Fields(FieldState, FieldError);

                            WorkJob(updater, item, setting, service);

                            item.SetValueToProperty(FieldState, WorkState.Done);
                            item.SetValueToProperty(FieldError, string.Empty);

                            updater.Update(service);
                        }
                        catch (Exception ex)
                        {
                            isOkSave = false;
                            throw ex;
                        }
                        finally
                        {
                            service?.Commit(isOkSave);
                        }
                    }
                    catch (Exception ex)
                    {
                        item.SetValueToProperty(FieldState, WorkState.Error);
                        item.SetValueToProperty(FieldError, ex.InnerException == null ? ex.GetMessage(1900) : ex.InnerException.GetMessage(1900));
                        item.Update(FieldState, FieldError);
                    }
                }

                protected abstract void WorkJob(IModelUpdate<TWorkerItem> updater, TWorkerItem item, CompanySettingInWorker setting, IDataBaseService service);
            }
        }
    }
}