using Core.Attributes.Validators;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;

namespace Core.Business.Entities
{
    public class CompanyBranch : CompanyBranch<CompanyBranch>
    {
        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[Companies.Branches]") { Name = "Chi nhánh công ty"; NeedValidateDelete = true; IconCss = "bi bi-building"; }
        }

        public class Query : QueryBase.ForCompany
        {

        }
    }

    [CompanyBranch.Table]
    public class CompanyBranch<TCompanyBranch> : MainDb.EntityFull<CompanyBranch>, IModel<int>, IEntityForLogShowName where TCompanyBranch : CompanyBranch<TCompanyBranch>
    {
        #region Properties
        [FieldIdentity, DataValueField0]                                                                         public int    CompanyBranchId  { set; get; }
        [FieldSearch("Tên chi nhánh"), ValidatorRequire, ValidatorLength(Max = 200), DataTextField("Chi nhánh")] public string BranchName       { set; get; }
        [FieldSearch("Địa chỉ"), ValidatorLength(Max = 300)]                                                     public string BranchAddress    { set; get; }
                                                                                                                 
        [JsonIgnore]                                                                                             public int    Key              { get => CompanyBranchId; set => CompanyBranchId = value; }
        [JsonIgnore]                                                                                             public string Name => BranchName;
        #endregion
    }
}