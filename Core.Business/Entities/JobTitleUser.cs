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
    [Table]
    public class JobTitleUser : MainDb.EntityFull<JobTitleUser>, IModel<int>, IEntityForLogShowNameByRef
    {
        #region Properties
        [FieldIdentity]                                                   public int       JobTitleUserId   { get; set; }
                                                                                                            
        [Field("Nhân viên", TypeRef = typeof(User)), ValidatorDenyValue0] public int       UserId           { set; get; }
        [PropertyInfo("Nhân viên")]                                       public string    FullName         { set; get; }
        [PropertyInfo("Mã nhân viên")]                                    public string    EmployeeCode     { set; get; }
        [PropertyInfo("Tài khoản")]                                       public string    UserName         { set; get; }
                                                                          public string    FulleNameEmployeeCode => $"{EmployeeCode} - {FullName}";

        [Field("Chi nhánh"), ValidatorDenyValue0]                         public int       CompanyBranchId  { set; get; }
        [PropertyInfo("Chi nhánh")]                                       public string    BranchName       { set; get; }
                                                                                                            
        [Field("Phòng ban"), ValidatorDenyValue0]                         public int       DepartmentId     { set; get; }
        [PropertyInfo("Phòng ban")]                                       public string    DepartmentName   { set; get; }
                                                                                                            
        [Field("Chức danh"), ValidatorDenyValue0]                         public int       JobTitleId       { set; get; }
        [PropertyInfo("Chức danh")]                                       public string    JobTitleName     { set; get; }
                                                                                                            
        [Field("Từ ngày")]                                                public DateTime? FromDate         { set; get; }
        [Field("Tháng"), ValidatorDenyValue0]                             public int       Month            { set; get; }
        [Field("Năm"), ValidatorDenyValue0]                               public int       Year             { set; get; }
        [Field]                                                           public int       MonthYear        { set; get; }
                                                                                                            
        [Field("Ghi chú"), ValidatorLength(Max = 2000)]                   public string    Description      { set; get; }
        [FieldDenyUpdate]                                                 public bool      TopJobTitle      { set; get; }
        [Field("Trưởng phòng")]                                           public bool      HeadOfDepartment { set; get; }
        [Field("Trưởng chi nhánh")]                                       public bool      HeadOfBranch     { set; get; }
        [JsonIgnore]                                                      public int       Key              { get => JobTitleUserId; set => JobTitleUserId = value; }

        [JsonIgnore]                                                      public int       NameKey     => UserId;
        [JsonIgnore]                                                      public Type      TypeNameKey => typeof(User);
        #endregion

        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() : base("[Core.JobTitles.Users]") { Name = "Quyết định bổ nhiệm"; IconCss = "bi bi-person-check"; }
        }

        public class Query : QueryBase.ForCompany, IQueryFilterOrgRequire
        {
            [Where.Equal] public int   CompanyBranchId       { set; get; }
            [Where.Equal] public int   DepartmentId          { set; get; }            
            [Where.Equal] public int   JobTitleId            { set; get; }
            [Where.Equal] public int   UserId                { set; get; }
            [Where.Equal] public bool? TopJobTitle           { set; get; }
            [Where.Equal] public bool? HeadOfDepartment      { set; get; }
            [Where.Equal] public bool? HeadOfBranch          { set; get; }

                          public bool RequireDepartmentId    { set; get; }
                          public bool RequireUserId          { set; get; }
                          public bool RequireCompanyBranchId { set; get; }

            public bool History { set => TopJobTitle = !value ? true : (bool?)null; get => TopJobTitle != null && TopJobTitle.Value; }
            protected override bool Condition => this.Ok();

            protected override void OnBuilding()
            {
                Join<User>         ().Get(f => f.FullName      , true).Get(f => f.EmployeeCode, true);
                Join<CompanyBranch>().Get(f => f.BranchName    , true);
                Join<Department>   ().Get(f => f.DepartmentName, true);
                Join<JobTitle>     ().Get(f => f.JobTitleName  , true);
            }
        }
        public class QueryForPer : QueryBase.ForCompany
        {
            [Where.Lesser] public DateTime? FromDate    { private set; get; } = Stw.DateNow;
            [Where.Equal]  public int       UserId      {         set; get; }
            [Where.Equal]  public bool      TopJobTitle {         set; get; } = true;

            protected override void OnBuilding()
            {
                Join<JobTitlePermission>(f => f.JobTitleId).KeyE(f => f.JobTitleId).Get(f => f.PermissionIds);
                Join<User>().Get(f => f.IsAdmin);
            }
            public List<UserAndPermissions> Get()
            {
                return Cast<Dto>().GroupBy(t => t.UserId).Select(g => new UserAndPermissions
                { 
                    UserId        = g.Key,
                    IsAdmin       = g.First().IsAdmin,
                    PermissionIds = g.SelectMany(gi => UserPermission.ConvertToListPermission(gi.PermissionIds)).Distinct().ToList()
                }).ToList();
            }

            public class Dto
            {
                public int    UserId        { set; get; }
                public string PermissionIds { set; get; }
                public bool   IsAdmin       { set; get; }
            }
            public class UserAndPermissions
            {
                public bool      IsAdmin       { set; get; }
                public int       UserId        { set; get; }
                public List<int> PermissionIds { set; get; }
            }
        }

        [Table]
        public class ItemOnlyId : MainDb.Entity<ItemOnlyId>
        {
            #region Properties
            [FieldIdentity]   public int  JobTitleUserId   { get; set; }
            [Field]           public int  UserId           { set; get; }
            [Field]           public int  CompanyBranchId  { set; get; }
            [Field]           public int  DepartmentId     { set; get; }
            [FieldDenyUpdate] public bool TopJobTitle      { set; get; }
            [Field]           public int  JobTitleId       { set; get; }
            [Field]           public bool HeadOfDepartment { set; get; } // Trưởng phòng ban => chỉ có thể xem được nhân viên trong phòng ban
            [Field]           public bool HeadOfBranch     { set; get; } // Trưởng chi nhánh => có thể xem được hết các phòng ban
            #endregion

            public static ItemOnlyId Empty = new ItemOnlyId { };

            public class Query : QueryBase
            {
                [Where.Equal(AllowDefault = true)]              public int       UserId { set; get; }
                [Where.LesserOrEqual(Field = nameof(FromDate))] public DateTime? Date   { set; get; }
            }
        }
    }
}