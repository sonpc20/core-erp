using Core.Attributes.Validators;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;

namespace Core.Business.Entities.CRM
{
    [Table]
    public class PartnerGroup : MainDb.EntityFull<PartnerGroup>, IModel<int>, IEntityForLogShowName
    {
        #region Properties
        [FieldIdentity, DataValueField0]                                                                       public int    PartnerGroupId   { set; get; }
        [FieldSearch("Tên nhóm"), DataTextField("Nhóm đối tác"), ValidatorRequire, ValidatorLength(Max = 200)] public string PartnerGroupName { set; get; }
        [Field("Ghi chú"), ValidatorLength(Max = 2000)]                                                        public string Description      { set; get; }
        [Field("Màu nền"), ValidatorLength(Max = 20)]                                                          public string BgColor          { set; get; }        
                                                                                                                             
        [FieldDenyUpdate("Tổng số")]                                                                           public int    TotalPartner     { set; get; }
                                                                                                                             
        [JsonIgnore]                                                                                           public int    Key              { get => PartnerGroupId; set => PartnerGroupId = value; }
        [JsonIgnore]                                                                                           public string Name => PartnerGroupName;
                                                                                                                             
                                                                                                               public string TitleSummary     { set; get; }
                                                                                                               public int?   Total            { set; get; }
        #endregion

        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[CRM.Partners.Groups]") { Name = "Nhóm đối tác"; NeedValidateDelete = true; IconCss = "bi bi-people"; }
        }

        public class Query : QueryBase.ForCompany
        {
            protected override void OnBuilding() => Sum<PartnerGroup>(e => e.TotalPartner);            
        }
        public class QueryUpdateTotal : QueryBase.ForCompany
        {
            [Where.Equal(AllowDefault = true)] public int PartnerGroupId { set; get; }

            public static void Exe(int companyId, int partnerGroupId, int totalNew, IDataBaseService service)
            {
                new QueryUpdateTotal { CompanyId = companyId, PartnerGroupId = partnerGroupId }.SetC(f => f.TotalPartner, totalNew).Exe(service);
            }
        }
    }
}