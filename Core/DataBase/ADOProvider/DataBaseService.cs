using Core.Extensions;
using Core.Utility;
using System;
using System.Data;
using System.Linq.Expressions;
namespace Core.DataBase.ADOProvider
{
    public abstract class DataBaseService<T> : IDataBaseService where T : MainDBBase, new()
    {
        public Type DbType => typeof(T);
        private T dbMain = null;
        public void BeginTransaction()
        {
            dbMain = new T();
            dbMain.BeginTransaction();
        }
        private TResult DoWithDb<TResult>(Func<T, TResult> func)
        {
            if (dbMain != null) return func(dbMain);
            using (T db = new T()) return func(db);
        }

        #region Execute Cmd Store
        public DataTable ExeStore(string storeName, Param param = null) => DoWithDb(db => db.ExecuteStoreToTable(storeName, param));
        public int ExeStoreNoneQuery(string storeName, Param param = null) => DoWithDb(db => db.ExecuteStoreNoneQuery(storeName, param));
        public DataSet ExeStoreToDataSet(string storeName, Param param = null) => DoWithDb(db => db.ExecuteStore(storeName, param));
        public DataTable ExeStore(string storeName, Expression<Action> propertyLamda) => ExeStore(storeName, Param.GetParam(propertyLamda));
        public int ExeStoreNoneQuery(string storeName, Expression<Action> propertyLamda) => ExeStoreNoneQuery(storeName, Param.GetParam(propertyLamda));
        public DataSet ExeStoreToDataSet(string storeName, Expression<Action> propertyLamda) => ExeStoreToDataSet(storeName, Param.GetParam(propertyLamda));
        public Pair<int, Param> ExeStoreNoneQuery(string sql, Param paramInputs, Param paramOutputs) => DoWithDb(db => db.ExecuteStoreNoneQuery(sql, paramInputs, paramOutputs));
        public Pair<DataTable, Param> ExeStoreToTable(string sql, Param paramInputs, Param paramOutputs) => DoWithDb(db => db.ExecuteStoreToTable(sql, paramInputs, paramOutputs));
        public Pair<int, Param> ExeStoreNoneQuery(string sql, Expression<Action> paramInputs, Expression<Action> paramOutputs) => ExeStoreNoneQuery(sql, Param.GetParam(paramInputs), Param.GetParam(paramOutputs));
        public Pair<DataTable, Param> ExeStoreToTable(string sql, Expression<Action> paramInputs, Expression<Action> paramOutputs) => ExeStoreToTable(sql, Param.GetParam(paramInputs), Param.GetParam(paramOutputs));
        public int BatchUpdate(DataTable table, string storeSave, params string[] @params) => DoWithDb(db => db.BatchUpdate(table, storeSave, @params));
        #endregion
        #region Cmd Sql
        public DataTable ExeSql(string storeName, Param param = null) => DoWithDb(db => db.ExecuteSqlToTable(storeName, param));
        public int ExeSqlNoneQuery(string storeName, Param param = null) => DoWithDb(db => db.ExecuteSqlNoneQuery(storeName, param));
        public DataSet ExeSqlToDataSet(string storeName, Param param = null) => DoWithDb(db => db.ExecuteSql(storeName, param));
        public DataTable ExeSql(string storeName, Expression<Action> propertyLamda) => ExeSql(storeName, Param.GetParam(propertyLamda));
        public int ExeSqlNoneQuery(string storeName, Expression<Action> propertyLamda) => ExeSqlNoneQuery(storeName, Param.GetParam(propertyLamda));
        #endregion

        public void Commit(bool isDone)
        {
            if (dbMain != null)
            {
                dbMain.IsError = !isDone;
                dbMain.Dispose();
                dbMain = null;
            }
        }
    }

    public interface IDataBaseService
    {
        Type DbType { get; }
        void Commit(bool isDone);
        void BeginTransaction();
        DataTable ExeStore(string storeName, Param param = null);
        DataTable ExeStore(string storeName, Expression<Action> propertyLamda);
        int ExeStoreNoneQuery(string storeName, Param param = null);
        Pair<int, Param> ExeStoreNoneQuery(string sql, Param paramInputs, Param paramOutputs);
        Pair<int, Param> ExeStoreNoneQuery(string sql, Expression<Action> paramInputs, Expression<Action> paramOutputs);
        Pair<DataTable, Param> ExeStoreToTable(string sql, Param paramInputs, Param paramOutputs);
        Pair<DataTable, Param> ExeStoreToTable(string sql, Expression<Action> paramInputs, Expression<Action> paramOutputs);
        int ExeStoreNoneQuery(string storeName, Expression<Action> propertyLamda);
        DataSet ExeStoreToDataSet(string storeName, Param param = null);
        DataSet ExeStoreToDataSet(string storeName, Expression<Action> propertyLamda);
        DataTable ExeSql(string storeName, Param param = null);
        DataTable ExeSql(string storeName, Expression<Action> propertyLamda);
        int ExeSqlNoneQuery(string storeName, Param param = null);
        int ExeSqlNoneQuery(string storeName, Expression<Action> propertyLamda);
        DataSet ExeSqlToDataSet(string storeName, Param param = null);
        int BatchUpdate(DataTable table, string storeSave, params string[] @params);
    }

    public static class IDataBaseServiceExtender
    {
        public static void DoWithModel<TModel>(this IDataBaseService service, Action<TModel> action) where TModel : ModelBase, new()
        {
            TModel model = new TModel();
            if (service.IsNotNull()) model.SetDataBaseService(service);
            action(model);
        }

        public static TResult DoWithModel<TModel, TResult>(this IDataBaseService service, Func<TModel, TResult> action) where TModel : ModelBase, new()
        {
            TResult result = default;
            service.DoWithModel<TModel>(i => result = action(i));
            return result;
        }
    }
}