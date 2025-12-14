using Core.Attributes;
using Core.Business.Entities;
using Core.DataBase.ADOProvider;
using Core.DataBase.ADOProvider.ShSqlCommand;
using Core.Extensions;
using Core.Types;
using Core.Utility;
using Core.Web.WebBase;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using SType = System.Type;
namespace Core.Business.Services
{
    public interface IQuery<TEntity> : IQuery
    {
        int    CompanyId { set; get; }
        string KeySearch { set; get; }
        TEntity GetFirst();
        IQuery<TEntity> On(Action<IWhere<TEntity>> onBuilder);
        IQuery<TEntity> On<T>(Action<IWhere<T>> onBuilder);

        IJoinHelper<T, TEntity> Join<T>(string alias);
        IJoinHelper<T, TEntity> Join<T>(string alias, Expression<Func<TEntity, object>> keyJoin);
        IJoinHelper<T, TEntity> Join<T, TT>(string alias, Expression<Func<TT, object>> keyJoin);

        IJoinHelper<T, TEntity> Join<T>();
        IJoinHelper<T, TEntity> Join<T>(Expression<Func<TEntity, object>> keyJoin);
        IJoinHelper<T, TEntity> Join<T, TT>(Expression<Func<TT, object>> keyJoin);

        event Action Building;
        event Action BeforeBuilding;
    }

    public interface IQuery 
    {
        TDto GetFirst<TDto>() where TDto : class, new();
    }

    #region Mở rộng cho Synfusion
    public class SortInfo
    {
        [JsonProperty("name")]      public string Name      { get; set; }
        [JsonProperty("direction")] public string Direction { get; set; }
    }
    #endregion

    public class Query<TEntity> : QueryBase<TEntity>.Module, ISourceUpdateSet<TEntity>, IQueryParent, IQueryParent<TEntity>, IQuery<TEntity> where TEntity : ModelBase, new()
    {
        public Query() => Sql = new QueryHelper<TEntity> { QueryParent = this };

                                 public IDataBaseService          Service   {         set; get; }
                                 public virtual int               CompanyId {         set; get; }
                                 public QueryHelper<TEntity>      Sql       { private set; get; }
                                 public string                    SqlQuery  { private set; get; }
                                 public int                       PageIndex {         set; get; }
                                                                                      
                                 public int                       MaxDop    {         set; get; }
                                 public int                       Fast      {         set; get; }
                                 public bool                      Cache     {         set; get; }
                                 public bool                      SelectAll {         set; get; }
                                 public bool                      Distinct  {         set; get; }

        #region Mở rộng cho Syncfusion Grid
        [JsonProperty("sorted")] public List<SortInfo>            Sorted    {         set; get; }
        #endregion

        #region Join
        public IJoinHelper<T, TEntity> Join<T>(string alias)                                            => Sql.Join<T>(alias);
        public IJoinHelper<T, TEntity> Join<T>(string alias, Expression<Func<TEntity, object>> keyJoin) => Sql.Join<T>(alias).Key(keyJoin);
        public IJoinHelper<T, TEntity> Join<T, TT>(string alias, Expression<Func<TT, object>> keyJoin)  => Sql.Join<T>(alias).Key(keyJoin);

        public IJoinHelper<T, TEntity> Join<T>()                                          => Join<T>(string.Empty);
        public IJoinHelper<T, TEntity> Join<T>(Expression<Func<TEntity, object>> keyJoin) => Join<T>(string.Empty).Key(keyJoin);
        public IJoinHelper<T, TEntity> Join<T, TT>(Expression<Func<TT, object>> keyJoin)  => Join<T>(string.Empty).Key(keyJoin);

        public IJoinHelper<T, TEntity> JoinLeft<T>(string alias)                                            => Join<T>(alias).Left();
        public IJoinHelper<T, TEntity> JoinLeft<T>(string alias, Expression<Func<TEntity, object>> keyJoin) => JoinLeft<T>(alias).Key(keyJoin);
        public IJoinHelper<T, TEntity> JoinLeft<T, TT>(string alias, Expression<Func<TT, object>> keyJoin)  => JoinLeft<T>(alias).Key(keyJoin);

        public IJoinHelper<T, TEntity> JoinLeft<T>()                                          => JoinLeft<T>(string.Empty);
        public IJoinHelper<T, TEntity> JoinLeft<T>(Expression<Func<TEntity, object>> keyJoin) => JoinLeft<T>().Key(keyJoin);
        public IJoinHelper<T, TEntity> JoinLeft<T, TT>(Expression<Func<TT, object>> keyJoin)  => JoinLeft<T>().Key(keyJoin);

        public IJoinHelper<T, TEntity> JoinRight<T>(string alias)                                            => Join<T>(alias).Right();
        public IJoinHelper<T, TEntity> JoinRight<T>(string alias, Expression<Func<TEntity, object>> keyJoin) => JoinRight<T>(alias).Key(keyJoin);
        public IJoinHelper<T, TEntity> JoinRight<T, TT>(string alias, Expression<Func<TT, object>> keyJoin)  => JoinRight<T>(alias).Key(keyJoin);

        public IJoinHelper<T, TEntity> JoinRight<T>()                                          => JoinRight<T>(string.Empty);
        public IJoinHelper<T, TEntity> JoinRight<T>(Expression<Func<TEntity, object>> keyJoin) => JoinRight<T>().Key(keyJoin);
        public IJoinHelper<T, TEntity> JoinRight<T, TT>(Expression<Func<TT, object>> keyJoin)  => JoinRight<T>().Key(keyJoin);
        #endregion
        #region Join Sub
        public IJoinHelper<T, TEntity> Join<T, TSource>    (string alias, Action<TSource> aSource)                                            where TSource : class, IQueryParent, new() => Sql.Join<T, TSource>(alias).SubData(aSource);
        public IJoinHelper<T, TEntity> Join<T, TSource>    (string alias, Expression<Func<TEntity, object>> keyJoin, Action<TSource> aSource) where TSource : class, IQueryParent, new() => Sql.Join<T, TSource>(alias).SubData(aSource).Key(keyJoin);
        public IJoinHelper<T, TEntity> Join<T, TT, TSource>(string alias, Expression<Func<TT, object>> keyJoin, Action<TSource> aSource)      where TSource : class, IQueryParent, new() => Sql.Join<T, TSource>(alias).SubData(aSource).Key(keyJoin);

        public IJoinHelper<T, TEntity> Join<T, TSource>    (Action<TSource> aSource)                                                          where TSource : class, IQueryParent, new() => Join<T, TSource>(string.Empty, aSource);
        public IJoinHelper<T, TEntity> Join<T, TSource>    (Expression<Func<TEntity, object>> keyJoin, Action<TSource> aSource)               where TSource : class, IQueryParent, new() => Join<T, TSource>(string.Empty, aSource).Key(keyJoin);
        public IJoinHelper<T, TEntity> Join<T, TT, TSource>(Expression<Func<TT, object>> keyJoin, Action<TSource> aSource)                    where TSource : class, IQueryParent, new() => Join<T, TSource>(string.Empty, aSource).Key(keyJoin);

        public IJoinHelper<T, TEntity> JoinLeft<T, TSource>    (string alias, Action<TSource> aSource)                                            where TSource : class, IQueryParent, new() => Join<T, TSource>(alias, aSource).Left();
        public IJoinHelper<T, TEntity> JoinLeft<T, TSource>    (string alias, Expression<Func<TEntity, object>> keyJoin, Action<TSource> aSource) where TSource : class, IQueryParent, new() => JoinLeft<T, TSource>(alias, aSource).Key(keyJoin);
        public IJoinHelper<T, TEntity> JoinLeft<T, TT, TSource>(string alias, Expression<Func<TT, object>> keyJoin, Action<TSource> aSource)      where TSource : class, IQueryParent, new() => JoinLeft<T, TSource>(alias, aSource).Key(keyJoin);

        public IJoinHelper<T, TEntity> JoinLeft<T, TSource>    (Action<TSource> aSource)                                            where TSource : class, IQueryParent, new() => JoinLeft<T, TSource>(string.Empty, aSource);
        public IJoinHelper<T, TEntity> JoinLeft<T, TSource>    (Expression<Func<TEntity, object>> keyJoin, Action<TSource> aSource) where TSource : class, IQueryParent, new() => JoinLeft<T, TSource>(aSource).Key(keyJoin);
        public IJoinHelper<T, TEntity> JoinLeft<T, TT, TSource>(Expression<Func<TT, object>> keyJoin, Action<TSource> aSource)      where TSource : class, IQueryParent, new() => JoinLeft<T, TSource>(aSource).Key(keyJoin);

        public IJoinHelper<T, TEntity> JoinRight<T, TSource>    (string alias, Action<TSource> aSource)                                            where TSource : class, IQueryParent, new() => Join<T, TSource>(alias, aSource).Right();
        public IJoinHelper<T, TEntity> JoinRight<T, TSource>    (string alias, Expression<Func<TEntity, object>> keyJoin, Action<TSource> aSource) where TSource : class, IQueryParent, new() => JoinRight<T, TSource>(alias, aSource).Key(keyJoin);
        public IJoinHelper<T, TEntity> JoinRight<T, TT, TSource>(string alias, Expression<Func<TT, object>> keyJoin, Action<TSource> aSource)      where TSource : class, IQueryParent, new() => JoinRight<T, TSource>(alias, aSource).Key(keyJoin);

        public IJoinHelper<T, TEntity> JoinRight<T, TSource>    (Action<TSource> aSource)                                            where TSource : class, IQueryParent, new() => JoinRight<T, TSource>(string.Empty, aSource);
        public IJoinHelper<T, TEntity> JoinRight<T, TSource>    (Expression<Func<TEntity, object>> keyJoin, Action<TSource> aSource) where TSource : class, IQueryParent, new() => JoinRight<T, TSource>(aSource).Key(keyJoin);
        public IJoinHelper<T, TEntity> JoinRight<T, TT, TSource>(Expression<Func<TT, object>> keyJoin, Action<TSource> aSource)      where TSource : class, IQueryParent, new() => JoinRight<T, TSource>(aSource).Key(keyJoin);
        #endregion
        #region FieldSearch
        #endregion
        #region Where
        public Query<TEntity> Where(string where) { Sql.Wheres.Add(where); return this; }
        public string Where(string field, DateTime? from, DateTime? to)
        {
            if (from == null && to == null) return string.Empty;
            if (from == null && to != null) return $"{field} <= '{to:yyyy-MM-dd HH:mm:ss}'";
            if (from != null && to == null) return $"{field} >= '{from:yyyy-MM-dd HH:mm:ss}'";
            return $"{field} >= '{from:yyyy-MM-dd HH:mm:ss}' AND {field} <= '{to:yyyy-MM-dd HH:mm:ss}'";
        }

        public Query<TEntity> On(Action<IWhere<TEntity>> onBuilder) => On<TEntity>(onBuilder);
        public Query<TEntity> On<T>(Action<IWhere<T>> onBuilder)
        {
            var builder = new Where<T>();
            onBuilder(builder);
            var where = builder.ToString();
            if (where.IsNotNull()) Sql.Wheres.Add(where);
            return this;
        }
        IQuery<TEntity> IQuery<TEntity>.On<T>(Action<IWhere<T>> onBuilder)    => On(onBuilder);
        IQuery<TEntity> IQuery<TEntity>.On(Action<IWhere<TEntity>> onBuilder) => On<TEntity>(onBuilder);
        #endregion

        public Query<TEntity> AddParam(string @param, object value) { Sql.Param[param] = value; return this; }
        #region FieldSearch
        public Query<TEntity> FieldSearch(string fieldSearch) { Sql.AddFieldSearch(fieldSearch); return this; }
        public Query<TEntity> FieldSearch(params Expression<Func<TEntity, object>>[] exs) { exs.ForEach(ex => FieldSearch($"e.{ex.GetName()}")); return this; }
        public Query<TEntity> FieldSearch<TE>(params Expression<Func<TE, object>>[] exs) { exs.ForEach(ex => FieldSearch($"{ex.GetVariableName()}.{ex.GetName()}")); return this; }
        public Query<TEntity> FieldSearch<TE>(string alias = "e") where TE : ModelBase, new() { Sql.AddFieldSearchs( Singleton<TE>.Inst.GetFieldByFieldSearchs().Select(f => $"{alias}.{f.FieldName}")); return this; }
        #endregion

        public Query<TEntity> Sum<TE>(params Expression<Func<TE, object>>[] exs) { exs.ForEach(ex => Sql.AddSumField($"SUM({ex.GetVariableName()}.{ex.GetName()}) {ex.GetName()}")); return this; }
        public Query<TEntity> Sum<TE>(Expression<Func<TE, object>> ex, string alias) { Sql.AddSumField($"SUM({ex.GetVariableName()}.{ex.GetName()}) {alias}"); return this; }
        public Query<TEntity> SumE<TE>(Expression<Func<TE, object>> ex, Expression<Func<TEntity, object>> alias) { Sql.AddSumField($"SUM({ex.GetVariableName()}.{ex.GetName()}) {alias.GetName()}"); return this; }

        protected virtual void OnBeforePrepair() { }
        protected sealed override void PrepairHelper()
        {
            if (!Sorted.ListEmpty())
            {
                FieldOrder = Sorted[0].Name;
                Dir        = Sorted[0].Direction == "Ascending" ? Const.ASC : Const.DESC;
            }    

            OnBeforePrepair();
            condition = Condition;
            if (condition)
            {
                if (PageIndex > 0)
                {
                    if (Length == 0) Length = 10;
                    Start = (PageIndex - 1) * Length;
                }

                Sql.Prepair();
            } 
        }
        protected virtual bool Condition => true;
        private bool condition = false;
        public event Action Building;
        public event Action BeforeBuilding;

        protected void ResetCondition(bool condition) => this.condition = condition;

        protected virtual void OnBeforeBuilding() { }
        protected virtual void OnBuilding()       { }
        void IQueryParent.BeforeBuilding() { OnBeforeBuilding(); BeforeBuilding?.Invoke(); }
        void IQueryParent.AfterBuilding() { OnBuilding(); Building?.Invoke(); }

        protected override List<TEntity> GetEntities()
        {
            if (!condition) return new List<TEntity> { };
            var db = Service == null ? User.Db.Inst : User.Db.New.InService(Service);
            SqlQuery = GetSqlGetData();
            return db.ExeSqlCastToList<TEntity>(SqlQuery, Sql.Param).ToList();
        }

        public string BuildSqlQuery()
        {
            PrepairHelper();
            return condition ? GetSqlGetData() : string.Empty;            
        }

        public IEnumerable<TDto>    Cast<TDto>() where TDto : class, new()
        {
            PrepairHelper();
            if (!condition) return Enumerable.Empty<TDto>();
            var db = Service == null ? User.Db.Inst : User.Db.New.InService(Service);
            SqlQuery = GetSqlGetData();
            return db.ExeSqlCastToList<TDto>(SqlQuery, Sql.Param);
        }
        public IEnumerable<TEntity> Cast() => Cast<TEntity>();
        public List<TDto>           Get<TDto>()      where TDto : class, new() => Cast<TDto>().ToList();
        public TDto                 GetFirst<TDto>() where TDto : class, new() { Length = 1; return Get<TDto>().FirstOrDefault(); }

        protected string GetSqlGetData()
        {
            FieldAlias fla = null;
            if (Sql.ExtendFieldSelect.IsNotNull())
            {
                var fieldAlias = FieldAlias.Get(Sql.ExtendFieldSelect);
                fla = fieldAlias.FirstOrDefault(fa => fa.Field == FieldOrder);
                if (fla != null) FieldOrder = fla.RootField;
            }
            return SqlBuilder.GetData(Distinct, SelectAll, Sql.Fields, KeySearch, Sql.TableName, Sql.FieldSearches, CompanyId, Singleton<TEntity>.Inst.Is<IAuthor>(), Start, Length, FieldOrder, Dir, fla != null ? fla.Alias : string.Empty, Sql.JoinString, Sql.Wheres, Sql.ExtendFieldSelect);
        }
        public string SqlGet
        {
            get
            {
                PrepairHelper();
                return GetSqlGetData();
            }
        }

        protected override int GetTotal()
        {
            if (!condition) return 0;
            var db = Service == null ? User.Db.Inst : User.Db.New.InService(Service);

            var sql = GetSqlDataSummary();
            return db.SelectSqlFirstValue<int>(sql, Sql.Param);
        }

        protected string GetSqlDataSummary() => SqlBuilder.GetDataCount(KeySearch, Sql.TableName, Sql.FieldSearches, Sql.SumFields, CompanyId, Sql.JoinString, Sql.Wheres);

        public int Delele(IDataBaseService service = null)
        {
            Sql.PrepairNoneQuery();
            if (!Condition) return -1;

            if (service == null) service = Service;
            var db = service == null ? User.Db.Inst : User.Db.New.InService(service);

            var sqlDelete = SqlBuilder.GetSqlDelete(KeySearch, Sql.TableName, Sql.FieldSearches, CompanyId, Sql.JoinString, Sql.Wheres);
            return db.ExeSqlNoneQuery(sqlDelete, Sql.Param);
        }
        public int Update(List<string> sets, IDataBaseService service = null)
        {
            Sql.PrepairNoneQuery();

            if (service == null) service = Service;
            var db = service == null ? User.Db.Inst : User.Db.New.InService(service);

            var sqlUpdate = SqlBuilder.GetSqlUpdate(KeySearch, Sql.TableName, Sql.FieldSearches, CompanyId, Sql.JoinString, Sql.Wheres, sets.JoinString(s => s));
            return db.ExeSqlNoneQuery(sqlUpdate, Sql.Param);
        }

        protected sealed override TEntity GetSummary()
        {
            if (!condition) return default;
            var sql = GetSqlDataSummary();
            var db = Service == null ? User.Db.Inst : User.Db.New.InService(Service);
            return db.ExeSqlCastToList<TEntity>(sql, Sql.Param).FirstOrDefault();
        }

        public IEnumerable<TSummary> SummaryCast<TSummary>(string select, string groupBy) where TSummary : new()
        {
            Sql.PrepairNoneQuery();

            //var sqlSummary = SqlBuilder.GetSqlSummary(KeySearch, Sql.TableName, Sql.FieldSearches, CompanyId, Sql.JoinString, Sql.Wheres, $"{select},{groupBy}", groupBy);
            var sqlSummary = SqlBuilder.GetSqlSummary(KeySearch, Sql.TableName, Sql.FieldSearches, CompanyId, Sql.JoinString, Sql.Wheres, $"{select}", groupBy); // Đợi làm Builder sau
            var db = Service == null ? User.Db.Inst : User.Db.New.InService(Service);

            return db.ExeSqlCastToList<TSummary>(sqlSummary, Sql.Param);
        }
        public IEnumerable<TEntity>  SummaryCast(string select, string groupBy)                              => SummaryCast<TEntity>(select, groupBy);
        public List<TSummary>        Summary<TSummary>(string select, string groupBy) where TSummary : new() => SummaryCast<TSummary>(select, groupBy).ToList();
        public List<TEntity>         Summary(string select, string groupBy)                                  => Summary<TEntity>(select, groupBy);

        public TEntity       GetFirstThrowIfNotExist() => GetFirst() ?? throw new Error(Const.MC8_1, Singleton<TEntity>.Inst.GetEntityName().Translate());
        public List<TEntity> GetListThrowIfNotExist()
        {
            var data = GetList();
            if (data.Count == 0) throw new Error(Const.MC8_1, Singleton<TEntity>.Inst.GetEntityName().Translate());            
            return data;
        }

        public ISourceUpdate<TEntity> Set<TValue>(Expression<Func<TEntity, TValue>> ex, TValue value)  => GetUpdater().Set(ex, value);
        public ISourceUpdate<TEntity> SetC<TValue>(Expression<Func<TEntity, TValue>> ex, TValue value) => GetUpdater().SetC(ex, value);
        public ISourceUpdate<TEntity> SetE(Expression<Func<TEntity, object>> ex, string value)         => GetUpdater().SetE(ex, value);        
        public ISourceUpdate<TEntity> Set<TEntityJoin>(Expression<Func<TEntity, object>> ex, Expression<Func<TEntity, object>> value) => GetUpdater().Set(ex, value);
        public ISourceUpdate<TEntity> GetUpdater() => new SourceUpdate<TEntity> { Source = this };

        public class ForCompany : Query<TEntity>, ICompanyNeedDefault { }
    }
    public interface IQueryParent
    {
        void BeforeBuilding();
        void AfterBuilding();
        int CompanyId    { set; get; }
        string KeySearch {      get; }
        string SqlGet    {      get; }
    }
    public interface IQueryParent<TEntity> where TEntity : ModelBase, new()
    {
        QueryHelper<TEntity> Sql { get; }
    }

    public class QueryHelper<TEntity> : IQueryHelper where TEntity : ModelBase, new()
    {
        public QueryHelper()
        {
            TableName    = Singleton<TEntity>.Inst.GetTableName();
            Fields       = Singleton<TEntity>.Inst.GetBuilder().Fields.Select(f => f.FieldName).ToList();
            FieldSearchs = Singleton<TEntity>.Inst.GetFieldByFieldSearchs().Select(f => f.FieldName).JoinString(f => $"e.{f}");
            SumFields    = Singleton<TEntity>.Inst.GetFieldByFieldOperatorAttribute();
        }

        public IQueryParent QueryParent { set; get; }

        public string       TableName       { private set; get; }
        public string       FieldSearchs    { private set; get; }
        public List<string> Fields          { private set; get; }
        public string       SumFields       { private set; get; }
        public string       FieldSearches   { private set; get; }

        public string JoinString { private set; get; }
        public List<string> Joins { private set; get; } = new List<string> { };
        public void Join(string join) => JoinHelpers.Add(new JoinStringHelper(this, join));
        private readonly List<IJoinHelper> JoinHelpers = new List<IJoinHelper> { };

        public IJoinHelper<T, TEntity> Join<T>(string alias)
        {
            var helper = new JoinHelper<T, TEntity>(this, alias);
            JoinHelpers.Add(helper);
            return helper;
        }
        public IJoinHelper<T, TEntity> Join<T>() => Join<T>(string.Empty);

        public IJoinSubHelper<T, TEntity, TSource> Join<T, TSource>(string alias) where TSource : class, IQueryParent, new()
        {
            var helper = new JoinSubHelper<T, TEntity, TSource>(this, alias);
            JoinHelpers.Add(helper);
            return helper;
        }
        public IJoinSubHelper<T, TEntity, TSource> Join<T, TSource>() where TSource : class, IQueryParent, new() => Join<T, TSource>();

        public List<string> Wheres { private set; get; } = new List<string> { };
        public void AddWhere(string where) => Wheres.Add(where);

        public string       ExtendFieldSelect  { private set; get; }
        public List<string> ExtendFieldSelects { private set; get; } = new List<string> { };
        public List<string> ExtendFieldSearchs { private set; get; } = new List<string> { };

        public void AddFieldSearch(string fieldSearch) => ExtendFieldSearchs.Add(fieldSearch);
        public void AddFieldSearchs(IEnumerable<string> fieldSearchs) => ExtendFieldSearchs.AddRange(fieldSearchs);

        public void AddSumField(string sumField) 
        {
            if (sumField.IsNull()) return;
            if (SumFields.IsNull()) SumFields = sumField;
            else SumFields += $",{sumField}";
        }

        public void Select(string extendFieldSelects) => ExtendFieldSelects.Add(extendFieldSelects);
        public Param Param { private set; get; }

        public void Prepair()
        {
            PrepairFirst();
            ExtendFieldSelects.Clear();
            ExtendFieldSearchs.Clear();

            BuildHelper();
            ExtendFieldSelect = ExtendFieldSelects.JoinString(f => f.Trim());
            FieldSearches = FieldSearchs;
            if (ExtendFieldSearchs.Count > 0) FieldSearches = $"{FieldSearches},{ExtendFieldSearchs.JoinString(f => f.Trim())}";
            JoinString = Joins.JoinString(j => j, " ");
        }

        private void PrepairFirst()
        {
            Param = new Param { };
            JoinHelpers.Clear();
            Joins.Clear();
            Wheres.Clear();
        }
        public void PrepairNoneQuery()
        {
            PrepairFirst();
            BuildHelper();
            JoinString = Joins.JoinString(j => j, " ");
        }
        private void BuildHelper()
        {
            QueryParent.BeforeBuilding();
            this.Build(QueryParent);
            QueryParent.AfterBuilding();

            JoinHelpers.ForEach(join => join.Build());
            JoinHelpers.Clear();

            if (QueryParent.KeySearch.IsNotNull())
                Param["KeySearch"] = $"%{QueryParent.KeySearch}%";
        }

        private class JoinSubHelper<T, TE, TSource> : JoinHelperBase<T, TE>, IJoinSubHelper<T, TE, TSource> where TSource : class, IQueryParent, new()
        {
            private readonly TSource sourceSub = null;

            public JoinSubHelper(IQueryHelper source, string alias) : base(source, alias) => sourceSub = new TSource { CompanyId = source.QueryParent.CompanyId };
            protected override string GetTable(TSqlBuilder builder) => $"({sourceSub.SqlGet})"; // Chỗ này sau có thể tùy biến là lấy theo select, hay select sum thì tùy. Nhưng trước tiên tạm thời Join được DataSource

            public IJoinSubHelper<T, TE, TSource> SubData(Action<TSource> aSource) { aSource(sourceSub); return this; }
        }

        private class JoinHelper<T, TE> : JoinHelperBase<T, TE>
        {
            public JoinHelper(IQueryHelper source, string alias) : base(source, alias) { }
            protected override string GetTable(TSqlBuilder builder) => builder.TableInfo.TableName;
        }

        private abstract class JoinHelperBase<T, TE> : IJoinHelper<T, TE>
        {
            private readonly IQueryHelper source;
            private readonly SType typeEntity;
            public string Alias { private set; get; }

            public List<string> ExtendSearchs { private set; get; } = new List<string> { };

            public JoinHelperBase(IQueryHelper source, string alias)
            {
                this.source = source;
                typeEntity = typeof(T);

                Alias = alias;
                if (Alias.IsNull()) Alias = $"t_{Singleton<Random>.Inst.Next(99999)}_{Singleton<Random>.Inst.Next(99999)}_{Stw.DateNow.Second}";
            }

            protected abstract string GetTable(TSqlBuilder builder);

            public string KeyRightJoin { private set; get; }

            public void Build()
            {
                var builder = TSqlBuilderCache.Inst[typeEntity];
                //var table = builder.TableInfo.TableName;
                var table = GetTable(builder);
                if (KeyRightJoin.IsNull())
                    KeyRightJoin = builder.FieldPKs.Count > 0 ? builder.FieldPKs.FirstOrDefault().FieldName : string.Empty;

                if (table.IsNull())        throw new ErrorMessageException(Const.CORE_1, typeEntity.Name);
                if (KeyRightJoin.IsNull()) throw new ErrorMessageException(Const.CORE_2, typeEntity.Name);
                if (KeyJoin_.IsNull()) KeyJoin_ = $"e.{KeyRightJoin}";
                else if (KeyJoin_.IndexOf('.') < 0) KeyJoin_ = $"e.{KeyJoin_}";

                var join = EnumHelper<JoinType, JoinTypeAttribute>.Inst.GetAttribute(JoinType).SynTax;
                    join = $"{join} {table} {Alias} ON {Alias}.{KeyRightJoin} = {KeyJoin_}";

                if (!Ons.ListEmpty()) join = $"{join} AND {Ons.JoinString(on => $"{Alias}.{on}", " AND ")}";

                source.Joins.Add(join);
                source.ExtendFieldSearchs.AddRange(ExtendSearchs);
            }

            public List<string> Ons { private set; get; }
            private string On 
            {
                set 
                {
                    if (Ons == null) Ons = new List<string> { };
                    Ons.Add(value);
                }
            }

            public JoinType JoinType { private set; get; } = JoinType.Inner;
            public IJoinHelper<T, TE> Inner() { JoinType = JoinType.Inner; return this; }
            public IJoinHelper<T, TE> Left()  { JoinType = JoinType.Left;  return this; }
            public IJoinHelper<T, TE> Right() { JoinType = JoinType.Right; return this; }

            public string KeyJoin_ { private set; get; }
            public IJoinHelper<T, TE> Key(string keyJoin) { KeyJoin_ = keyJoin; return this; }
            public IJoinHelper<T, TE> Key(Expression<Func<TE, object>> keyJoin) => Key(keyJoin.GetName());
            public IJoinHelper<T, TE> Key<TT>(Expression<Func<TT, object>> keyJoin) => Key($"{keyJoin.GetVariableName()}.{keyJoin.GetName()}");

            public IJoinHelper<T, TE> Search(params Expression<Func<T, object>>[] exs)
            {
                exs.ForEach(ex => ExtendSearchs.Add($"{Alias}.{ex.GetName()}"));
                return this;
            }
            public IJoinHelper<T, TE> Get(Expression<Func<T, object>> ex, string alias, bool canSearch = false)
            {
                var name = ex.GetName();
                source.ExtendFieldSelects.Add($"{Alias}.{name} {alias}");
                if (canSearch) ExtendSearchs.Add($"{Alias}.{name}");
                return this;
            }
            public IJoinHelper<T, TE> Get(Expression<Func<T, object>> ex, Expression<Func<TE, object>> alias, bool canSearch = false) => Get(ex, alias.GetName(), canSearch);
            public IJoinHelper<T, TE> Get(Expression<Func<T, object>> ex, bool canSearch = false) => Get(ex, string.Empty, canSearch);
            public IJoinHelper<T, TE> Gets(params Expression<Func<T, object>>[] exs)
            {
                exs.ForEach(ex => Get(ex));
                return this;
            }
            public IJoinHelper<T, TE> Gets(bool canSearch, params Expression<Func<T, object>>[] exs)
            {
                exs.ForEach(ex => Get(ex, canSearch));
                return this;
            }
            public IJoinHelper<T, TE> KeyE(Expression<Func<T, object>> keyE)
            {
                KeyRightJoin = keyE.GetName();
                return this;
            }

            IJoinHelper<T, TE> IJoinHelper<T, TE>.On(string on) { On = on; return this; }
            public IJoinHelper<T, TE> OnEqual<TValue>(Expression<Func<T, TValue>> ex, TValue value)
            {
                var typeValue = typeof(TValue);
                if (typeValue.IsEnum)
                {
                    if (Enum.GetUnderlyingType(typeValue) == typeof(int)) On = $"{ex.GetName()} = {value.As<int>()}";
                    else                                                  On = $"{ex.GetName()} = {value.As<byte>()}";
                }
                else
                {
                    if (typeValue == typeof(bool)) On = $"{ex.GetName()} = {(value.As<bool>() ? 1 : 0)}";                    
                    else On = $"{ex.GetName()} = {value}";
                }   
                
                return this;
            }
            public IJoinHelper<T, TE> OnEqual<TJ>(Expression<Func<T, object>> ex, Expression<Func<TJ, object>> tex)
            {
                On = $"{ex.GetName()} = {tex.GetVariableName()}.{tex.GetName()}";
                return this;
            }
        }
        private class JoinStringHelper : IJoinHelper
        {
            private readonly string joinString = string.Empty;
            private readonly IQueryHelper source;

            public JoinStringHelper(IQueryHelper source, string joinString)
            {
                this.source = source;
                this.joinString = joinString;
            }

            public void Build() => source.Joins.Add(joinString);
        }
    }
    public interface IQueryHelper
    {
        List<string> Wheres             {      get; }
        List<string> Joins              {      get; }
        List<string> ExtendFieldSelects {      get; }
        List<string> ExtendFieldSearchs {      get; }
        Param        Param              {      get; }
        IQueryParent QueryParent        { set; get; }
    }
    public abstract class Where : Attribute
    {
        public string Alias { set; get; } = "e";

        protected string GetFieldWhere(string field) => $"{Alias}.{field}";
        public abstract void Build(PropertyInfo pi, object value, IQueryHelper source);
        public abstract class OneField : Where
        {
            public string Field { set; get; }
            protected string GetFieldWhere(PropertyInfo pi) => GetFieldWhere(GetField(pi));
            protected string GetField(PropertyInfo pi) => Field.IsNull() ? pi.Name : Field;
        }

        public class EqualAttribute : OneField
        {
            protected virtual string Operator         => "=";
            protected virtual string OperatorWhenNull => "IS NULL";
            public bool AllowDefault { set; get; }
            public override void Build(PropertyInfo pi, object value, IQueryHelper source)
            {
                if (value == null)  { if (AllowDefault) BuildWhenNull(pi, source); return;  }

                if (((pi.PropertyType == typeof(int))     && ((int)value > 0     || AllowDefault)) ||
                    ((pi.PropertyType == typeof(byte))    && ((byte)value > 0    || AllowDefault)) ||
                    ((pi.PropertyType == typeof(decimal)) && ((decimal)value > 0 || AllowDefault)))
                {
                    BuildNormal(pi, value, source);
                    return;
                }

                if (((pi.PropertyType == typeof(StwId)) && (((StwId)value).Value !=  Guid.Empty || AllowDefault)))
                {
                    BuildStwId(pi, value, source);
                    return;
                }    

                if (pi.PropertyType == typeof(bool)) { BuildBool(pi, value, source); return; }
                if (pi.PropertyType == typeof(string))
                {
                    var str = (string)value;
                    if (str.IsNull() && AllowDefault) { BuildWhenNull(pi, source); return; }

                    // source.Wheres.Add($"{GetFieldWhere(pi)} {Operator} N'{str.Replace("'", "''")}'");

                    var field = GetField(pi);
                    source.Wheres.Add($"{GetFieldWhere(pi)} {Operator} @{field}");
                    source.Param["@" + field] = str;
                }

                if (pi.PropertyType == typeof(Bool)) { BuildBool2(pi, value, source); return; }
                if (pi.PropertyType == typeof(DateTime) && (Equals(value, DateTime.MinValue) || AllowDefault)) { BuildDate(pi, value, source); return; }
                if (pi.PropertyType.IsEnum && ((Enum.GetUnderlyingType(pi.PropertyType) == typeof(int) && ((int)value > 0   || AllowDefault)) ||
                                               (Enum.GetUnderlyingType(pi.PropertyType) == typeof(byte) && ((byte)value > 0 || AllowDefault))))
                {
                    BuildEnum(pi, value, source);
                    return;
                }
                
                if (pi.PropertyType == typeof(int?) || (pi.PropertyType == typeof(byte?)) || (pi.PropertyType == typeof(decimal?))) { BuildNormal(pi, value, source); return; }
                if (pi.PropertyType == typeof(StwId?))                                                                              { BuildStwId (pi, value, source); return; }
                if (pi.PropertyType == typeof(bool?))                                                                               { BuildBool  (pi, value, source); return; }
                if (pi.PropertyType == typeof(DateTime?))                                                                           { BuildDate  (pi, value, source); return; }
                if (Nullable.GetUnderlyingType(pi.PropertyType) != null)                                                            { BuildEnum  (pi, value, source); return; }   // Check cho Enum?
            }

            private void BuildNormal  (PropertyInfo pi, object value, IQueryHelper source) => source.Wheres.Add($"{GetFieldWhere(pi)} {Operator} {value}");
            private void BuildStwId   (PropertyInfo pi, object value, IQueryHelper source) => source.Wheres.Add($"{GetFieldWhere(pi)} {Operator} '{value}'");
            private void BuildDate    (PropertyInfo pi, object value, IQueryHelper source) => source.Wheres.Add($"{GetFieldWhere(pi)} {Operator} '{value:yyyy-MM-dd HH:mm:ss}'");
            private void BuildWhenNull(PropertyInfo pi, IQueryHelper source)               => source.Wheres.Add($"{GetFieldWhere(pi)} {OperatorWhenNull}");
            private void BuildEnum    (PropertyInfo pi, object value, IQueryHelper source) => source.Wheres.Add($"{GetFieldWhere(pi)} {Operator} {Convert.ToInt32(value)}");
            private void BuildBool    (PropertyInfo pi, object value, IQueryHelper source) => source.Wheres.Add($"{GetFieldWhere(pi)} {Operator} {(Convert.ToBoolean(value) ? 1 : 0)}");
            private void BuildBool2   (PropertyInfo pi, object value, IQueryHelper source)
            {
                var bl = (Bool)value;
                if (bl == Bool.Null) return;
                source.Wheres.Add($"{GetFieldWhere(pi)} {Operator} {(bl == Bool.True ? 1 : 0)}");
            }
        }
        public class FuncAttribute : OneField
        {
            public string Func { set; get; }
            public override void Build(PropertyInfo pi, object value, IQueryHelper source)
            {
                if (((value is int @int) && @int > 0) || ((value is byte @byte) && @byte > 0))
                {
                    source.Wheres.Add($"{GetFieldWhere(pi)} {Func.Frmat(value)}");
                    return;
                }

                if (pi.PropertyType.IsEnum && ((Enum.GetUnderlyingType(pi.PropertyType) == typeof(int) && (int)value > 0) ||
                               (Enum.GetUnderlyingType(pi.PropertyType) == typeof(byte) && (byte)value > 0)))
                    source.Wheres.Add($"{GetFieldWhere(pi)} {Func.Frmat(Convert.ToInt32(value))}");
            }
        }
        public class NotEqualAttribute : EqualAttribute
        {
            protected sealed override string Operator => "<>";
            protected sealed override string OperatorWhenNull => "IS NOT NULL";
        }
        public class GreaterAttribute : EqualAttribute
        {
            // new public bool AllowDefault { private set => base.AllowDefault = value; get => base.AllowDefault; }
            protected override string Operator => ">";
        }
        public class GreaterOrEqualAttribute : GreaterAttribute
        {
            protected override string Operator => ">=";
        }
        public class LesserAttribute : GreaterAttribute
        {
            protected sealed override string Operator => "<";
        }
        public class LesserOrEqualAttribute : GreaterAttribute
        {
            protected sealed override string Operator => "<=";
        }
        public class InAttribute : OneField
        {
            protected virtual string Operator => "IN";
            protected virtual string Operator1 => "=";

            public override void Build(PropertyInfo pi, object value, IQueryHelper source)
            {
                if (value is null) return;

                if (value.GetType() == typeof(string))
                {
                    var sValues = value.ToString();
                    if (sValues.IsNull()) return;
                    if (sValues.IndexOf(",") >= 0) source.Wheres.Add($"{GetFieldWhere(pi)} {Operator} ({sValues})");
                    else source.Wheres.Add($"{GetFieldWhere(pi)} {Operator1} ({sValues})");
                    return;
                }

                var values = value.CastToList();
                if (!values.ListEmpty())
                {
                    var typeOfItem = value.GetType().GenericTypeArguments[0];

                    if (typeOfItem.IsEnum)
                    {
                        if (values.Count == 1) source.Wheres.Add($"{GetFieldWhere(pi)} {Operator1} {Convert.ToInt32(values[0])}");
                        else source.Wheres.Add($"{GetFieldWhere(pi)} {Operator} ({values.JoinString(v => Convert.ToInt32(v))})");
                    }
                    else if(typeOfItem == typeof(string))
                    {
                        if (values.Count == 1) source.Wheres.Add($"{GetFieldWhere(pi)} {Operator1} N'{values[0]}'");
                        else source.Wheres.Add($"{GetFieldWhere(pi)} {Operator} ({values.JoinString(v => $"N'{v}'")})");
                        
                    }    
                    else
                    {
                        if (values.Count == 1) source.Wheres.Add($"{GetFieldWhere(pi)} {Operator1} {values[0]}");
                        else source.Wheres.Add($"{GetFieldWhere(pi)} {Operator} ({values.JoinString(v => v)})");
                    }
                }
            }
        }
        public class NotInAttribute : InAttribute
        {
            protected sealed override string Operator => "NOT IN";
            protected sealed override string Operator1 => "<>";
        }
        public abstract class InTree : OneField
        {
            protected abstract string Key { get; }
            protected abstract string Func { get; }

            sealed public override void Build(PropertyInfo pi, object value, IQueryHelper source)
            {
                var fieldValue = (int)value;
                if (fieldValue == 0) return;
                source.Wheres.Add($"{GetFieldWhere(pi)} IN (SELECT {Key} FROM dbo.{Func}({fieldValue}))");
            }
        }
        public class InTreeCompany : InTree
        {
            protected override string Key => "CompanyId";
            protected override string Func => "f_GetCompanyId_InParent";
        }
        public class InArticleCategory : InTree
        {
            protected override string Key => "ArticleCategoryId";
            protected override string Func => "f_GetArticleCategory_InParent";
        }
        public class BetweenAttribute : Where
        {
            public string FromField  { set; get; }
            public string ToField    { set; get; }
            public bool   AllowEqual { set; get; } = true;            

            public override void Build(PropertyInfo pi, object value, IQueryHelper source)
            {
                if (value == null) return;
                var fieldFrom = GetFieldWhere(FromField);
                var fieldTo   = GetFieldWhere(ToField);
                if ((pi.PropertyType == typeof(int)) || (pi.PropertyType == typeof(byte)) || (pi.PropertyType == typeof(decimal)) || (pi.PropertyType == typeof(long)))
                {   
                    source.Wheres.Add($"({fieldFrom} IS NULL OR {fieldFrom} {(AllowEqual ? "<=" : "<")} {value})");
                    source.Wheres.Add($"({fieldTo} IS NULL OR {fieldTo} {(AllowEqual ? ">=" : ">")} {value})");
                    return;
                }

                if ((pi.PropertyType == typeof(DateTime)) || (pi.PropertyType == typeof(DateTime?)))
                {
                    source.Wheres.Add($"({fieldFrom} IS NULL OR {fieldFrom} {(AllowEqual ? "<=" : "<")} '{value:yyyy-MM-dd HH:mm:ss}')");
                    source.Wheres.Add($"({fieldTo} IS NULL OR {fieldTo} {(AllowEqual ? ">=" : ">")} '{value:yyyy-MM-dd HH:mm:ss}')");
                    return;
                }
            }
        }
    }

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class Join : Attribute
    {
        public JoinType JoinType     { set; get; }
        public string   Table        { set; get; }
        public string   Alias        { set; get; }
        public string   KeyJoin      { set; get; }
        public string   KeyJoinRight { set; get; }
        public string   FieldSelect  { set; get; }
        public bool     Language     { set; get; }
        public virtual string ExtendJoin(string alias) => string.Empty;
    }

    public enum JoinType : byte
    {
        [JoinType(SynTax = "INNER JOIN")]       Inner = 0,
        [JoinType(SynTax = "LEFT OUTER JOIN")]  Left  = 1,
        [JoinType(SynTax = "RIGHT OUTER JOIN")] Right = 2
    }
    public class JoinTypeAttribute : FieldInfoAttribute
    {
        public string SynTax { set; get; }
    }
    public class JoinEntity : Join
    {
        new protected string Table { set => base.Table = value; get => base.Table; }
        public JoinEntity(SType typeEntity) => TypeEntity = typeEntity;

        private SType typeEntity = null;
        public SType TypeEntity
        {
            set
            {
                typeEntity = value;
                var builder = TSqlBuilderCache.Inst[typeEntity];

                Table = builder.TableInfo.TableName;
                if (builder.FieldPKs.Count > 0) KeyJoin = KeyJoinRight = builder.FieldPKs.FirstOrDefault().FieldName;
            }
            get => typeEntity;
        }
    }
    public static class IQueryExtenstion
    {
        public static void BuildWhere(this IQueryHelper sourceHelper, object source) => source.GetType().GetListPairPropertyAttribute<Where>().ForEach(wa =>
        {
            var value = wa.T1.GetValue(source);
            wa.T2.Build(wa.T1, value, sourceHelper);
        });
        public static void BuildJoin(this IQueryHelper sourceHelper, object source) => source.GetType().GetAttributes<Join>().ForEach(ja =>
        {
            var alias = ja.Alias.IsNull() ? $"t_{Singleton<Random>.Inst.Next(99999)}_{Singleton<Random>.Inst.Next(99999)}_{Stw.DateNow.Second}" : ja.Alias;
            var syntax = EnumHelper<JoinType, JoinTypeAttribute>.Inst.GetAttribute(ja.JoinType).SynTax;
            var join = new StringBuilder($"{syntax} {ja.Table} {alias} ON e.{ja.KeyJoin} = {alias}.{(ja.KeyJoinRight.IsNull() ? ja.KeyJoin : ja.KeyJoinRight)} {ja.ExtendJoin(alias)}");

            if (ja.Language && source is ILanguage) join.Append($" AND {alias}.LanguageId = {source.As<ILanguage>().LanguageId}");

            sourceHelper.Joins.Add(join.ToString());
            sourceHelper.ExtendFieldSelects.AddRange(ja.FieldSelect.Split(',').Select(f => $"{alias}.{f.Trim()}"));
        });
        public static void Build(this IQueryHelper sourceHelper, object source)
        {
            sourceHelper.BuildWhere(source);
            sourceHelper.BuildJoin(source);
        }
    }
    public interface IJoinHelper
    {
        void Build();
    }
    public interface IJoinHelper<T, TE> : IJoinHelper
    {
        IJoinHelper<T, TE> Inner();
        IJoinHelper<T, TE> Left();
        IJoinHelper<T, TE> Right();

        IJoinHelper<T, TE> KeyE(Expression<Func<T, object>> keyE);
        //IJoinHelper<T, TE> KeyF(Expression<Func<T, object>> keyF);

        IJoinHelper<T, TE> Key(string keyJoin);
        IJoinHelper<T, TE> Key(Expression<Func<TE, object>> keyJoin);
        IJoinHelper<T, TE> Key<TT>(Expression<Func<TT, object>> keyJoin);
                
        IJoinHelper<T, TE> Search(params Expression<Func<T, object>>[] exs);

        IJoinHelper<T, TE> Get(Expression<Func<T, object>> ex, string alias, bool canSearch = false);
        IJoinHelper<T, TE> Get(Expression<Func<T, object>> ex, Expression<Func<TE, object>> alias, bool canSearch = false);
        IJoinHelper<T, TE> Get(Expression<Func<T, object>> ex, bool canSearch = false);
        IJoinHelper<T, TE> Gets(params Expression<Func<T, object>>[] exs);
        IJoinHelper<T, TE> Gets(bool canSearch, params Expression<Func<T, object>>[] exs);

        IJoinHelper<T, TE> On(string on);
        IJoinHelper<T, TE> OnEqual<TValue>(Expression<Func<T, TValue>> ex, TValue value);
        IJoinHelper<T, TE> OnEqual<TJ>(Expression<Func<T, object>> ex, Expression<Func<TJ, object>> tex);
    }
    public interface IJoinSubHelper<T, TE, TSource> : IJoinHelper<T, TE> where TSource : class, IQueryParent, new()
    {
        IJoinSubHelper<T, TE, TSource> SubData(Action<TSource> aSource);
    }

    //public static class IJoinHelperExtension
    //{
    //    public static IJoinHelper<T, TE> KeyFL<T, TE>(this IJoinHelper<T, TE> helper, Expression<Func<T, object>> keyF, int languageId) where T : ILanguage => helper.KeyF(keyF).OnEqual(f => f.LanguageId, languageId);
    //}

    public class FieldAlias
    {
        public string RootField { set; get; }
        public string Field     { set; get; }
        public string Alias     { set; get; }

        // s.Abc xxx, s.YYY
        public static List<FieldAlias> Get(string extendFieldSelect) => extendFieldSelect.Split(',').Select(fs =>
        {
            var fss = fs.Trim().Split(' ');
            var fa = new FieldAlias { };

            var t = fss[0].Split('.');

            if (fss.Length == 2) fa.Field = fss[1];
            else fa.Field = t[1];

            fa.RootField = t[1];
            fa.Alias = t[0];

            return fa;
        }).ToList();
        public override string ToString() => $"{RootField}.{Field}";
    }
    public interface ISourceUpdate
    {
        int? Exe(IDataBaseService service = null);
    }
    public interface ISourceUpdate<TEntity> : ISourceUpdateSet<TEntity>, ISourceUpdate where TEntity : ModelBase, new() { }
    public class SourceUpdate<TEntity> : ISourceUpdate<TEntity> where TEntity : ModelBase, new()
    {
        public Query<TEntity> Source { set; get; }

        private readonly List<string> sets = new List<string>();

        public int? Exe(IDataBaseService service = null)
        {
            if (sets.Count > 0) return Source.Update(sets, service);
            return null;
        }
        public ISourceUpdate<TEntity> Set<TValue>(Expression<Func<TEntity, TValue>> ex, TValue value)
        {
            var field = ex.GetName();
            if (Equals(value, null))
            {
                sets.Add($"e.{field} = NULL");
                return this;
            } 

            var typeValue = typeof(TValue);
            if (typeValue.IsEnum)                    sets.Add($"e.{field} = {Convert.ToInt32(value)}");
            else if (typeValue == typeof(string))    sets.Add($"e.{field} = '{value.ToString().Replace("'", "''")}'");
            else if (typeValue == typeof(DateTime))  sets.Add($"e.{field} = '{value:yyyy-MM-dd HH:mm:ss}'");
            else if (typeValue == typeof(DateTime?)) sets.Add($"e.{field} = '{value:yyyy-MM-dd HH:mm:ss}'");
            else                                     sets.Add($"e.{field} = '{value}'");

            return this;
        }
        public ISourceUpdate<TEntity> Set<TEntityJoin>(Expression<Func<TEntity, object>> ex, Expression<Func<TEntity, object>> value)
        {
            sets.Add($"e.{ex.GetName()} = {value.GetVariableName()}.{value.GetName()}");
            return this;
        }
        public ISourceUpdate<TEntity> SetE(Expression<Func<TEntity, object>> ex, string value)
        {
            sets.Add($"e.{ex.GetName()} = {value}");
            return this;
        }
        public ISourceUpdate<TEntity> SetC<TValue>(Expression<Func<TEntity, TValue>> ex, TValue value)
        {
            var name = ex.GetName();
            sets.Add($"e.{name} = ISNULL(e.{name}, 0) + ISNULL({value}, 0)");
            return this;
        }
    }
    public interface ISourceUpdateSet<TEntity> where TEntity : ModelBase, new()
    {
        ISourceUpdate<TEntity> Set<TValue>(Expression<Func<TEntity, TValue>> ex, TValue value);
        ISourceUpdate<TEntity> SetC<TValue>(Expression<Func<TEntity, TValue>> ex, TValue value);

        ISourceUpdate<TEntity> SetE(Expression<Func<TEntity, object>> ex, string value);
        ISourceUpdate<TEntity> Set<TEntityJoin>(Expression<Func<TEntity, object>> ex, Expression<Func<TEntity, object>> value);
    }
    public class Where<TEntity> : IWhere<TEntity>
    {
        private readonly List<string> wheres = new List<string> { };
        private const string          AND    = " AND ";
        private const string          OR     = " OR ";

        private const string          EQ     = " = ";
        private const string          DIF    = " <> ";
        private const string          GT     = " > ";
        private const string          LT     = " < ";
        private const string          GTEQ   = " >= ";
        private const string          LTEQ   = " <= ";
        private const string          IS     = " IS ";
        private const string          ISNOT  = " IS NOT ";

        public IWhere<TEntity> AndAlso   (Action<IWhere<TEntity>> awhere) { var where = new Where<TEntity>(); awhere(where); Build(where.ToString(), AND); return this; }
        public IWhere<TEntity> AndAlso<T>(Action<IWhere<T>>       awhere) { var where = new Where<T>();       awhere(where); Build(where.ToString(), AND); return this; }
        public IWhere<TEntity> OrAlso    (Action<IWhere<TEntity>> awhere) { var where = new Where<TEntity>(); awhere(where); Build(where.ToString(), OR);  return this; }
        public IWhere<TEntity> OrAlso<T> (Action<IWhere<T>>       awhere) { var where = new Where<T>();       awhere(where); Build(where.ToString(), OR);  return this; }

        public IWhere<TEntity> AndNull    (              Expression<Func<TEntity, object>> ex) { BuildNull(       ex, IS,    AND); return this; }
        public IWhere<TEntity> AndNull    (string alias, Expression<Func<TEntity, object>> ex) { BuildNull(alias, ex, IS,    AND); return this; }
        public IWhere<TEntity> AndNotNull (              Expression<Func<TEntity, object>> ex) { BuildNull(       ex, ISNOT, AND); return this; }
        public IWhere<TEntity> AndNotNull (string alias, Expression<Func<TEntity, object>> ex) { BuildNull(alias, ex, ISNOT, AND); return this; }

        public IWhere<TEntity> AndEq<TValue>  (Expression<Func<TEntity, TValue>> ex, TValue value) { Build(ex, value, EQ,   AND); return this; }
        public IWhere<TEntity> AndDif<TValue> (Expression<Func<TEntity, TValue>> ex, TValue value) { Build(ex, value, DIF,  AND); return this; }
        public IWhere<TEntity> AndGt<TValue>  (Expression<Func<TEntity, TValue>> ex, TValue value) { Build(ex, value, GT,   AND); return this; }
        public IWhere<TEntity> AndGtEq<TValue>(Expression<Func<TEntity, TValue>> ex, TValue value) { Build(ex, value, GTEQ, AND); return this; }
        public IWhere<TEntity> AndLt<TValue>  (Expression<Func<TEntity, TValue>> ex, TValue value) { Build(ex, value, LT,   AND); return this; }
        public IWhere<TEntity> AndLtEq<TValue>(Expression<Func<TEntity, TValue>> ex, TValue value) { Build(ex, value, LTEQ, AND); return this; }

        public IWhere<TEntity> AndEq<TValue>  (string alias, Expression<Func<TEntity, TValue>> ex, TValue value) { Build(alias, ex, value, EQ,   AND);  return this; }
        public IWhere<TEntity> AndEq<TValue>  (string alias, string field, TValue value)                         { Build(alias, field, value, EQ, AND); return this; }

        public IWhere<TEntity> AndDif<TValue> (string alias, Expression<Func<TEntity, TValue>> ex, TValue value) { Build(alias, ex, value, DIF,  AND); return this; }
        public IWhere<TEntity> AndGt<TValue>  (string alias, Expression<Func<TEntity, TValue>> ex, TValue value) { Build(alias, ex, value, GT,   AND); return this; }
        public IWhere<TEntity> AndGtEq<TValue>(string alias, Expression<Func<TEntity, TValue>> ex, TValue value) { Build(alias, ex, value, GTEQ, AND); return this; }
        public IWhere<TEntity> AndLt<TValue>  (string alias, Expression<Func<TEntity, TValue>> ex, TValue value) { Build(alias, ex, value, LT,   AND); return this; }
        public IWhere<TEntity> AndLtEq<TValue>(string alias, Expression<Func<TEntity, TValue>> ex, TValue value) { Build(alias, ex, value, LTEQ, AND); return this; }

        public IWhere<TEntity> OrNull   (              Expression<Func<TEntity, object>> ex) { BuildNull(       ex, IS,    OR); return this; }
        public IWhere<TEntity> OrNull   (string alias, Expression<Func<TEntity, object>> ex) { BuildNull(alias, ex, IS,    OR); return this; }
        public IWhere<TEntity> OrNotNull(              Expression<Func<TEntity, object>> ex) { BuildNull(       ex, ISNOT, OR); return this; }
        public IWhere<TEntity> OrNotNull(string alias, Expression<Func<TEntity, object>> ex) { BuildNull(alias, ex, ISNOT, OR); return this; }

        public IWhere<TEntity> OrEq<TValue>   (Expression<Func<TEntity, TValue>> ex, TValue value) { Build(ex, value, EQ,   OR); return this; }
        public IWhere<TEntity> OrDif<TValue>  (Expression<Func<TEntity, TValue>> ex, TValue value) { Build(ex, value, DIF,  OR); return this; }
        public IWhere<TEntity> OrGt<TValue>   (Expression<Func<TEntity, TValue>> ex, TValue value) { Build(ex, value, GT,   OR); return this; }
        public IWhere<TEntity> OrGtEq<TValue> (Expression<Func<TEntity, TValue>> ex, TValue value) { Build(ex, value, GTEQ, OR); return this; }
        public IWhere<TEntity> OrLt<TValue>   (Expression<Func<TEntity, TValue>> ex, TValue value) { Build(ex, value, LT,   OR); return this; }
        public IWhere<TEntity> OrLtEq<TValue> (Expression<Func<TEntity, TValue>> ex, TValue value) { Build(ex, value, LTEQ, OR); return this; }

        public IWhere<TEntity> OrEq<TValue>  (string alias, Expression<Func<TEntity, TValue>> ex, TValue value) { Build(alias, ex, value, EQ,   OR); return this; }
        public IWhere<TEntity> OrDif<TValue> (string alias, Expression<Func<TEntity, TValue>> ex, TValue value) { Build(alias, ex, value, DIF,  OR); return this; }
        public IWhere<TEntity> OrGt<TValue>  (string alias, Expression<Func<TEntity, TValue>> ex, TValue value) { Build(alias, ex, value, GT,   OR); return this; }
        public IWhere<TEntity> OrGtEq<TValue>(string alias, Expression<Func<TEntity, TValue>> ex, TValue value) { Build(alias, ex, value, GTEQ, OR); return this; }
        public IWhere<TEntity> OrLt<TValue>  (string alias, Expression<Func<TEntity, TValue>> ex, TValue value) { Build(alias, ex, value, LT,   OR); return this; }
        public IWhere<TEntity> OrLtEq<TValue>(string alias, Expression<Func<TEntity, TValue>> ex, TValue value) { Build(alias, ex, value, LTEQ, OR); return this; }

        private void BuildNull<T, TValue>(Expression<Func<T, TValue>> ex, string @operator, string logicOperator) => BuildNull(string.Empty, ex, @operator, logicOperator);
        private void BuildNull<T, TValue>(string alias, Expression<Func<T, TValue>> ex, string @operator, string logicOperator)
        {
            if (alias.IsNull()) alias = ex.GetVariableName();
            var field = ex.GetName();
            var where = $"{alias}.{field} {@operator} NULL";
            Build(where, logicOperator);
        }
        private void Build<T, TValue>(Expression<Func<T, TValue>> ex, TValue value, string @operator, string logicOperator) => Build(string.Empty, ex, value, @operator, logicOperator);
        private void Build<T, TValue>(string alias, Expression<Func<T, TValue>> ex, TValue value, string @operator, string logicOperator)
        {
            if (alias.IsNull()) alias = ex.GetVariableName();
            var field = ex.GetName();

            Build(alias, field, value, @operator, logicOperator);
        }
        private void Build(string where, string logicOperator)
        {
            if (where.IsNull()) return;
            if (wheres.Count == 0) { wheres.Add(where); return; }
            wheres.Add($"{logicOperator} {where}");
        }
        private void Build<TValue>(string alias, string field, TValue value, string @operator, string logicOperator)
        {
            var where = string.Empty;
            var typeofValue = typeof(TValue);

            if (value == null)
            {
                switch (@operator)
                {
                    case EQ: @operator = IS; break;
                    case DIF: @operator = ISNOT; break;
                }

                where = $"{alias}.{field} {@operator} NULL";
            }
            else if (typeofValue == typeof(int?) || typeofValue == typeof(decimal?) || typeofValue == typeof(byte?) ||
                     typeofValue == typeof(int) || typeofValue == typeof(decimal) || typeofValue == typeof(byte))
            {
                where = $"{alias}.{field} {@operator} {value}";
            }
            else if (typeofValue == typeof(bool) || typeofValue == typeof(bool?))
            {
                where = $"{alias}.{field} {@operator} {(value.As<bool>() ? "1" : "0")}";
            }
            else if (typeofValue == typeof(DateTime) || typeofValue == typeof(DateTime?))
            {
                where = $"{alias}.{field} {@operator} '{value:yyyy-MM-dd HH:mm:ss}'";
            }
            else if (typeofValue.IsEnum || Nullable.GetUnderlyingType(typeofValue) != null)
            {
                if (Enum.GetUnderlyingType(typeofValue) == typeof(int))       where = $"{alias}.{field} {@operator} {Convert.ToInt32(value)}";
                else if (Enum.GetUnderlyingType(typeofValue) == typeof(byte)) where = $"{alias}.{field} {@operator} {Convert.ToByte(value)}";
            }
            Build(where, logicOperator);
        }
        public override string ToString()
        {
            if (wheres.Count == 0) return string.Empty;
            if (wheres.Count == 1) return wheres[0];
            return $"({wheres.JoinString(" ")})";
        }
    }
    public interface IWhere<TEntity>
    {
        IWhere<TEntity> OrNull   (string alias, Expression<Func<TEntity, object>> ex);
        IWhere<TEntity> OrNull   (              Expression<Func<TEntity, object>> ex);
        IWhere<TEntity> OrNotNull(string alias, Expression<Func<TEntity, object>> ex);
        IWhere<TEntity> OrNotNull(              Expression<Func<TEntity, object>> ex);

        IWhere<TEntity> OrEq<TValue>  (Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> OrDif<TValue> (Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> OrGt<TValue>  (Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> OrGtEq<TValue>(Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> OrLt<TValue>  (Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> OrLtEq<TValue>(Expression<Func<TEntity, TValue>> ex, TValue value);

        IWhere<TEntity> OrEq<TValue>  (string alias, Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> OrDif<TValue> (string alias, Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> OrGt<TValue>  (string alias, Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> OrGtEq<TValue>(string alias, Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> OrLt<TValue>  (string alias, Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> OrLtEq<TValue>(string alias, Expression<Func<TEntity, TValue>> ex, TValue value);

        IWhere<TEntity> AndNull   (              Expression<Func<TEntity, object>> ex);
        IWhere<TEntity> AndNull   (string alias, Expression<Func<TEntity, object>> ex);
        IWhere<TEntity> AndNotNull(              Expression<Func<TEntity, object>> ex);
        IWhere<TEntity> AndNotNull(string alias, Expression<Func<TEntity, object>> ex);

        IWhere<TEntity> AndEq<TValue>  (Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> AndDif<TValue> (Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> AndGt<TValue>  (Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> AndGtEq<TValue>(Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> AndLt<TValue>  (Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> AndLtEq<TValue>(Expression<Func<TEntity, TValue>> ex, TValue value);

        IWhere<TEntity> AndEq<TValue>  (string alias, Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> AndEq<TValue>  (string alias, string field, TValue value);

        IWhere<TEntity> AndDif<TValue> (string alias, Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> AndGt<TValue>  (string alias, Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> AndGtEq<TValue>(string alias, Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> AndLt<TValue>  (string alias, Expression<Func<TEntity, TValue>> ex, TValue value);
        IWhere<TEntity> AndLtEq<TValue>(string alias, Expression<Func<TEntity, TValue>> ex, TValue value);

        IWhere<TEntity> AndAlso   (Action<IWhere<TEntity>> awhere);
        IWhere<TEntity> AndAlso<T>(Action<IWhere<T>>       awhere);
        IWhere<TEntity> OrAlso    (Action<IWhere<TEntity>> awhere);
        IWhere<TEntity> OrAlso<T> (Action<IWhere<T>>       awhere);
    }    
}