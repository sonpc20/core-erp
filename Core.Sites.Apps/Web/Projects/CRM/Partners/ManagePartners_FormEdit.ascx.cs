using Core.Business.Entities;
using Core.Business.Entities.Acc;
using Core.Business.Entities.CRM;
using Core.Business.Identitier;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Types;
using Core.Web.WebBase;
using System.Collections.Generic;
namespace Core.Sites.Apps.Web.Projects.CRM.Partners
{
    [Js("/Web/Projects/CRM/Partners/ManagePartners_FormEdit.js")]
    public partial class ManagePartners_FormEdit : FormEditBase<Partner, ManagePartners_FormEdit.DataSave, StwId>
    {
        protected override void OnInit() => Entity.PartnerId.GetDetails(GetDefaultPartnerUsers).Set("PartnerUser", true);

        private List<PartnerUser.Item> GetDefaultPartnerUsers()
        {
            User user = null;
            var byUserId = this.Query<int>("ByUserId");
            if (byUserId > 0 && byUserId != PortalContext.CurrentUser.User.UserId) user = Get<User>(byUserId);

            return new List<PartnerUser.Item>
            {
                new PartnerUser.Item
                {
                    UserId       = user == null ? PortalContext.CurrentUser.User.UserId       : user.UserId,
                    UserName     = user == null ? PortalContext.CurrentUser.User.UserName     : user.UserName,
                    FullName     = user == null ? PortalContext.CurrentUser.User.FullName     : user.FullName,
                    EmployeeCode = user == null ? PortalContext.CurrentUser.User.EmployeeCode : user.EmployeeCode,
                }
            };
        }

        public bool             NeedIncerment { get; set; } = true;
        protected override bool UseTransactionInSave => true;
        protected override void OnBeforeSave(DataSave data)
        {
            if (Config.OfCompany.AccountInfo.AccountId_131 == 0) throw new Error("Vui lòng cấu hình tài khoản 131 công nợ phải thu của đối tác");
            if (Config.OfCompany.AccountInfo.AccountId_331 == 0) throw new Error("Vui lòng cấu hình tài khoản 331 công nợ phải trả của đối tác");

                                                 data.Entity.ThrowIfExists(p => p.PartnerId, p => p.PartnerCode, p => p.CompanyId);
            if (data.Entity.TaxCode.IsNotNull()) data.Entity.ThrowIfExists(p => p.PartnerId, p => p.TaxCode    , p => p.CompanyId);
            if (data.Entity.Phone  .IsNotNull()) data.Entity.ThrowIfExists(p => p.PartnerId, p => p.Phone      , p => p.CompanyId);

            if (!data.Entity.PartnerId.IsEmpty)
            {
                data.Account_131 = new Account.QueryByObjectV7 { ObjectType = ObjectType.Customer, ObjectIdV7 = data.Entity.PartnerId, Service = data.Service }.GetFirst();
                data.Account_331 = new Account.QueryByObjectV7 { ObjectType = ObjectType.Supplier, ObjectIdV7 = data.Entity.PartnerId, Service = data.Service }.GetFirst();
            }

            if (data.Account_131 == null) data.Account_131 = new Account { };
            if (data.Account_331 == null) data.Account_331 = new Account { };

            var parent_131 = Get<Account>(Config.OfCompany.AccountInfo.AccountId_131, true, data.Service);
            var parent_331 = Get<Account>(Config.OfCompany.AccountInfo.AccountId_331, true, data.Service);

            #region Account_131
            FillAccount(data, data.Account_131);
            data.Account_131.Alias           = data.Account_131.Code = $"{parent_131.Code} - {data.Entity.PartnerCode}";
            data.Account_131.ParentAccountId = parent_131.AccountId;
            data.Account_131.ObjectType      = ObjectType.Customer;
            data.Account_131.Inverse         = parent_131.Inverse;
            #endregion

            #region Account_331
            FillAccount(data, data.Account_331);            
            data.Account_331.Alias           = data.Account_331.Code = $"{parent_331.Code} - {data.Entity.PartnerCode}";
            data.Account_331.ParentAccountId = parent_331.AccountId;
            data.Account_331.ObjectType      = ObjectType.Supplier;
            data.Account_331.Inverse         = parent_331.Inverse;
            #endregion

            data.PartnerUsers = data.Entity.SplitItems<StwId, int, PartnerUser.Item>("PartnerUser", service: data.Service);

            if (data.Entity.PartnerId.IsEmpty && NeedIncerment) ObjectType.Partner.Incerment(data.Entity.CompanyId, data.Service);
        }
        private void FillAccount(DataSave data, Account account)
        {
            account.CompanyId       = data.Entity.CompanyId;
            account.Name            = data.Entity.Name;
            account.Description     = data.Entity.Description;
            account.CreatedByUserId = data.Entity.CreatedByUserId;
            account.CreatedDate     = data.Entity.CreatedDate;
            account.UpdatedByUserId = data.Entity.UpdatedByUserId;
            account.UpdatedDate     = data.Entity.UpdatedDate;
            account.ObjectIdV7      = data.Entity.PartnerId;
            account.MarkLastLevel   = true;
        }
        protected override void OnAfterSave(DataSave data)
        {
            data.Account_131.ObjectIdV7 = data.Entity.PartnerId;
            data.Account_331.ObjectIdV7 = data.Entity.PartnerId;

            data.Account_131.InService(data.Service).Upsert();
            data.Account_331.InService(data.Service).Upsert();

            new Account { AccountId = data.Account_131.ParentAccountId }.Set(f => f.MarkLastLevel, false).Update(data.Service);
            new Account { AccountId = data.Account_331.ParentAccountId }.Set(f => f.MarkLastLevel, false).Update(data.Service);

            data.PartnerUsers.Save<PartnerUser.Item, StwId, int>(data.Entity.PartnerId, data.Service, data.LogEntities);
        }

        //protected override void WhenSaveAndContinue(DataSave data) => data.PartnerUsers.Upserts.Set("PartnerUser");
        //protected override void WhenSaveAndNew     (DataSave data) => GetDefaultPartnerUsers().Set("PartnerUser");

        public class DataSave : DataSaveBase
        {
            public Account                         Account_131  { set; get; }
            public Account                         Account_331  { set; get; }
            public ModelListSave<PartnerUser.Item> PartnerUsers { set; get; }
        }
    }
}