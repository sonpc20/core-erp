using Core.Business.Entities;
using Core.Business.Entities.Acc;
using Core.Business.Entities.CRM;
using Core.Extensions;
using Core.Sites.Libraries.Utilities.Sites;
using Core.Types;

namespace Core.Sites.Apps.Web.Projects.CRM.Partners
{
    [Js("/Web/Projects/CRM/Partners/ManagePartners.js")]
    [ManageModulePers(Add = Per.P_201, Edit = Per.P_202, Delete = Per.P_203)]
    public partial class ManagePartners : GridModuleBase<Partner, Partner.Query, StwId, ManagePartners.DataDelete>
    {
        [SetData] public string TitleIsCustomer { set; get; } = "Khách hàng".Translate();
        [SetData] public string TitleIsSupplier { set; get; } = "Nhà cung cấp".Translate();

        public class DataDelete : DataDeleteBase
        {
            public Account Account_131 { set; get; }
            public Account Account_331 { set; get; }
        }

        protected override void ValidateDelete(DataDelete data)
        {
            data.Account_131 = new Account.QueryByObjectV7 { ObjectType = ObjectType.Customer, ObjectIdV7 = data.Entity.PartnerId, Service = data.Service }.GetFirst();
            data.Account_131.InService(data.Service).ThrownIfUsedWhenDelete();

            data.Account_331 = new Account.QueryByObjectV7 { ObjectType = ObjectType.Supplier, ObjectIdV7 = data.Entity.PartnerId, Service = data.Service }.GetFirst();
            data.Account_331.InService(data.Service).ThrownIfUsedWhenDelete();
        }

        protected override void AfterDelete(DataDelete data)
        {
            data.Account_131.InService(data.Service).Delete();
            data.Account_331.InService(data.Service).Delete();
            new PartnerUser.QueryDelete { CompanyId = data.Entity.CompanyId, PartnerId = data.Entity.PartnerId }.Delele(data.Service);
        }
    }
}