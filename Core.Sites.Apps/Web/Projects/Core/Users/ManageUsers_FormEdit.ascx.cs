using Core.Business;
using Core.Business.Entities;
using Core.Business.Entities.Admin;
using Core.Business.Entities.Send;
using Core.Business.Services.Templates;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Helpers;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Web.WebBase;

namespace Core.Sites.Apps.Web.Projects.Core.Users
{
    public partial class ManageUsers_FormEdit : FormEdit<User, ManageUsers_FormEdit.DataSave>
    {
        protected string GetSubDomain() => Company.GetSubDomain(Entity.CompanyId);

        public class DataSave : DataSaveBase
        {
            public Company.Config.Item ConfigOfCompany    { set; get; }
            public string              SubdomainOfCompany { set; get; }
            public Email               WelcomeMail        { set; get; }
            public bool                Created            { set; get; }
        }

        public static void CanEditUser(User t)
        {
            var can = UserHelper.CanEditUserId(t.UserId, t);
            if (!can.T1) throw new Error(can.T2);
        }
        protected override void OnBeforeSave(DataSave data)
        {
            if (data.Old == null && (Entity.UserName.ToLower() == Const.Admin || Entity.UserName.ToLower() == Const.SuperAdmin)) throw new ErrorMessageException(Const.MS33, Entity.UserName);
            if (Entity.Password.IsNotNull() && WeakPassword.New.InService(data.Service).Exists(wp => wp.Password == Entity.Password)) throw new ErrorMessageException(Const.MS70, Entity.Password);

            if (Entity.IsCompanyHasUserAdmin(Entity.UserId, Entity.CompanyId) && Entity.IsAdmin) throw new ErrorMessageException(Const.CompanyExistedAdmin);
            Entity.ThrowIfExists(u => u.UserId, u => u.Email, u => u.CompanyId);

            if (Entity.CreatedBy == 0) Entity.CreatedBy   = PortalContext.CurrentUser.User.UserId;
                                       Entity.CreatedDate = data.Old == null ? Stw.DateNow : data.Old.CreatedDate;

            if (Entity.IsLock && (data.Old == null || data.Old.IsLock != Entity.IsLock))
            {
                Entity.LockedBy = PortalContext.CurrentUser.User.UserId;
            }
            else if (data.Old != null && Entity.IsLock && data.Old.IsLock)
            {
                Entity.LockedBy = data.Old.LockedBy;
                Entity.IsLock   = data.Old.IsLock;
            }
            
            data.ConfigOfCompany    = new Company.Config { }.InService(data.Service).GetByCompanyId(Entity.CompanyId);
            var company             = new Company { CompanyId = Entity.CompanyId }.InService(data.Service).GetOneByKey();
            data.SubdomainOfCompany = company.SubDomain;

            if ((Entity.UserId == 0 || !Entity.IsLock) && Entity.IsUser)
            {
                if (company.MaxUser > 0)
                {
                    var totalUser = Entity.GetTotalUserByCompany(Entity.CompanyId);
                    if (Entity.UserId == 0 && totalUser >= company.MaxUser) throw new ErrorMessageException(Const.M92);
                    if (Entity.UserId != 0 && totalUser >  company.MaxUser) throw new ErrorMessageException(Const.M92);
                }
            }

            Entity.ResetDate     = data.Old?.ResetDate;
            Entity.UserNameCount = data.Old?.UserNameCount;

            var newPassEncryt   = Entity.Password.IsNull() ? string.Empty : Entity.Password.EncryptPassword();
            var passwordChanged = !newPassEncryt.IsNull() && data.Old != null && data.Old.Password != newPassEncryt;

            data.Created        = passwordChanged && Entity.Email.IsValidEmail();

            if (data.Created && Entity.UserName.IsNotNull() && data.ConfigOfCompany.EmailWelcome.Subject.IsNotNull() && data.ConfigOfCompany.EmailWelcome.Body.IsNotNull())
            {
                var emailData = new UserEmailPassword
                {
                    FullName = Entity.FullName,
                    UserName = $"{Entity.UserName}@{data.SubdomainOfCompany}",
                    Password = Entity.Password,
                    LoginUrl = PortalContext.DomainFull
                };
                data.WelcomeMail = new Email
                {
                    CreatedDate = Stw.DateNow,
                    ToEmail     = Entity.Email,
                    Subject     = data.ConfigOfCompany.EmailWelcome.Subject,
                    Body        = data.ConfigOfCompany.EmailWelcome.Body,
                    CompanyId   = Entity.CompanyId
                };                
                data.WelcomeMail.Format(emailData);
            }

            if (Entity.Password.IsNotNull()) Entity.Password        = newPassEncryt;
            else if (data.Old != null)       Entity.Password        = data.Old.Password;
                                             Entity.ParentAccountId = data.ConfigOfCompany.AccountInfo.AccountIdForEmployee;
        }
        protected override void OnAfterSave(DataSave data)
        {
            if (data.Created) data.WelcomeMail?.InService(data.Service).Insert();
        }
        protected override bool UseTransactionInSave => true;
    }
}