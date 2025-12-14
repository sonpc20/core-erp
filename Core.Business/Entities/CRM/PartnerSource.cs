using Core.Attributes.Validators;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;

namespace Core.Business.Entities.CRM
{
    [Table]
    public class PartnerSource : MainDb.EntityFull<PartnerSource>, IModel<int>, IEntityForLogShowName, IReportSummary
    {
        #region Properties
        [FieldIdentity, DataValueField0]                                                                         public int    PartnerSourceId   { set; get; }
        [FieldSearch("Tên nguồn"), DataTextField("Nguồn đối tác"), ValidatorRequire, ValidatorLength(Max = 200)] public string PartnerSourceName { set; get; }
        [Field("Ghi chú"), ValidatorLength(Max = 2000)]                                                          public string Description       { set; get; }
        [Field("Màu nền"), ValidatorLength(Max = 20)]                                                            public string BgColor           { set; get; }
                                                                                                                               
        [FieldDenyUpdate("Tổng số")]                                                                             public int    TotalPartner      { set; get; }
                                                                                                                               
        [JsonIgnore]                                                                                             public int    Key               { get => PartnerSourceId; set => PartnerSourceId = value; }
        [JsonIgnore]                                                                                             public string Name           => PartnerSourceName;
                                                                                                                               
                                                                                                                 public int?   Total             { set; get; }
        #endregion

        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[CRM.Partners.Sources]") { Name = "Nguồn đối tác"; NeedValidateDelete = true; IconCss = "bi bi-person-badge"; }
        }

        public class Query : QueryBase.ForCompany
        {
            protected override void OnBuilding() => Sum<PartnerSource>(e => e.TotalPartner);
        }
        public class QueryUpdateTotal : QueryBase.ForCompany
        {
            [Where.Equal(AllowDefault = true)] public int PartnerSourceId { set; get; }

            public static void Exe(int companyId, int partnerSourceId, int totalNew, IDataBaseService service)
            {
                new QueryUpdateTotal { CompanyId = companyId, PartnerSourceId = partnerSourceId }.SetC(f => f.TotalPartner, totalNew).Exe(service);
            }
        }
    }
}