using Core.Business.Entities;
using Core.Business.Entities.Acc;
using Core.Extensions;
using Core.Sites.Apps.Web.Projects.Core.Inputs;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.SControls;
using Core.Web.WebBase.HtmlBuilders;
using System.Collections.Generic;
using System.Linq;

namespace Core.Sites.Apps.Web.Projects.Core.Accounts.Inputs
{
    public class AccountInput : SSelectModel<Account, AccountInput>
    {
        [CompanyInput.SelectData]        protected int        CompanyId          { set; get; } public AccountInput SetCompanyId(int companyId)                  => Chain(t => t.CompanyId = companyId);
        [SelectData("ParentAccountIds")] protected string     ParentAccountIds   { set; get; } public AccountInput SetParentAccountIds(string parentAccountIds) => Chain(t => t.ParentAccountIds = parentAccountIds);
        [SelectData("ObjectType")]       protected ObjectType ObjectType         { set; get; } public AccountInput SetObjectType(ObjectType objectType)         => Chain(t => t.ObjectType = objectType);
        [SelectData("DataMode")]         protected Mode       DataMode           { set; get; } public AccountInput SetDataMode(Mode dataMode)                   => Chain(t => t.DataMode = dataMode);
        [SelectData("MarkLastLevel")]    protected bool?      MarkLastLevel      { set; get; } public AccountInput SetMarkLastLevel(bool markLastLevel = true)  => Chain(t => t.MarkLastLevel = markLastLevel);
        [SelectData("Disabled")]         protected bool       Disabled           { set; get; } public AccountInput SetDisabled(bool disabled)                   => Chain(t => t.Disabled = disabled);
        [SelectData("SearchAll")]        protected bool       SearchAll          { set; get; } public AccountInput SetSearchAll(bool isSearchAll)               => Chain(t => t.SearchAll = isSearchAll);

        // For DataSourceForInput
        [SelectData("ExcludeAccountIds")] protected string     ExcludeAccountIds { set; get; } public AccountInput SetExcludeAccountIds(string excludeAccountIds) => Chain(t => t.ExcludeAccountIds = excludeAccountIds);
        [SelectData("ExcludeObjectType")] protected ObjectType ExcludeObjectType { set; get; } public AccountInput SetExcludeObjectType(ObjectType excludeObjectType) => Chain(t => t.ExcludeObjectType = excludeObjectType);
        [SelectData("OnlyAccount")]       protected bool       OnlyAccount       { set; get; } public AccountInput SetOnlyAccount(bool onlyAccount) => Chain(t => t.OnlyAccount = onlyAccount);

        protected override List<Account> GetData()
        {
            List<Account> data = null;
            switch (DataMode)
            {
                case Mode.ExcludeObjectType: data = GetByExcludeObjectType(); break;
                case Mode.DataSource       : data = GetByDataSource       (); break;
                default                    : data = GetByModeNormal       (); break;
            }
            
            if (Disabled) data.ForEach(item => { if (!item.MarkLastLevel) item.Disabled = true; });
            return data;
        }        

        private List<Account> GetByDataSource() => new Account.DataSourceForInput { KeySearch = Keysearch, CompanyId = CompanyId, ObjectType = ObjectType, ExcludeAccountIds = ExcludeAccountIds.SplitTo<int>(), ExcludeObjectType = ExcludeObjectType, OnlyAccount = OnlyAccount }.GetList();
        private List<Account> GetByExcludeObjectType()
        {
            var accounts = PortalContext.Account.Get(CompanyId, 0);

            var config = PortalContext.GetConfig(CompanyId).OfCompany;
            if (config.AccountIdsObjectType.Count == 0) return accounts;

            var dataExclude = new List<Account>();
            config.AccountIdsObjectType.ForEach(p =>
            {
                var accountsExclude = PortalContext.Account.Get(CompanyId, p);
                dataExclude.AddRange(accountsExclude.FindNewItems(dataExclude, d => d.AccountId, a => a.AccountId));
            });

            accounts = accounts.FindNewItems(dataExclude, a => a.AccountId, ex => ex.AccountId).ToList();
            return accounts;
        }
        private List<Account> GetByModeNormal()
        {
            switch (ObjectType)
            {
                case ObjectType.Unknown: 
                    if (SearchAll) return GetByParentAccountIdsHelper(CompanyId, ParentAccountIds, MarkLastLevel);
                    return Account.Db.GetByObjectTypes(CompanyId, Keysearch, MarkLastLevel, ObjectType);
                default:                    
                    return Account.Db.GetByObjectTypes(CompanyId, Keysearch, MarkLastLevel, ObjectType);
            }
        }
        private static List<Account> GetByParentAccountIdsHelper(int companyId, string parentAccountIds, bool? markLastLevel)
        {
            var accounts = GetByParentAccountIdsHelper(companyId, parentAccountIds.SplitTo<int>());
            if (markLastLevel == null) return accounts;
            return accounts.Where(a => a.MarkLastLevel == markLastLevel).ToList();
        }
        private static List<Account> GetByParentAccountIdsHelper(int companyId, List<int> parentAccountIds)
        {
            if (parentAccountIds == null || parentAccountIds.Count == 0) return PortalContext.Account.Get(companyId, 0);

            var data = new List<Account>();
            parentAccountIds.ForEach(p =>
            {
                var accounts = PortalContext.Account.Get(companyId, p);
                data.AddRange(accounts.FindNewItems(data, d => d.AccountId, a => a.AccountId));
            });
            return data;
        }
        public enum Mode : byte
        {
            Normal            = 0,
            ExcludeObjectType = 2,
            DataSource        = 3
        }
    }
}