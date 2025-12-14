using Core.Attributes.Validators;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;

namespace Core.Business.Entities.CRM
{
    [Table]
    public class PartnerType : MainDb.EntityFull<PartnerType>, IModel<int>, IEntityForLogShowName, IReportSummary
    {
        #region Properties
        [FieldIdentity, DataValueField0]                                                                       public int    PartnerTypeId   { set; get; }
        [FieldSearch("Tên loại"), DataTextField("Loại đối tác"), ValidatorRequire, ValidatorLength(Max = 200)] public string PartnerTypeName { set; get; }
        [Field("Ghi chú"), ValidatorLength(Max = 2000)]                                                        public string Description     { set; get; }
        [Field("Màu nền"), ValidatorLength(Max = 20)]                                                          public string BgColor         { set; get; }
                                                                                                                                             
        [FieldDenyUpdate("Tổng số")]                                                                           public int    TotalPartner    { set; get; }
                                                                                                                                             
        [JsonIgnore]                                                                                           public int    Key             { get => PartnerTypeId; set => PartnerTypeId = value; }
        [JsonIgnore]                                                                                           public string Name           => PartnerTypeName;
                                                                                                                             
                                                                                                               public int?   Total           { set; get; }
        #endregion

        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[CRM.Partners.Types]") { Name = "Loại đối tác"; NeedValidateDelete = true; IconCss = "bi bi-diagram-3"; }
        }

        public class Query : QueryBase.ForCompany
        {
            protected override void OnBuilding() => Sum<PartnerType>(e => e.TotalPartner);
        }
        public class QueryUpdateTotal : QueryBase.ForCompany
        {
            [Where.Equal(AllowDefault = true)] public int PartnerTypeId { set; get; }

            public static void Exe(int companyId, int partnerTypeId, int totalNew, IDataBaseService service)
            {
                new QueryUpdateTotal { CompanyId = companyId, PartnerTypeId = partnerTypeId }.SetC(f => f.TotalPartner, totalNew).Exe(service);
            }
        }
    }
}
