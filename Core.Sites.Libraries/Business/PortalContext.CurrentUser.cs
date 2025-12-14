using Core.Attributes;
using Core.Business;
using Core.Business.Entities;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Settings;
using Core.Sites.Libraries.Caches;
using Core.Sites.Libraries.Helpers;
using Core.Types;
using Core.Utility;
using Core.Web;
using Core.Web.WebBase;
using System;
using System.Linq;
using System.Web;
using EUser = Core.Business.Entities.User;
namespace Core.Sites.Libraries.Business
{
    public partial class PortalContext
    {
        public static CacheCompanyConfig.Data GetConfig(int companyId) => new CacheCompanyConfig { CompanyId = companyId }.Get();
        public static CacheCompanyConfig.Data Config => Context.Get("ConfigByCompany", () => GetConfig(CurrentUser.CurrentCompanyId));

        public static int Language
        {
            get => Context.Get<int?>("DefaultLanguage", () => LanguageId).Value;
            set => Context.Set<int?>("DefaultLanguage", value);
        }
        private static int LanguageId
        {
            get
            {
                var languageId = HttpContext.Current.Session == null || Session.IAccountInfo == null ? 0 : Session.IAccountInfo.Config.LanguageId;
                return languageId == 0 ? BackendSetting.Language : languageId;
            }
        }
        public static ISiteSession Session
        {
            get
            {
                if (Domain == AppSetting.Domain) return Singleton<SiteAccountSession>.Inst;
                // else if (Domain == AppSetting.DomainPartner) return Singleton<SiteUserOfPartnerSession>.Inst;
                else return Singleton<SiteAccountSession>.Inst;
            }
        }

        public static bool HasPers       (params int[] permissions) => Session.HasPers(permissions);
        public static bool CompanyHasPers(params int[] permissions) => Session.CompanyHasPers(permissions);

        public static string GetLabel(string lexicon) => (Label.Get(lexicon)?.Value) ?? lexicon;
        public static LabelItemForCache GetLabelItem(string lexicon) => Label.Get(lexicon, true);

        public static LabelContext Label => Context.Get("Label", () => new LabelContext 
        { 
            CompanyId = HttpContext.Current.Session == null || Session.IAccountInfo == null ? BackendSetting.CompanyFullPermission : CurrentUser.CurrentCompanyId, 
            LanguageId = Language 
        });
        
        public partial class CurrentUser
        {
            public static IUserLogin User => Session.IAccountInfo.UserLogin;

            public static bool FullPermission => User.UserId == BackendSetting.UserIdAdmin;
            public static bool IsCompanyAdmin => User.CompanyId == BackendSetting.CompanyFullPermission;

            public static int                             CurrentCompanyId => User.CompanyId;
            public static EUser.UserSession.ConfigRuntime Config           => Session.IAccountInfo.Config;
            public static Company                         Company          => Session.IAccountInfo.Company;
            public static JobTitleUser.ItemOnlyId         JobTitle         => Context.Get("JobTitleUser", () => UserHelper.JobTitleOfUser(User.UserId) ?? JobTitleUser.ItemOnlyId.Empty);

            public static void SaveConfig() => Session.IAccountInfo.SaveSession();
            public static void SaveConfig(Action<EUser.UserSession.ConfigRuntime> action)
            {
                action(Config);
                SaveConfig();
            }

            public static bool CanSignInOtherAccount => HasPers(Per.P_15);
            public static bool CanViewBranchCompany  => HasPers(Per.P_16);
            //public static bool CanShowCompanyInput => CanViewBranchCompany && PortalContext.Config.OfCore.UseBranch;

            public static int GetCompanyIdAuthen(int companyId_)
            {
                var companyId = GetCompanyId(companyId_);

                if (companyId_ != companyId)
                {
                    if (Session.IAccountInfo != null && Session.IAccountInfo.UserLogin2 != null)
                    {
                        var companyIdsInParent = Company.Inst.GetCompanyIdInParent(Session.IAccountInfo.CompanyId_1());
                        if (companyIdsInParent.Any(c => c == companyId_))
                            return companyId_;
                    }
                }

                return companyId;
            }

            #region Check sự hợp lệ của Công ty với người dùng hiện tại
            public static bool IsValidCompanyIdWithCurrentUser(int companyId)
            {
                var currentCompanyId = CurrentCompanyId;
                if (currentCompanyId == BackendSetting.CompanyFullPermission || Session.IAccountInfo.CompanyId_1() == BackendSetting.CompanyFullPermission) return true;
                if (currentCompanyId == companyId) return true;
                
                //var CompanyIdsInParent = Company.Inst.GetCompanyIdInParent(currentCompanyId);
                //if (CompanyIdsInParent.Any(id => id == companyId)) return true;
                return false;
            }
            public static void ThrowIfCompanyIdNotValidWithUserCurrent(int companyId, string msg = "")
            {
                if (!IsValidCompanyIdWithCurrentUser(companyId)) throw new Error(msg.IsNull() ? Const.CORE_14 : msg);
            }
            #endregion

            /// <summary>
            /// Đầu vào là Công ty. Nhưng cần phải check Công ty id thật sự cần lấy ra có thỏa mãn hay không
            /// Có đúng thuộc Công ty cha hoặc con trở xuống hay không
            /// Tránh trường hợp ông đăng nhập vào Công ty A nhưng ôn lại xem dữ liệu của Công ty B thuộc một nhánh khác
            /// </summary>
            /// <param name="companyId"></param>
            /// <returns></returns>
            public static int GetCompanyId(int companyId)
            {
                if (companyId == 0) companyId = CurrentCompanyId;
                return companyId;
            }

            public static void CheckAndResetCompanyId(object obj)
            {
                if (!obj.Is<ICompanyValidate>()) return;
                var pc = obj.As<ICompanyValidate>();
                if (pc.CompanyId == 0)
                {
                    if (!IsCompanyAdmin || obj.Is<ICompanyNeedDefault>()) pc.CompanyId = CurrentCompanyId;
                }
                else pc.CompanyId = GetCompanyId(pc.CompanyId);
            }
            public static EUser.ModuleConfig GetConfig(string module) => EUser.ModuleConfig.Get(CurrentCompanyId, User.UserId, module) ?? new EUser.ModuleConfig
            {
                Module = module,
                CompanyId = CurrentCompanyId,
                UserId = User.UserId
            };

            public static TEntity Get<TEntity>(int   key, IDataBaseService service = null, bool throwIfZero = true) where TEntity : IModelBase, IModel<int>  , new() => Get<TEntity, int>  (key, service, throwIfZero);
            public static TEntity Get<TEntity>(StwId key, IDataBaseService service = null, bool throwIfZero = true) where TEntity : IModelBase, IModel<StwId>, new() => Get<TEntity, StwId>(key, service, throwIfZero);

            public static TEntity Get<TEntity, TKey>(TKey key, IDataBaseService service = null, bool throwIfZero = true) where TEntity :  IModelBase, IModel<TKey>, new()
            {
                var t = new TEntity { Key = key };
                t.SetDataBaseService(service);

                if (Equals(key, Activator.CreateInstance(typeof(TKey))))
                {
                    if (throwIfZero) throw new Error(Const.MC8_1, t.GetTableName());
                    return default;
                }
                if (!t.GetByKey()) throw new Error(Const.MC8_1, t.GetTableName());
                ThrowIfCompanyIdNotValid(t);
                return t;
            }

            public static void ThrowIfCompanyIdNotValid<TEntity>(TEntity t) where TEntity : IModelBase
            {
                if (t.Is<ICompanyValidate>() && !IsValidCompanyIdWithCurrentUser(t.As<ICompanyValidate>().CompanyId)) throw new Error(Const.MC8_1, t.GetTableName());
            }
        }

        public static string UserEncryt => new Encryt
        {
            UserId_1    = Session.IAccountInfo.UserLogin1.UserId,
            CompanyId_1 = Session.IAccountInfo.UserLogin1.CompanyId,
            UserId_2    = Session.IAccountInfo.UserLogin2 == null ? 0 : Session.IAccountInfo.UserLogin2.UserId,
            CompanyId_2 = Session.IAccountInfo.UserLogin2 == null ? 0 : Session.IAccountInfo.UserLogin2.CompanyId,
            SessionType = Session.SessionType
        }.SerializeToString();
        public static bool IsValidSession(string session)
        {
            var isLoging = Session.IsLoging;
            if (!isLoging) return false;

            if (session.IsNull()) return true;
            var encryt = session.Deserialize<Encryt>();

            var userId_2 = Session.IAccountInfo.UserLogin2 == null ? 0 : Session.IAccountInfo.UserLogin2.UserId;
            var companyId_2 = Session.IAccountInfo.UserLogin2 == null ? 0 : Session.IAccountInfo.UserLogin2.CompanyId;

            return encryt.SessionType == Session.SessionType &&
                encryt.UserId_1       == Session.IAccountInfo.UserLogin1.UserId &&
                encryt.CompanyId_1    == Session.IAccountInfo.UserLogin1.CompanyId &&
                encryt.UserId_2       == userId_2 &&
                encryt.CompanyId_2    == companyId_2;
        }

        public class Encryt
        {
            [PropertyIndex(Index = 0)] public int         UserId_1    { set; get; }
            [PropertyIndex(Index = 1)] public int         CompanyId_1 { set; get; }
            [PropertyIndex(Index = 2)] public int         UserId_2    { set; get; }
            [PropertyIndex(Index = 3)] public int         CompanyId_2 { set; get; }
            [PropertyIndex(Index = 4)] public SessionType SessionType { set; get; }
        }
    }
}