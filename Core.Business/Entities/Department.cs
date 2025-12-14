using Core.Attributes;
using Core.Attributes.Validators;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;

namespace Core.Business.Entities
{
    public class Department : Department<Department>
    {
        [PropertyInfo("Chi nhánh")] public string BranchName { set; get; }

        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[Core.Departments]") { Name = "Phòng ban"; NeedValidateDelete = true; IconCss = "bi bi-grid"; }
        }

        public class Query : QueryBase.ForCompany
        {
            [Where.Equal] public int   CompanyBranchId { set; get; }
            [Where.Equal] public bool? IsSale          { set; get; }
                          public bool  NeedBrand       { set; get; }

            protected override bool Condition => !NeedBrand || CompanyBranchId > 0;

            protected override void OnBuilding()
            {
                Join<CompanyBranch>().Get(f => f.BranchName);
            }
        }
    }

    [Department.Table]
    [TableExcludeValidateDelete("[Core.JobTitles.Users]")]
    public class Department<TDepartment> : MainDb.EntityFull<TDepartment>, IModel<int>, IEntityForLogShowName where TDepartment : Department<TDepartment>, new()
    {
        #region Properties
        [FieldIdentity, DataValueField0]                                                                     public int    DepartmentId    { set; get; }
        [Field("Chi nhánh", TypeRef = typeof(CompanyBranch)), ValidatorDenyValue0]                           public int    CompanyBranchId { set; get; }
        [FieldSearch("Mã phòng"), ValidatorRequire, ValidatorLength(Max = 100)]                              public string DepartmentCode  { set; get; }
        [FieldSearch("Tên phòng"), ValidatorRequire, ValidatorLength(Max = 300), DataTextField("Phòng ban")] public string DepartmentName  { set; get; }
        [Field("Ghi chú"), ValidatorLength(Max = 2000)]                                                      public string Description     { set; get; }
        [Field("Theo dõi hoạt động kinh doanh")]                                                             public bool   IsSale          { set; get; }
        [JsonIgnore]                                                                                         public int    Key             { get => DepartmentId; set => DepartmentId = value; }
        [JsonIgnore]                                                                                         public string Name            => DepartmentName;
        #endregion
    }
}