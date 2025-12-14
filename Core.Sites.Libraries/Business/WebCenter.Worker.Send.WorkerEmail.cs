using Core.Business.Entities;
using Core.Business.Entities.Send;
using Core.Business.Entities.Send.Enum;
using Core.Sites.Libraries.Business.CompanyCenter;
using System;

namespace Core.Sites.Libraries.Business
{
    public partial class WebCenter
    {
        public partial class SettingVariables
        {
            public int RunWorkerEmail_Time { set; get; }
        }

        public partial class Worker
        {
            public partial class Send
            {
                public class WorkerEmail : WorkerControl<Email.Source, Email>
                {
                    protected override int Time => Worker.Center.Setting.RunWorkerEmail_Time;

                    protected override int GetTotalMaxFail(CompanySettingInWorker setting) => 1;//setting.ConfigByCompany.Email_TotalMaxFail;
                    protected override SendResult Send(Email item, CompanySettingInWorker setting)
                    {
                        var emailProvider = setting.ConfigByCompany.EmailProvider.GetEmailProvider(setting.ConfigByCompany);
                        if (emailProvider == null)
                        {
                            item.Exception = "Không tìm thấy công cụ gửi email. Vui lòng cấu hình trong Quản trị/Cấu hình hệ thống";
                            return SendResult.Fail;
                        }

                        try
                        {
                            emailProvider.Body = item.Body;
                            emailProvider.Subject = item.Subject;
                            emailProvider.ToEmail(item.ToEmail);
                            var result = emailProvider.Send(Worker.Center.Setting.Run_ST_ERP_Domain_Web_Internal, ex => item.Exception = ex.Message);
                            return result ? SendResult.Ok : SendResult.Fail;
                        }
                        catch(Exception ex)
                        {
                            item.Exception = ex.Message;
                            return SendResult.Fail;
                        }
                    }
                }
            }
        }
    }
}