using Core.Extensions;
using Core.Utility;
using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Reflection;

namespace Core.DataBase.ADOProvider
{
    public abstract partial class MainDBBase : IDisposable
    {
        #region Các phương thức thao tác với cơ sở dữ liệu
        public int ExecuteSqlNoneQuery(string sql, Param param = null) => ExecuteNoneQuery(CommandType.Text, sql, param);
        public int ExecuteStoreNoneQuery(string sql, Param param = null) => ExecuteNoneQuery(CommandType.StoredProcedure, sql, param);
        public Pair<int, Param> ExecuteStoreNoneQuery(string sql, Param paramInputs, Param paramOutputs) => Execute(sql, paramInputs, paramOutputs, cmd => ShExeNoneQuery(cmd));
        public Pair<DataTable, Param> ExecuteStoreToTable(string sql, Param paramInputs, Param paramOutputs) => Execute(sql, paramInputs, paramOutputs, cmd =>
        {
            var ds = CmdFillDataSet(cmd);
            return ds.Tables.Count == 0 ? new DataTable() : ds.Tables[0];
        });
        private int ExecuteNoneQuery(CommandType type, string sql, Param paramInputs, Param paramOutputs = null) => Execute(sql, paramInputs, paramOutputs, cmd => ShExeNoneQuery(cmd), type).T1;
        public DataTable ExecuteSqlToTable(string sql, Param param = null)
        {
            var ds = ExecuteSql(sql, param);
            return ds.Tables.Count == 0 ? new DataTable() : ds.Tables[0];
        }
        public DataTable ExecuteStoreToTable(string sql, Param param = null)
        {
            var ds = ExecuteStore(sql, param);
            return ds.Tables.Count == 0 ? new DataTable() : ds.Tables[0];
        }
        public DataSet ExecuteSql(string sql, Param param = null) => Execute(CommandType.Text, sql, param);
        public DataSet ExecuteStore(string sql, Param param = null) => Execute(CommandType.StoredProcedure, sql, param);
        public int BatchUpdate(DataTable table, string store, string[] @params)
        {
            // Tạo DataAdapter
            IDbDataAdapter dap = Factory.CreateDataAdapter();

            // Tạo Command Insert, Update
            var cmdInsert = connection.CreateCommand();
            var cmdUpdate = connection.CreateCommand();

            // Parameter
            IDbDataParameter pa = null;

            // Tạo Parameter
            @params.ToList().ForEach(
                p =>
                {
                    pa = cmdInsert.CreateParameter(); pa.SourceColumn = pa.ParameterName = p; cmdInsert.Parameters.Add(pa);
                    pa = cmdUpdate.CreateParameter(); pa.SourceColumn = pa.ParameterName = p; cmdUpdate.Parameters.Add(pa);
                });

            dap.UpdateCommand = cmdUpdate;
            dap.UpdateCommand.CommandText = store;
            dap.UpdateCommand.UpdatedRowSource = UpdateRowSource.None;
            dap.UpdateCommand.CommandType = CommandType.StoredProcedure;

            dap.InsertCommand = cmdInsert;
            dap.InsertCommand.CommandText = store;
            dap.InsertCommand.UpdatedRowSource = UpdateRowSource.None;
            dap.InsertCommand.CommandType = CommandType.StoredProcedure;

            dap.MissingMappingAction = MissingMappingAction.Passthrough;
            dap.MissingSchemaAction = MissingSchemaAction.Ignore;
            //dap.ContinueUpdateOnError = true;

            // dap.UpdateBatchSize = 3000;
            var ds = new DataSet { };
            ds.Tables.Add(table);
            return dap.Update(ds);
        }
        #endregion
    }
    public static class MainDBBaseExtension
    {
        public static string GetDatabase(string prefix)
        {
            var encodeConnectionString = ConfigurationManager.AppSettings["EncodeConnectionString" + prefix].WhenNull(() => "False").To<bool>();
            var provider = ConfigurationManager.AppSettings["MainDb_Provider" + prefix];
            string connectionString = string.Empty;
            if (provider.IsNotNull())
            {
                var type = Assembly.Load(provider).GetTypes().FirstOrDefault(t => t.HasInterface(typeof(IDbConnectionString)));
                connectionString = type.CreateInstance<IDbConnectionString>().ConnectionString;
                // Core.Forms

            }
            else connectionString = ConfigurationManager.AppSettings["MainDb" + prefix];

            if (encodeConnectionString) connectionString = connectionString.Decrypt();
            return connectionString;
        }
    }
    public interface IDbConnectionString
    {
        string ConnectionString { get; }
    }
}
