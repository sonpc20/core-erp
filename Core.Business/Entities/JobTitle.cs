using Core.Attributes;
using Core.Attributes.Validators;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;

namespace Core.Business.Entities
{
    public class JobTitle : JobTitle<JobTitle>
    {
        [PropertyInfo("Chi nhánh")] public string BranchName     { set; get; }
        [PropertyInfo("Mã phòng")]  public string DepartmentCode { set; get; }
        [PropertyInfo("Tên phòng")] public string DepartmentName { set; get; }

        public class Query : QueryBase.ForCompany
        {
            [Where.Equal] public int  CompanyBranchId { set; get; }
            [Where.Equal] public int  DepartmentId    { set; get; }
                          public bool NeedDepartment  { set; get; }

            protected override bool Condition => !NeedDepartment || DepartmentId > 0;
            protected override void OnBuilding()
            {
                Join<CompanyBranch>().Get (f => f.BranchName);
                Join<Department>   ().Gets(f => f.DepartmentCode, f => f.DepartmentName);
            }
        }
    }

    [TableInfo("[Core.JobTitles]", Name = "Chức danh", NeedValidateDelete = true, IconCss = "bi bi-award")]
    [TableExcludeValidateDelete("[Core.JobTitles.Permissions]")]
    [TableExcludeValidateDelete("[Core.JobTitles.Users]")]
    public class JobTitle<TJobTitle> : MainDb.EntityFull<TJobTitle>, IModel<int>, IEntityForLogShowName where TJobTitle : JobTitle<TJobTitle>, new()
    {
        #region Properties
        [FieldIdentity, DataValueField0]                                                                     public int    JobTitleId      { set; get; } 
        [FieldSearch("Chức danh"), ValidatorRequire, ValidatorLength(Max = 300), DataTextField("Chức danh")] public string JobTitleName    { set; get; }
        [Field("Chi nhánh", TypeRef = typeof(CompanyBranch)), ValidatorDenyValue0]                           public int    CompanyBranchId { set; get; }
        [Field("Phòng ban", TypeRef = typeof(Department)), ValidatorDenyValue0]                              public int    DepartmentId    { set; get; }
        [Field("Ghi chú"), ValidatorLength(Max = 2000)]                                                      public string Description     { set; get; }
        [JsonIgnore]                                                                                         public int    Key             { get => JobTitleId; set => JobTitleId = value; }
        [JsonIgnore]                                                                                         public string Name => JobTitleName;
        #endregion
    }
}