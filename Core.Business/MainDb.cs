using Core.Attributes;
using Core.Business.Entities;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Utility;
using Core.Web;
using System;

namespace Core.Business
{
    public class MainDb : MainDBBase
    {
        public const string           ProviderSql            = "System.Data.SqlClient";
        public static readonly string ConnectionStringConfig = MainDBBaseExtension.GetDatabase(string.Empty);

        protected override string ConnectionString => ConnectionStringConfig;
        protected override string Provider         => ProviderSql;

        public class Service : DataBaseService<MainDb> { }
        public abstract class Entity<T> : ModelBase<T> where T : ModelBase, new()
        {
            protected override IDataBaseService CreateDataBaseService() => Singleton<Service>.New;
            public class QueryBase : Query<T> { }
        }
        public abstract class EntityAuthor<T> : Entity<T>, IAuthor, IAuthorName where T : ModelBase, new()
        {
            [Field("Người tạo", LogWhenChange = false)] public int?      CreatedByUserId      { set; get; }
            [Field("Ngày tạo",  LogWhenChange = false)] public DateTime? CreatedDate          { set; get; }
            [Field("Người sửa", LogWhenChange = false)] public int?      UpdatedByUserId      { set; get; }
            [Field("Ngày sửa",  LogWhenChange = false)] public DateTime? UpdatedDate          { set; get; }
                                                                                              
            [PropertyInfo("Người tạo")]                 public string    CreatedByUserName    { set; get; }
                                                        public string    CreatedByFullName    { set; get; }
                                                        public string    CreateByEmployeeCode { set; get; }
                                                        public string    CreateByCodeFullName => CreateByEmployeeCode + "-" + CreatedByFullName;
                                                                                              
            [PropertyInfo("Người sửa")]                 public string    UpdatedByUserName    { set; get; }
                                                        public string    UpdatedByFullName    { set; get; }
            [PropertyInfo("Stt")]                       public int       Row                  { set; get; }
        }
        public abstract class EntityAuthorCompany<T> : EntityAuthor<T>, ICompanyValidate where T : ModelBase, new()
        {
            [Field] public int CompanyId { set; get; }
        }
        public abstract class EntityFull<T> : EntityAuthorCompany<T>, IVersion where T : ModelBase, new()
        {
            [Field] public int Version { set; get; }
        }
        public abstract class EntityAuthorBySession<T> : EntityAuthor<T>, IAuthorBySession where T : ModelBase, new()
        {
            [Field(LogWhenChange = false)] public SessionType? CreatedSession   { set; get; }
            [Field(LogWhenChange = false)] public SessionType? UpdatedBySession { set; get; }
        }
    }
}