using Core.Attributes.Validators;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Types;
using Newtonsoft.Json;
using System;

namespace Core.Business.Entities.CRM
{
    public class Partner : Partner<Partner>, IModel<StwId>
    {
        public string PartnerSourceName    { set; get; }
        public string PartnerSourceBgColor { set; get; }
                                           
        public string PartnerGroupName     { set; get; }
        public string PartnerGroupBgColor  { set; get; }
                                           
        public string PartnerTypeName      { set; get; }
        public string PartnerTypeBgColor   { set; get; }

        [JsonIgnore] public StwId Key { get => PartnerId; set => PartnerId = value; }

        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[CRM.Partners]") { Name = "Đối tác"; NeedValidateDelete = true; IconCss = "bi-person-check"; }
        }
        public class Query : QueryBase.ForCompany, IQueryFilterOrgRequire
        {
                                        public bool RequireDepartmentId    { set; get; }
                                        public bool RequireUserId          { set; get; }
                                        public bool RequireCompanyBranchId { set; get; }
            [Where.Equal]               public int  CompanyBranchId        { set; get; }
            [Where.Equal]               public int  DepartmentId           { set; get; }
            [Where.Equal(Alias = "pu")] public int  UserId                 { set; get; }

            protected override bool Condition => this.Ok();

            protected override void OnBuilding()
            {
                if (UserId > 0) Join<PartnerUser>("pu", p => p.PartnerId).KeyE(f => f.PartnerId);
                Join<PartnerSource>().Get(f => f.PartnerSourceName).Get(f => f.BgColor, e => e.PartnerSourceBgColor);
                Join<PartnerGroup> ().Get(f => f.PartnerGroupName ).Get(f => f.BgColor, e => e.PartnerGroupBgColor );
                Join<PartnerType>  ().Get(f => f.PartnerTypeName  ).Get(f => f.BgColor, e => e.PartnerTypeBgColor  );
            }
        }
    }

    [Partner.Table]
    [TableExcludeValidateDelete("[CRM.Partners.Users]")]
    public class Partner<TPartner> : MainDb.EntityFull<TPartner>, IEntityForLogShowName, IOrgEntity where TPartner : Partner<TPartner>, new()
    {
        #region Properties
        [FieldUUIDV7]                                                                  public StwId     PartnerId            { set; get; }
        [Field("Chi nhánh"), ValidatorDenyValue0]                                      public int       CompanyBranchId      { set; get; }
        [Field("Phòng ban"), ValidatorDenyValue0]                                      public int       DepartmentId         { set; get; }
        [FieldSearch("Tên đối tác"), ValidatorRequire, ValidatorLength(Max = 300)]     public string    PartnerName          { set; get; }
        [FieldSearch("Mã đối tác"), ValidatorRequire, ValidatorLength(Max = 100)]      public string    PartnerCode          { set; get; }
        [Field("Nhóm đối tác" , TypeRef = typeof(PartnerGroup)), ValidatorDenyValue0]  public int       PartnerGroupId       { set; get; }
        [Field("Nguồn đối tác", TypeRef = typeof(PartnerSource)), ValidatorDenyValue0] public int       PartnerSourceId      { set; get; }
        [Field("Loại đối tác" , TypeRef = typeof(PartnerType)), ValidatorDenyValue0]   public int       PartnerTypeId        { set; get; }
        [FieldSearch("Địa chỉ"), ValidatorLength(Max = 500)]                           public string    Address              { get; set; }
        [FieldSearch("Điện thoại"), ValidatorRequire, ValidatorLength(Max = 50)]       public string    Phone                { set; get; }    
        [FieldSearch("Email"), ValidatorLength(Max = 500), ValidatorEmail]             public string    Email                { set; get; }
                                                                                                        
        [FieldSearch("Mã số thuế"), ValidatorLength(Max = 100)]                        public string    TaxCode              { set; get; }
        [FieldSearch("Tên công ty"), ValidatorLength(Max = 300)]                       public string    CompanyNameOfPartner { set; get; }
        [FieldSearch("Người liên hệ"), ValidatorLength(Max = 300)]                     public string    ContactName          { get; set; }
        [FieldSearch("Điện thoại liên hệ"), ValidatorLength(Max = 50)]                 public string    ContactPhone         { set; get; }
        [Field("Ngày thành lập/sinh")]                                                 public DateTime? Anniversary          { get; set; }
        [FieldSearch("Website"), ValidatorLength(Max = 300)]                           public string    Website              { set; get; }
        [Field("Ghi chú"), ValidatorLength(Max = 2000)]                                public string    Description          { set; get; }

        [Field("Giới thiệu bởi", TypeRef = typeof(Partner))]                           public int       RefPartnerId         { get; set; }
        [Field("Ảnh đại diện")]                                                        public string    Avatar               { set; get; }
        [Field("Khách hàng")]                                                          public bool      IsCustomer           { set; get; }
        [Field("Nhà cung cấp")]                                                        public bool      IsSupplier           { set; get; }

        [JsonIgnore]                                                                   public string    Name => PartnerName;
        #endregion
    }
}