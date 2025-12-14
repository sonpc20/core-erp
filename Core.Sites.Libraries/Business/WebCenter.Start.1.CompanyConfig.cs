using Core.Business.Entities;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Forms;
using Core.Sites.Libraries.Business.CompanyCenter;
using Core.Sites.Libraries.Helpers;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
namespace Core.Sites.Libraries.Business
{
    [PlayInfo(TypePlay = typeof(CompanyConfigPlay), Stt = 0)]
    public partial class WebCenter
    {
        public CompanyConfigPlay Companies { set; get; }

        public class CompanyConfigPlay : Play
        {
            public ConcurrentDictionary<int, CompanySettingInWorker> Settings { private set; get; } = new ConcurrentDictionary<int, CompanySettingInWorker> { };
            public override void Start()
            {
                new Company.Query { }.Cast().ForEach(c => 
                {
                    var cs = new CompanySettingInWorker
                    {
                        Company = c,
                        GetPers = () => CompanyHelper.GetListPermissionOfCompany(c.CompanyId)
                    };
                    Settings[c.CompanyId] = cs;
                });

                //CompanyConfig .Get().SJoin(Settings, c => c.CompanyId, s  => s.Key,  (c, s)  => s.Value.ConfigByAdmin    = c);
                Company.Config.Get().SJoin(Settings, c => c.CompanyId, cs => cs.Key, (c, cs) => 
                {
                    cs.Value.ConfigByCompany = c;
                    cs.Value.Start();
                });

                Center.Companies = this;
            }

            public void ReloadCompanyInfo        (int companyId) => OnCompany(companyId, cs => cs.Company = null);
            public void ReloadConfigByCompany    (int companyId) => OnCompany(companyId, cs => 
            {
                cs.OldConfigByCompany = cs.ConfigByCompany;
                cs.ConfigByCompany    = null;
            }, cs => cs.Reload());

            //public void ReloadConfigByAdmin      (int companyId) => OnCompany(companyId, cs => cs.ConfigByAdmin = null);
            public void ReloadPermisionsOfCompany(int companyId) => OnCompany(companyId, cs => cs.ResetPers());

            public void ReloadPermissionOfUser(int companyId, int userId) => OnUser(companyId, userId, user => user.Pers = null);
            public void ReloadUser            (int companyId, int userId) => OnUser(companyId, userId, user => user.Data = null);

            private void OnUser(int companyId, int userId, Action<CompanySetting.UserInfo> acctionBeforeReset, Action<CompanySetting.UserInfo> acctionAfterReset = null) => OnCompany(companyId, null, cs =>
            {
                var user = cs.Users.GetOrNew(userId);
                acctionBeforeReset?.Invoke(user);

                if (user.Data == null) (user.Data = new User.ForServer { UserId = userId }).GetByKey();
                if (user.Pers == null) user.Pers = UserPermission.Inst.GetPermissionOfUser2(userId);

                acctionAfterReset?.Invoke(user);
            });
            public  void OnUseUser(int companyId, int userId, Action<CompanySetting.UserInfo> acctionAfterReset) => OnUser(companyId, userId, null, acctionAfterReset);

            private void OnCompany(int companyId, Action<CompanySettingInWorker> actionBeforeReset, Action<CompanySettingInWorker> actionAfterReset = null)
            {
                bool newCompany = false;
                var companySetting = Settings.GetOrNew(companyId, cs => newCompany = true);
                actionBeforeReset?.Invoke(companySetting);                

                if (companySetting.Company         == null) companySetting.Company         = Company.Get(companyId);
                if (companySetting.ConfigByCompany == null) companySetting.ConfigByCompany = Company.Config.Inst.GetByCompanyId(companyId);
                //if (companySetting.ConfigByAdmin   == null) companySetting.ConfigByAdmin   = CompanyConfig.Inst.GetByCompanyId(companyId);
                if (companySetting.Users           == null)
                {
                    var users = new User.ForServer.DataSource { CompanyId = companyId }.GetList();
                    companySetting.Users = users.ToDictionary(u => u.UserId, u => { return new CompanySetting.UserInfo { Data = u, Pers = UserPermission.ConvertToListPermission(u.PermissionIds) }; });
                }

                actionAfterReset?.Invoke(companySetting);

                if (newCompany) companySetting.Start();
            }
            public void  OnUseCompany(int companyId, Action<CompanySettingInWorker> actionAfterReset) => OnCompany(companyId, null, actionAfterReset);

            /// <summary>
            /// Phương thức tạo cảnh báo cho người dùng khi mà thông báo này có thể chỉ định người dùng hoặc gửi tới những người có tập quyền
            /// </summary>
            /// <param name="companyId">Công ty chứa các userIds cần gửi</param>
            /// <param name="userIds">Các user sẽ được nhận thông báo</param>
            /// <param name="permissions">Mở rộng thêm các user có quyền này thì được nhận thông báo</param>
            /// <param name="title">Tiêu đề thông báo</param>
            /// <param name="content">Nội dung thông báo, được gói vào trong Json</param>
            private void SendNotification(int companyId, List<int> userIds, bool coverAllPermission, List<int> permissions, string title, Notification.Json content, string typeOfEmail, bool sendFireBase)
            {
                OnUseCompany(companyId, cs =>
                {
                    if (permissions.Count > 0)
                        userIds.AddRange(cs.Users.Where(u => u.Value.HasPers(coverAllPermission, permissions.ToArray())).Select(u => u.Key));
                    NotificationHelper.Send(companyId, userIds, notification =>
                    {
                        notification.Name         = title;
                        notification.ContentJson  = content;
                        notification.TypeEmail    = typeOfEmail;
                        notification.SendFireBase = sendFireBase;
                    });
                });
            }
            public void  SendNotification(int companyId, string title, Action<INotifyHelper> action)
            {
                var notifyHelper = new NotifyHelper { }; action(notifyHelper);
                SendNotification(companyId, notifyHelper.UserIds, notifyHelper.CoverPers, notifyHelper.Pers, title, notifyHelper.Content, notifyHelper.TypeOfEmail, notifyHelper.SendFireBase);
            }
            public void  OnUserHasPers(int companyId, List<int> permissions, bool coverAllPermission, Action<List<CompanySetting.UserInfo>> action)
            {
                OnUseCompany(companyId, cs => 
                {
                    var users = cs.Users.Where(u => u.Value.HasPers(coverAllPermission, permissions.ToArray())).Select(u => u.Value).ToList();
                    action?.Invoke(users);
                });
            }
        }
    }
}