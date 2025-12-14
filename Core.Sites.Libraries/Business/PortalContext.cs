using Core.Business.Entities;
using Core.Business.Entities.Send.Enum;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.Extensions;
using Core.Reflectors;
using Core.Sites.Libraries.Caches;
using Core.Sites.Libraries.Utilities;
using Core.Sites.Libraries.Utilities.Sites.Menus;
using Core.Utility;
using Core.Web;
using Core.Web.Extensions;
using Core.Web.WebBase;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Web;
using AC = Core.Business.Entities.Acc.Account;
namespace Core.Sites.Libraries.Business
{
    public partial class PortalContext
    {
        #region Core
        public static CacheGlobalConfig.Data GlobalConfig => Context.Get("GlobalConfig", () => CacheGlobalConfig.GetData());

        public static bool IsAjax
        {
            get => Context.Get<string>("IsAjax") == "true";
            set => Context.Set("IsAjax", value ? "true" : "false");
        }
        public static Page CurrentPage
        {
            set => Context.Set("CurrentPage", value);
            get => Context.Get<Page>("CurrentPage");
        }

        public static string PageTitle { set => ResponseMessage.Current.Data["PageTitle"] = value; }
        public static List<PerAttribute> PermissionOfSystems(SessionType sessionType) => Context.Get("PermissionOfSystems_" + sessionType, () => Per.Get(sessionType));
        public class Page
        {
            public CacheUrl.CacheUrlData    UrlData      { set; get; }
            public Pair<string, string>     PathAndQuery { set; get; }
            public NameValueCollection      Query => IsAjax ? queryAjax : HttpContext.Current.Request.Params;
            private NameValueCollection     queryAjax = null;
            public static Page GetPage(string url, SessionType sessionType)
            {
                url            = url.Replace($"http://{HttpContext.Current.Request.Url.Authority}", string.Empty);
                var page       = new Page { PathAndQuery = HttpContext.Current.Request.SplitUrl(url, AppSetting.Extension) };
                page.UrlData   = CacheUrl.GetData(page.PathAndQuery.T1, sessionType);
                page.queryAjax = HttpUtility.ParseQueryString(page.PathAndQuery.T2);
                return page;
            }
        }

        public static T SetAuthor<T, TKey>(T model) where T : IAuthor, IModel<TKey>
        {
            if (model.Key.Equals(default(TKey)))
            {
                model.UpdatedByUserId = model.CreatedByUserId = CurrentUser.User.UserId;
                model.UpdatedDate     = model.CreatedDate = Stw.DateNow;
            }
            else
            {
                model.UpdatedByUserId = CurrentUser.User.UserId;
                model.UpdatedDate     = Stw.DateNow;
            }

            return model;
        }

        public static List<Language> Languages => Context.Get("Languages", () => CacheLanguage.GetData());
        #endregion

        public static string Domain     => HttpContext.Current.Request.Url.Authority;
        public static string Http       => HttpContext.Current.Request.IsSecureConnection ? "https://" : "http://";
        public static string DomainFull => Http + Domain;
        public static bool   IsMobile   => HttpContext.Current.Request.Browser.IsMobileDevice;

        public static ModelListSave<T> SplitItems<T, TKey>(string prefix, Func<List<T>> oldItems, Func<bool> needDelete, bool needValidate, bool validateFullProperties)
            where T : IEmpty, IModel<TKey>, new() => IAjaxExtension.GetObjectsHelper<T>(prefix, needValidate, validateFullProperties).SplitItems<T, TKey>(oldItems, needDelete);

        public static ShMailer NewMailer() => NewMailer(Config.OfCompany);
        public static ShMailer NewMailer(Company.Config.Item config) => GmailProviderAttribute.GetShMailer(config);

        public static WebCenter   WebCenter   { set; get; }
        public static ApiToServer ApiToServer { set; get; }

        private static Dictionary<string, PathItem> LoadPathItems()
        {
            var assemblies = AppSetting.Assemblies;
            if (assemblies == null) return new Dictionary<string, PathItem> { };
            return assemblies.SelectMany(a => ReflectAssemblyClassInfoAttribute<ModuleAttribute>.Inst[a].Select<ModuleAttribute, PathItem>(m => m)).ToDictionary(f => f.Name);
        }
        public static Dictionary<string, PathItem> PathItems = LoadPathItems();
        private static Dictionary<string, IMenuListLabel> LoadIMenuListLabel()
        {
            var assemblies = AppSetting.Assemblies;
            if (assemblies == null) return new Dictionary<string, IMenuListLabel> { };
            var data = assemblies.SelectMany(a => a.GetTypes()).Where(t => t.HasInterface(typeof(IMenuListLabel)))
                .Where(t => !t.IsAbstract)
                .Where(t => !t.IsGenericType)
                .Where(t => !t.ContainsGenericParameters);

            return data.ToDictionary(t => { var names = t.FullName.Split('.'); return names[names.Length - 1]; }, t => t.CreateInstance<IMenuListLabel>());
        }
        public static Dictionary<string, IMenuListLabel> IMenuListLabels = LoadIMenuListLabel();
        public class Account
        {
            public static List<AC> Get(int companyId, int parent)
            {
                if (companyId == 0) companyId = CurrentUser.CurrentCompanyId;
                return new AC.Tree { CompanyId = companyId }.GetInTreeView(parent, true, string.Empty);
            }
            public static List<AC> Get(int companyId) => Get(companyId, 0);
            public static List<AC> Get() => Get(0); // Lấy theo Công ty hiện tại
        }
    }

    public static class IModelExtension
    {
        public static ModelListSave<TEntityForeign> SplitItems<TKeyForeign, TKey, TEntityForeign>(this IModel<TKeyForeign> t, string prefix, bool needValidate = true, bool validateFullProperties = true, IDataBaseService service = null)
            where TEntityForeign : IModelForeign<TKeyForeign, TEntityForeign>, IEmpty, IModel<TKey>, new() 
            => IAjaxExtension.GetObjectsHelper<TEntityForeign>(prefix, needValidate, validateFullProperties)
                .Select(item =>
                {
                    if (item.Is<IModelForeignValidate>()) item.As<IModelForeignValidate>().ValidateDetail();
                    return item;
                })
                .SplitItems<TEntityForeign, TKey>(() => 
                {
                    var tF = new TEntityForeign();
                    tF.SetDataBaseService(service);
                    return tF.GetDetails(t.Key);
                }, () => !Equals(t.Key, default(TKeyForeign)));

        public static ModelListSave<TEntityForeign> SplitItems<TKeyForeign, TEntityForeign>(this IModel<TKeyForeign> t, string prefix, bool needValidate = true, bool validateFullProperties = true, IDataBaseService service = null)
            where TEntityForeign : IModelForeign<TKeyForeign, TEntityForeign>, IEmpty, IModel<TKeyForeign>, new()
            => t.SplitItems<TKeyForeign, TKeyForeign, TEntityForeign>(prefix, needValidate, validateFullProperties, service);

        public static string JoinIdsToStringGetNames<TEntity, TKey>(this IEnumerable<TEntity> entites, string ids)
            where TEntity : IModel<TKey>, IEntityForLogShowName
            => entites.Join(ids.SplitTo<TKey>(), e => e.Key, key => key, (e, key) => e.Name).JoinString(n => n);

        public static string JoinIdsToString<TEntity, TKey>(this IEnumerable<TEntity> entites, string ids, Func<TEntity, TKey, object> action)
            where TEntity : IModel<TKey>
            => entites.Join(ids.SplitTo<TKey>(), e => e.Key, key => key, (e, key) => action(e, key)).JoinString(n => n);
    }
}