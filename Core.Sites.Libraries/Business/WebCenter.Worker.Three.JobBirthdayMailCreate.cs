using Core.Business.Entities;
using Core.Business.Entities.Workers;
using Core.DataBase.ADOProvider;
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
            public int Run_JobBirthdayMailCreate_Time { get; set; }
        }

        public partial class Worker
        {
            public partial class Three
            {
                public class JobBirthdayMailCreate : JobByWorkerItem<LogDateCompany>
                {
                    protected override int Time => Worker.Center.Setting.Run_JobBirthdayMailCreate_Time;

                    protected override string FieldState => nameof(LogDateCompany.PartnerBirthday_State);
                    protected override string FieldError => nameof(LogDateCompany.PartnerBirthday_Error);

                    protected override void WorkJob(IModelUpdate<LogDateCompany> updater, LogDateCompany item, CompanySettingInWorker setting, IDataBaseService service)
                    {
                        // Lấy danh sách khách hàng, liên hệ và nhân viên có ngày sinh nhật hôm nay
                        var employees = new User.ForBirthday.Query           { CompanyId = item.CompanyId, Birthday = DateTime.Today, Service = service }.Cast().OfType<IForBirthday>();

                        var data = employees;

                        var center = new SendBirthdayCenter { Item = item, Setting = setting };
 
                        center.Service = service;
                        data.ForEach(pc => { center.Info = pc; center.Send(); });
                    }
                }
            }
        }
    }
}