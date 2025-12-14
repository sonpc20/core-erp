using Core.Attributes;
using Core.Attributes.Validators;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Business.Entities
{
    [TableInfo("CompanyPackageServices", Name = "Công ty dùng dịch vụ", IconCss = "bi bi-box-seam")]
    public partial class CompanyPackageService : MainDb.Entity<CompanyPackageService>, IModel<int>, ICompanyValidate
    {
        #region Properties
        [FieldIdentity]                                                                  public int       Id                   { set; get; }
        [Field("Công ty"), ValidatorDenyValue(0)]                                        public int       CompanyId            { set; get; }        
        [Field("Gói dịch vụ"), ValidatorRequire]                                         public string    PackageServiceIds    { set; get; }
        [Field("Từ ngày"), ValidatorRequire, ValidatorIsDate(Stt = 1)]                   public DateTime? StartTime            { set; get; }
        [Field("Đến ngày"), ValidatorIsDate, ValidatorDateGreater("StartTime", Stt = 1)] public DateTime? EndTime              { set; get; }
        [Field]                                                                          public int       UserUpdated          { set; get; }
        [Field, JsonIgnore]                                                              public DateTime? TimeUpdated          { set; get; }
        [Field("Ghi chú"), ValidatorLength(Max = 2000)]                                  public string    Description          { set; get; }
        #endregion

        [PropertyInfo("Công ty")]                                                        public string    CompanyName          { set; get; }
        [PropertyInfo("Gói dịch vụ")]                                                    public string    PackageServiceName   { set; get; }

        [PropertyInfo("Áp dụng cấu hình cho Công ty")]                                   public bool      ApplyConfigToCompany { set; get; }
        [PropertyInfo("Stt")]                                                            public int       Row                  { get; set; }
        
        public int Key
        {
            get => Id;
            set => Id = value;
        }

        public class Query : Query<CompanyPackageService>
        {
            [Where.GreaterOrEqual(Field = nameof(StartTime))] public DateTime? StartTime { set; get; }
            [Where.LesserOrEqual(Field = nameof(EndTime))]    public DateTime? EndTime   { set; get; }

            public Query() => AfterGet += Query_AfterGetEntities;
            private void Query_AfterGetEntities(List<CompanyPackageService> data)
            {
                if (data.Count == 0) return;
                var packages = new PackageService.QueryBase { }.GetList();
                data.ForEach(r => r.PackageServiceName = r.PackageServiceIds.SplitTo<int>().Join(packages, p => p, pk => pk.PackageServiceId, (p, pk) => pk.Name).JoinString());
            }

            protected override void OnBuilding()
            {
                Join<Company>().Get(f => f.Name, e => e.CompanyName);                
            }
        }
    }

    [TableInfo("[CompanyPackageServices.Details]")]
    public class CompanyPackageServiceDetail : MainDb.Entity<CompanyPackageServiceDetail>
    {
        #region Properties
        [FieldIdentity] public int CompanyPackageServiceDetailId { set; get; }
        [Field]         public int CompanyPackageServiceId       { set; get; }
        [Field]         public int PackageServiceId              { set; get; }
        #endregion

        public class Query : Query<CompanyPackageServiceDetail>
        {
            [Where.Equal] public int CompanyPackageServiceId { set; get; }
        }
    }
}