using Core.Attributes.Validators;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Types;
using Core.Utility.Trees;
using Core.Web.WebBase.HtmlBuilders;
using Newtonsoft.Json;
using OfficeOpenXml.Attributes;
using System.Collections.Generic;
using System.Linq;

namespace Core.Business.Entities.Acc
{
    public partial class Account : Account<Account>, IModel<int>
    {
        [DataTextField("Tài khoản kế toán")] public virtual string CodeName => $"{Code} - {Name}";
        [DataDisableField] public bool? Disabled { set; get; }

        public class Db : MainDb.Entity<Db>
        {
            public static Account GetByObiect(ObjectType objectType, int objectId) => Inst.ExeStoreToFirst<Account>("sp_Acc_Accounts_GetDataByObject", objectType, objectId);

            public List<Account> GetData(int companyId) => ExeStoreToList<Account>("sp_Acc_Accounts_GetData", companyId);
            public static List<Account> GetByObjectTypes(int companyId, string keyword, bool? markLastLevel, params ObjectType[] objectTypes)
            {
                if (objectTypes.Length == 0) return new List<Account>();
                return Inst.ExeStoreToList<Account>("sp_Acc_Accounts_GetByObjectTypes", companyId, objectTypes.JoinString(ot => (byte)ot), keyword, markLastLevel);
            }
            public static List<Account> GetChildOfParentByObjectType(int accountId, ObjectType objectType = ObjectType.Unknown) => Inst.ExeStoreToList<Account>("sp_Acc_Accounts_GetChildOfParentByObjectType", accountId, objectType);

            public void UpdateMarkLastLevelOfAccount(int accountId) => ExeStoreNoneQuery("sp_Acc_Accounts_UpdateMarkLastLevelOfAccount", accountId);
            public void UpdateMarkLastLevel(int compnayId) => ExeStoreNoneQuery("sp_Acc_Accounts_UpdateMarkLastLevel", compnayId);
        }

        public class Query : QueryBase.ForCompany
        {
            [Where.Equal]                      public int        ParentAccountId { set; get; }
            [Where.Equal]                      public int        AccountId       { set; get; }
            [Where.Equal(AllowDefault = true)] public ObjectType ObjectType      { set; get; }
            [Where.Equal]                      public int        ObjectId        { set; get; }
            [Where.Equal]                      public bool?      MarkLastLevel   { set; get; }
        }
        public class QueryByCodes : QueryBase.ForCompany
        {
            [Where.In(Field = nameof(Code))] public List<string> Codes { set; get; }
        }
        public class QueryByCode : QueryBase.ForCompany
        {
            [Where.Equal] public string Code { set; get; }
        }
        public class QueryByObject : QueryBase.ForCompany
        {
            [Where.Equal] public ObjectType ObjectType { set; get; }
            [Where.Equal] public int        ObjectId   { set; get; }            
        }

        public class QueryByObjectV7 : QueryBase.ForCompany
        {
            [Where.Equal] public ObjectType ObjectType { set; get; }
            [Where.Equal] public StwId      ObjectIdV7 { set; get; }
        }

        public class QueryInParent : QueryBase
        {
            [Where.Func(Func = "IN (SELECT AccountId FROM dbo.f_GetAccountId_InParent({0}))")] public int AccountId { set; get; }
        }

        public class Tree : Tree<Account>
        {
            public int              CompanyId { set; get; }
            public IDataBaseService Service   { set; get; }
            protected override List<Account> GetData() => (Service == null ? Db.Inst : Db.New).GetData(CompanyId);
            public Account FindByCode(string code) => Data.FirstOrDefault(a => a.Code == code);
        }
        public class DataSourceForInput : QueryBase.ForCompany
        {
            [Where.NotEqual(Field = "ObjectType")] public ObjectType ExcludeObjectType { set; get; }
            [Where.NotIn(Field = "AccountId")] public List<int> ExcludeAccountIds { set; get; }
            [Where.Equal] public ObjectType ObjectType { set; get; }

            public bool OnlyAccount { set; get; }

            protected override void OnBuilding()
            {
                if (OnlyAccount) Where("e.ObjectId = 0");
            }
        }

        public class TableAttribute : TableInfoAttribute
        {
            public TableAttribute() { TableName = "[Acc.Accounts]"; Name = "Tài khoản kế toán"; NeedValidateDelete = true; IconCss = "bi bi-file-earmark-text"; }
        }
        public class FieldMarkLastLevel : FieldUpdateByConditionAttribute
        {
            public override bool Condition(ModelBase t)
            {
                var acc = t.As<IAccount>();
                switch (acc.ObjectType)
                {
                    case ObjectType.Supplier:
                    case ObjectType.Customer: return true;
                    default: return false;
                }
            }
        }

        [Table]
        public class AccountForExportExcel : MainDb.Entity<AccountForExportExcel>
        {
            [EpplusTableColumn(Order = 1, Header = "Tài khoản")][Field] public string Code { set; get; }
            [EpplusTableColumn(Order = 2, Header = "Tên tài khoản")][Field] public string Name { set; get; }

            public class Datasource : QueryBase
            {
                [Where.Equal] public ObjectType ObjectType { set; get; }
            }
        }
    }

    [Account.Table]
    [ColumnForeignKey(ColumnName = "AccountId_In")]
    [ColumnForeignKey(ColumnName = "AccountId_Out")]
    [ColumnForeignKey(ColumnName = "ParentAccountId")]
    [TableExcludeValidateDelete("[Acc.Accounts.Summaries]")]
    [TableExcludeValidateDelete("[Acc.Accounts.Summaries.ByDays]")]
    [TableExcludeValidateDelete("[Acc.Accounts.Summaries.ByMonths]")]
    [TableExcludeValidateDelete("[Acc.Accounts.FormulaBuilders.Details.Accounts]")]
    public class Account<TAccount> : MainDb.EntityAuthor<TAccount>, IModel<int>, IAccount, IEntityForLogShowName, ICompanyValidate, IVersion, ITreeItem where TAccount : ModelBase<TAccount>, new()
    {
        #region Properties
        [FieldIdentity, DataValueField0]                                                       public int        AccountId       { set; get; }
        [Field("Công ty")]                                                                     public int        CompanyId       { set; get; }
        [FieldSearch("Tên tài khoản"), ValidatorRequire, ValidatorLength(Max = 300, Stt = 1)]  public string     Name            { set; get; }
                                                                                                                                 
        [ValidatorRequire]                                                                                                       
        [ValidatorNotAllowSpecialCharacter]                                                                                      
        [ValidatorNotMultipleWhiteSpace]                                                                                         
        [ValidatorLength(Max = 120, Stt = 1)]                                                                                    
        [FieldSearch("Mã tài khoản", Description = Const.ACC_01)]                              public string     Code            { set; get; }
                                                                                                                                 
        [Field("Mô tả"), ValidatorLength(Max = 2000, Stt = 1)]                                 public string     Description     { set; get; }
        [Field("Mã gợi nhớ", Description = Const.ACC_02), ValidatorLength(Max = 120, Stt = 1)] public string     Alias           { set; get; }
        [FieldParent("Cấp trên", Description = Const.ACC_03, TypeRef = typeof(Account))]       public int        ParentAccountId { set; get; }
        [JsonIgnore] public int Key { set => AccountId = value; get => AccountId; }                              
                                                                                                                 
        [Field]                                                                                public int        Version         { set; get; }
        [Field]                                                                                public int        ObjectId        { set; get; }
        [Field]                                                                                public StwId?     ObjectIdV7      { set; get; }
        [Field]                                                                                public ObjectType ObjectType      { set; get; }
        [Field("Nghịch đảo", Description = Const.ACC_04)]                                      public bool       Inverse         { set; get; }
        [Account.FieldMarkLastLevel]                                                           public bool       MarkLastLevel   { set; get; }
        #endregion
        #region ITreeItem
        [JsonIgnore]                                                                           public int        TreeItemId => AccountId;
        [JsonIgnore]                                                                           public string     TreeItemName    { get => Code; set => Code = value; }
        [JsonIgnore, TreeParent(Name = "tài khoản cha")]                                       public int        TreeItemParent => ParentAccountId;
        [JsonIgnore]                                                                           public int        TreeLevel       { set; get; }
        [FieldDenyUpdate]                                                                      public int        OriginalId      { set; get; }
        #endregion
    }

    public interface IAccount
    {
        ObjectType ObjectType { set; get; }
    }
}
