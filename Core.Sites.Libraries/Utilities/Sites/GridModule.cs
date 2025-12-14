using Core.Business;
using Core.Business.Entities;
using Core.Business.Services;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.Attributes;
using Core.DataBase.ADOProvider.ShSqlCommand;
using Core.Extensions;
using Core.Reflectors;
using Core.Sites.Libraries.Business;
using Core.Sites.Libraries.Helpers;
using Core.Types;
using Core.Utility;
using Core.Web;
using Core.Web.WebBase;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
namespace Core.Sites.Libraries.Utilities.Sites
{
    public abstract class GridModule<TEntity, TQuery> : GridModule<TEntity, TQuery, DataDelete<TEntity>> where TQuery : IQueryBase, new() where TEntity : class, IModelBase, IModel<int>, new() { }    
    public abstract class GridModule<TEntity, TQuery, TDataDelete>: GridModule    <TEntity, TEntity, TQuery, TDataDelete>       
        where TQuery      : IQueryBase, new() where TEntity : class, IModelBase, IModel<int> , new()
        where TDataDelete : DataDelete<TEntity>, new()
    { }

    public abstract class GridModuleItem<TItem, TEntity, TQuery> : GridModule<TItem, TEntity, TQuery, DataDelete<TEntity>> where TQuery : IQueryBase, new() where TEntity : class, IModelBase, IModel<int>, new() { }    
    public abstract class GridModule<TItem, TEntity, TQuery, TDataDelete> : GridModuleBase<TItem  , TEntity, TQuery, int, TDataDelete>  
        where TQuery : IQueryBase, new() where TEntity : class, IModelBase, IModel<int> , new()
        where TDataDelete : DataDelete<TEntity>, new()
    { }

    public abstract class GridModuleBase<TEntity, TQuery, TKey> : GridModuleBase<TEntity, TQuery, TKey, DataDelete<TEntity>> where TQuery : IQueryBase, new() where TEntity : class, IModelBase, IModel<TKey>, new() { }    
    public abstract class GridModuleBase<TEntity, TQuery, TKey, TDataDelete>  : GridModuleBase<TEntity, TEntity, TQuery, TKey, TDataDelete> 
        where TQuery      : IQueryBase, new() where TEntity : class, IModelBase, IModel<TKey>, new()
        where TDataDelete : DataDelete<TEntity>, new()
    { }

    public abstract class GridModuleBaseItem<TItem, TEntity, TQuery, TKey> : GridModuleBase<TItem, TEntity, TQuery, TKey, DataDelete<TEntity>> where TQuery : IQueryBase, new() where TEntity : class, IModelBase, IModel<TKey>, new() { }
    public abstract class GridModuleBase<TItem, TEntity, TQuery, TKey, TDataDelete> : GridModuleBase<TItem, TQuery> 
        where TQuery      : IQueryBase, new() where TEntity : class, IModelBase, IModel<TKey>, new()
        where TDataDelete : DataDelete<TEntity>, new()
    {
        private TSqlBuilder sqlBuilder = null;
        protected TSqlBuilder SqlBuilder
        {
            get
            {
                if (sqlBuilder == null) sqlBuilder = TSqlBuilderCache.Inst[typeof(TEntity)];
                return sqlBuilder;
            }
        }

        sealed protected override void OnEndInitData()
        {
            SqlBuilder?.TableInfo?.Set("TableInfo");
            SqlBuilder?.FieldPKs?.FirstOrDefault()?.FieldName?.Set("FieldKey");
        }

        public ManageModulePersAttribute Pers { private set; get; }
        public GridModuleBase() => Pers = ManageModulePersAttribute.Get(BaseType);

        public void Delete(TKey key)
        {
            TEntity entity = null;

            ShTransaction.Do<MainDb.Service>(service =>
            {
                entity = PortalContext.CurrentUser.Get<TEntity, TKey>(key, service);
                entity.SetDataBaseService(service);
                entity.ThrownIfUsedWhenDelete();

                var dataDelete = new TDataDelete { Entity = entity, Service = service };

                ValidateDelete(dataDelete);
                Delete        (dataDelete);
                AfterDelete   (dataDelete);
            });

            var logEntities = new List<LogEntity> { };
            BuildLogWhenDelete(entity, logEntities);
            LogEntityHelper.Save(entity.GetTableId(), entity.Key, logEntities, false);
            this.AlertActionOk($"{"Xóa".Translate()} {SqlBuilder?.TableInfo?.Name}");
        }

        protected virtual void ValidateDelete(TDataDelete data) { }
        protected virtual void Delete        (TDataDelete data) { data.Entity.Delete(); }
        protected virtual void AfterDelete   (TDataDelete data) { }

        protected void BuildLogWhenDelete(TEntity deleted, List<LogEntity> logEntities) => logEntities.Add(LogEntity.LogEntityDelete(deleted));
        public virtual void UpdateBit(TKey key, string field, bool value)
        {
            var entity = Get<TEntity, TKey>(key);
            BeforeUpdateBit(entity);
            entity.SetValueToProperty(field, value);
            entity.Update(field);
        }
        protected virtual void BeforeUpdateBit(TEntity entity) { }

        public class DataDeleteBase : DataDelete<TEntity> { }
    }

    public class DataDelete<TEntity>
    {
        public TEntity          Entity  { get; set; }
        public IDataBaseService Service { set; get; }
    }

    [Module]
    public abstract class GridModuleBase<TItem, TQuery> : PortalModule<TItem> where TQuery : IQueryBase, new()
    {
        public void LoadData()
        {
            var query = CreateQuery();

            query.Prepair();
            query.GetData().Set("List");
            query.GetDataSummary().Set("Summary");
        }

        public TQuery CreateQuery()
        {
            var query = GetQuery();
            PortalContext.CurrentUser.CheckAndResetCompanyId(query);

            if (query.Is<IQueryFilterUBD>())
                query.As<IQueryFilterUBD>().FillFilterOrg();

            OnCreateQuery(query);

            return query;
        }

        protected virtual void OnCreateQuery(TQuery query) { }
        private TQuery GetQuery()
        {
            var body = Convert.ToString(Web.WebBase.Context.Get<string>("JsonPost"));
            if (body.IsNull()) return new TQuery { };
            return JsonConvert.DeserializeObject<TQuery>(body);
        }
        protected override string ModuleBase => "ModuleGrid";
    }

    public abstract class SFormEdit<TEntity, TDataSave> : FormEditBase<TEntity, TDataSave, StwId> where TEntity : IModelBase, IModel<StwId>, new() where TDataSave : DataSave<TEntity>, new() { }
    public abstract class SFormEdit<TEntity>            : SFormEdit<TEntity, DataSave<TEntity>>   where TEntity : IModelBase, IModel<StwId>, new() { }

    public abstract class FormEdit<TEntity, TDataSave> : FormEditBase<TEntity, TDataSave, int> where TEntity : IModelBase, IModel<int>, new() where TDataSave : DataSave<TEntity>, new() { }
    public abstract class FormEdit<TEntity>            : FormEdit<TEntity, DataSave<TEntity>>  where TEntity : IModelBase, IModel<int>, new() { }

    [Module]
    public abstract class FormEditBase<TEntity, TDataSave, TKey> : PortalModule<TEntity> 
        where TEntity  : IModelBase, IModel<TKey>, new()
        where TDataSave: DataSave<TEntity>, new()
    {
        private TSqlBuilder sqlBuilder = null;
        protected TSqlBuilder SqlBuilder
        {
            get
            {
                if (sqlBuilder == null) sqlBuilder = TSqlBuilderCache.Inst[typeof(TEntity)];
                return sqlBuilder;
            }
        }

        sealed protected override void OnEndInitData()
        {
            SqlBuilder?.TableInfo?.Set("TableInfo");
            SqlBuilder?.FieldPKs?.FirstOrDefault()?.FieldName?.Set("FieldKey");
        }

        public TKey Key { set; get; }

        private ManageModulePersAttribute pers = null;
        public ManageModulePersAttribute Pers
        {
            get
            {
                if (pers == null)
                {
                    var module   = (CoreQuery == null ? GetType() : BaseType).Name.Replace("_FormEdit", string.Empty);
                    var pathItem = PortalContext.PathItems.TryGet(module);
                    pers         = ManageModulePersAttribute.Get(pathItem.Type);
                }
                return pers;
            }
        }

        private object defaultOfKey = null;
        public object DefaultOfKey
        {
            get 
            {
                if (defaultOfKey == null)                
                    defaultOfKey = Activator.CreateInstance<TKey>();
                return defaultOfKey; 
            }
        }

        sealed protected override void OnInitData()
        {
            ThrowIfNotPer(Key);
            if (!Equals(Key, DefaultOfKey))
            {
                Entity = Get<TEntity, TKey>(Key);
                WhenEdit();
            }
            else BuildEntityNew();

            OnInit();
        }

        protected virtual void OnInit() { }

        private void BuildEntityNew()
        {
            Entity = new TEntity { };

            if (Entity.Is<ICompanyValidate>() && Entity.As<ICompanyValidate>().CompanyId == 0) Entity.As<ICompanyValidate>().CompanyId = PortalContext.CurrentUser.CurrentCompanyId;
            if (Entity.Is<IOrgEntityBranch>() || Entity.Is<IOrgEntityDepartment>())
            {
                var jobTitle = PortalContext.CurrentUser.JobTitle;

                Entity.As<IOrgEntityBranch>    (ob => ob.CompanyBranchId = jobTitle.CompanyBranchId);
                Entity.As<IOrgEntityDepartment>(od => od.DepartmentId    = jobTitle.DepartmentId   );
            }

            CreateNew(this.ParseTo<TEntity>());
        }

        protected virtual void CreateNew(TEntity t) { }
        protected virtual void WhenEdit()           { }

        protected virtual bool UseTransactionInSave => true;
        public event Action<TDataSave>      BeforeSave;
        public event Action<TDataSave>      AfterSave;
        public event Func<IDataBaseService> OnGetService;

        private void ThrowIfNotPer(TKey key)
        {
            if (!Equals(key, DefaultOfKey))
            {
                if (!HasPers(Pers.Edit)) Throw.CannotDoBecauseHasnotPer($"{"Chỉnh sửa".Translate()} {SqlBuilder?.TableInfo?.Name}");
            }
            else
            {
                if (!HasPers(Pers.Add)) Throw.CannotDoBecauseHasnotPer($"{"Thêm mới".Translate()} {SqlBuilder?.TableInfo?.Name}");
            }
        }

        protected virtual IDataBaseService GetService()
        {
            if (OnGetService != null) return OnGetService();
            return Entity.GetDataBaseService();
        }

        public void Save() => DoSave();
        public void DoSave(IDataBaseService service = null)
        {
            Entity = this.ParseParamTo<TEntity>(true);
            ThrowIfNotPer(Entity.Key);

            if (service == null && UseTransactionInSave) service = GetService();

            bool isOkSave = true;
            var saveMode  = this.Query<SaveMode>("SaveMode");

            TDataSave data = null;

            try
            {
                service?.BeginTransaction();
                Entity.SetDataBaseService(service);

                data = new TDataSave
                {
                    Service     = service,
                    LogEntities = new List<LogEntity> { },
                    Entity      = Entity
                };

                if (!Equals(Entity.Key, DefaultOfKey))
                    data.Old = Get<TEntity, TKey>(Entity.Key, true, service);

                if (Entity.Is<ICompanyValidate>())
                {
                    var tc = Entity  .As<ICompanyValidate>();
                    var oc = data.Old.As<ICompanyValidate>();

                    if (tc.CompanyId == 0)
                        tc.CompanyId = data.Old == null ? PortalContext.CurrentUser.CurrentCompanyId : oc.CompanyId;

                    PortalContext.CurrentUser.ThrowIfCompanyIdNotValidWithUserCurrent(tc.CompanyId, string.Empty);
                    if (data.Old != null)
                    {
                        PortalContext.CurrentUser.ThrowIfCompanyIdNotValidWithUserCurrent(oc.CompanyId, string.Empty);
                        if (oc.CompanyId != tc.CompanyId)
                        {
                            if (!PortalContext.CurrentUser.IsCompanyAdmin) throw new ErrorMessageException(Const.MS89);
                            Entity.ThrownIfUsedWhenUpdate();
                        }
                    }
                }
                if (Entity.Is<IVersion>())
                {
                    if (data.Old != null)
                    {
                        if (Entity.As<IVersion>().Version != data.Old.As<IVersion>().Version) throw new ErrorMessageException(Const.CORE_16);
                        Entity.As<IVersion>().Version++;
                    }
                }
                if (Entity.Is<IAuthor>())
                {
                    var author = Entity.As<IAuthor>();
                    if (Equals(Entity.Key, DefaultOfKey))
                    {
                        author.CreatedDate     = author.UpdatedDate     = Stw.DateNow;
                        author.CreatedByUserId = author.UpdatedByUserId = PortalContext.CurrentUser.User.UserId;

                        if (Entity.Is<IAuthorBySession>())
                        {
                            var authorBySession            = Entity.As<IAuthorBySession>();
                            authorBySession.CreatedSession = authorBySession.UpdatedBySession = PortalContext.Session.SessionType;
                        }
                    }
                    else
                    {
                        author.UpdatedDate     = Stw.DateNow;
                        author.UpdatedByUserId = PortalContext.CurrentUser.User.UserId;

                        data.Old.As<IAuthor>(oldAuthor => 
                        {
                            author.CreatedDate     = oldAuthor.CreatedDate;
                            author.CreatedByUserId = oldAuthor.UpdatedByUserId;
                        });

                        if (Entity.Is<IAuthorBySession>())
                        {
                            var authorBySession = Entity.As<IAuthorBySession>();
                            authorBySession.UpdatedBySession = PortalContext.Session.SessionType;
                            if (authorBySession.CreatedSession == null || authorBySession.CreatedSession == SessionType.Unknown) authorBySession.CreatedSession = PortalContext.Session.SessionType;
                        }
                    }
                }

                PortalContext.Session.ThrowIfObjectIdNotValid(Entity);
                PortalContext.Session.ThrowIfObjectIdNotValid(data.Old);

                SaveInTransaction(data);
            }
            catch (Exception ex)
            {
                isOkSave = false;
                throw ex;
            }
            finally
            {
                service?.Commit(isOkSave);
            }

            if (!isOkSave) return;

            BuildLogWhenSave(data);
            LogEntityHelper.Save(data.Entity.GetTableId(), data.Entity.Key, data.LogEntities, true);
            this.AlertActionOk("Lưu {0}".Translate(SqlBuilder?.TableInfo?.Name));

            //
            if (Entity.Is<IAuthorName>()) Entity.As<IAuthorName>(e => 
            {
                e.UpdatedByUserName = PortalContext.CurrentUser.User.UserName;
                // if (data.Old == null) e.CreatedByUserName = PortalContext.CurrentUser.User.UserName;
                // else                  e.CreatedByUserName = Get<User>(data.Old.As<IAuthor>().CreatedByUserId ?? 0).UserName;
            });
            //

            switch (saveMode)
            {
                case SaveMode.Normal         : Entity.Set("Entity");                                                                                       break;
                case SaveMode.SaveAndNew     : Entity.Set("Entity"); data.Service = null; BuildEntityNew(); WhenSaveAndNew(data); Entity.Set("NewEntity"); break;
                case SaveMode.SaveAndContinue: Entity.Set("Entity"); data.Service = null; WhenSaveAndContinue(data);                                       break;
            }
        }
        protected void SaveInTransaction(TDataSave data)
        {
            Entity.SetDataBaseService(data.Service);
            BeforeSave?.Invoke(data);
            OnBeforeSave(data);            
            Entity.Upsert();
            AfterSave?.Invoke(data);
            OnAfterSave(data);
        }

        protected virtual void OnBeforeSave(TDataSave data) { }
        protected virtual void OnAfterSave (TDataSave data) { }
        protected void BuildLogWhenSave(TDataSave data) => data.LogEntities.Insert(0, LogEntity.LogEntityChange(data.Entity, data.Old));
        
        protected virtual void WhenSaveAndContinue(TDataSave data) { }
        protected virtual void WhenSaveAndNew     (TDataSave data) { }

        public enum SaveMode : byte
        {
            Normal          = 0,
            SaveAndNew      = 1,
            SaveAndContinue = 2
        }
        public void Refresh()
        {
            Key = this.Query<TKey>("Key");
            OnInitData();
            Entity.Set("Entity");
        }

        public class DataSaveBase : DataSave<TEntity> { }

        private List<string> HiddenFields { set; get; }
        protected void Hidden(params Expression<Func<TEntity, object>>[] exs)
        {
            if (HiddenFields == null) HiddenFields = new List<string> { };
            HiddenFields.AddRange(exs.Select(ex => ex.GetName()));
        }
        protected override string ExtendHtml()
        {
            if (Entity is IVersion)
            {
                if (HiddenFields == null) HiddenFields = new List<string> { };
                HiddenFields.Add(nameof(IVersion.Version));
            }

            if (HiddenFields.ListEmpty()) return string.Empty;

            return $"<div hidden data-form='hidden-field'>{HiddenFields.JoinString()}</div>";
        }

        protected override string ModuleBase => "ModuleGrid_FormEdit";
    }
    public abstract class FormEditBase<TEntity, TKey> : FormEditBase<TEntity, DataSave<TEntity>, TKey> where TEntity : IModelBase, IModel<TKey>, new() { }    

    public class DataSave<TEntity>
    {
        public TEntity          Entity      { get; set; }
        public TEntity          Old         { set; get; }
        public IDataBaseService Service     { set; get; }
        public List<LogEntity>  LogEntities { set; get; }
    }
    public class ManageModulePersAttribute : Attribute
    {
        public int Add    { set; get; }
        public int Edit   { set; get; }
        public int Delete { set; get; }
        public int Export { set; get; }

        public static ManageModulePersAttribute Empty = new ManageModulePersAttribute {  };
        public static ManageModulePersAttribute Get(Type type) => ReflectAttribute<Type, ManageModulePersAttribute>.Inst[type] ?? Empty;
    }
}