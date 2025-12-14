using Core.Attributes;
using Core.Attributes.Validators;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Core.Business.Entities
{
    [TableInfo(MainDbTable.Companies, Name = "Công ty", NeedValidateDelete = true, IconCss = "bi bi-briefcase")]
    [TableExcludeValidateDelete("[CompanyPackageServiceHistories]")]
    [TableExcludeValidateDelete("[CompanyPackageServices]")]
    [TableExcludeValidateDelete("[CompanyConfigs]")]
    [TableExcludeValidateDelete("[Companies.Configs]")]
    [TableExcludeValidateDelete("[Users]")]
    public partial class Company : MainDb.EntityAuthor<Company>, IEntityForLogShowName, IVersion, IModel<int>
    {
        #region Properties
        [FieldIdentity, DataValueField0]                                         public int    CompanyId    { set; get; }
        [FieldSearch("Tên Công ty"), DataTextField("Công ty"), ValidatorRequire] public string Name         { set; get; }
        [FieldSearch("Địa chỉ"), ValidatorLength(Max = 500)]                     public string Address      { set; get; }
        [FieldSearch("Email"), ValidatorLength(Max = 300)]                       public string Email        { set; get; }
        [FieldSearch("Điện thoại"), ValidatorLength(Max = 50)]                   public string Phone        { set; get; }
        [Field("Ghi chú"), ValidatorLength(Max = 4000)]                          public string Description  { set; get; }
        [Field("Domain sử dụng"), ValidatorLength(Max = 200)]                    public string DomainUsed   { set; get; }
        [FieldParent(Name = "Công ty cha")]                                      public int    ParentId     { set; get; }
        [Field]                                                                  public int    ParentRootId { set; get; }

        [PropertyInfo("Công ty cha")]
        public int ParentCompanyId
        {
            set => ParentId = value;
            get => ParentId;
        }

        [PropertyInfo("Công ty cha")]                                                                                                        public string ParentName { set; get; }
                                                                                                                                             
        [Field("Khóa")]                                                                                                                      public bool   IsLock     { set; get; }
        [Field("Tên miền", Description = "Tên miền gắn với tài khoản khi đăng nhập"), ValidatorRequire]                                      public string SubDomain  { set; get; }
        [Field, JsonIgnore]                                                                                                                  public int    UserLock   { set; get; }

        [Field("Tổng người dùng", Description = "Tổng số người dùng đăng ký"), ValidatorRequire, ValidatorRange(RangeType.Greater, Min = 0)] public int?   MaxUser    { set; get; }        
        #endregion
                
        public static IEnumerable<int> GetInParent(int parentId) => Inst.GetCompanyIdInParent(parentId);
        public IEnumerable<int> GetCompanyIdInParent(int parentId)
        {
            var table = ExeStore("sp_Companies_GetInParent", parentId);
            for (var i = 0; i < table.Rows.Count; i++)
                yield return table.Rows[i][nameof(CompanyId)].To<int>();
        }
        public static string GetSubDomain(int companyId, IDataBaseService service = null)
        {
            if (companyId != 0)
            {
                var company = new Company { CompanyId = companyId };
                company.InService(service).GetByKey();
                return company.SubDomain;
            }
            return string.Empty;
        }
        public static string GetSubDomain(string domainUsed) => Inst.SelectFirstValue<string>("sp_Companies_GetByDomainUsed", domainUsed);
        public static Company Get(int companyId)
        {
            var company = new Company { CompanyId = companyId };
            company.GetByKey();
            return company;
        }

        public int Key
        {
            get => CompanyId;
            set => CompanyId = value;
        }

        [Field] public int Version { set; get; }
        [Field("Ngày hết hạn")] public DateTime? ExpireDate { set; get; }

        public class DataSource : Query<Company>
        {
            public int  ParentId { set; get; }
            public bool AllChild { set; get; } = true;

            protected override void OnBuilding()
            {
                JoinLeft<Company>(f => f.ParentId).Get(f => f.Name, e => e.ParentName);

                if (AllChild) Where($"e.CompanyId IN (SELECT CompanyId FROM dbo.f_GetCompanyId_InParent({ParentId}))");
                else Where($"e.ParentId = {ParentId}");
            }
        }

        public class Query : QueryBase
        {
            [Where.Equal] public bool IsLock { set; get; }
        }
        public class QueryByZaloOa : QueryBase
        {
            [Where.Equal] public string Zalo_OaId { set; get; }
        }
        public class QueryByZaloApp : QueryBase
        {
            [Where.Equal] public string Zalo_AppId { set; get; }
        }

        public class Db : MainDb.Entity<Db>
        {
            public static List<Company> Get(int parent, bool allChild, string keySearch) => Inst.ExeStoreToList<Company>("sp_Companies_GetForTree", parent, allChild, keySearch);
        }
    }
}