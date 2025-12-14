using Core.Extensions;
using Core.Utility;
using System;
using System.Data;
using System.Data.Common;
namespace Core.DataBase.ADOProvider
{
    public partial class MainDBBase
    {
        public MainDBBase()
        {
            connection = CreateConnection();
            connection.Open();
        }
        protected IDbConnection CreateConnection()
        {
            IDbConnection dbConnection = Factory.CreateConnection();
            dbConnection.ConnectionString = ConnectionString;
            return dbConnection;
        }
        #region Properties
        IDbConnection connection = null;
        DbProviderFactory factory = null;
        IDbTransaction transaction = null;        
        public bool IsError { set; get; }
        protected abstract string ConnectionString { get; }
        protected abstract string Provider { get; }
        #endregion
        #region private method
        private IDbCommand CreateCommand(CommandType type, string sql, Param paramInputs, Param paramOutputs = null)
        {            
            var cmd = connection.CreateCommand();
            cmd.Transaction = transaction;

            cmd.CommandType = type;
            cmd.CommandText = sql;

            if (paramInputs.IsNotNull()) paramInputs.ToCommand(cmd);
            if (paramOutputs.IsNotNull()) paramOutputs.ToCommand(cmd, ParameterDirection.Output);
            return cmd;
        }
        private DbProviderFactory Factory
        {
            get
            {
                if (factory.IsNull()) factory = DbProviderFactories.GetFactory(Provider);
                return factory;
            }
        }
        private Pair<T, Param> Execute<T>(string sql, Param paramInputs, Param paramOutputs, Func<IDbCommand, T> func, CommandType type = CommandType.StoredProcedure)
        {
            var keyValue = new Pair<T, Param>();
            IDbCommand cmd = null;
            try
            {
                cmd = CreateCommand(type, sql, paramInputs, paramOutputs);
                keyValue.T1 = func(cmd);
                if (paramOutputs.IsNotNull()) paramOutputs.Items.ForEach(p => p.Value = cmd.Parameters[p.Name]);
                keyValue.T2 = paramOutputs;
            }
            catch (Exception ex) { throw ex; }
            finally
            {
                if (cmd.IsNotNull()) cmd.Dispose();
            }

            return keyValue;
        }
        private DataSet Execute(CommandType type, string sql, Param paramInputs) => Execute(sql, paramInputs, null, cmd => CmdFillDataSet(cmd), type).T1;
        private DataSet CmdFillDataSet(IDbCommand cmd)
        {
            var ds = new DataSet();

            IDbDataAdapter dbDataAdapter = Factory.CreateDataAdapter();
            dbDataAdapter.SelectCommand = cmd;
            dbDataAdapter.Fill(ds);

            return ds;
        }
        private int ShExeNoneQuery(IDbCommand cmd) => cmd.ExecuteNonQuery();
        #endregion
        #region Other Method public
        public void BeginTransaction(IsolationLevel ill = IsolationLevel.Unspecified) => transaction = connection.BeginTransaction(ill);
        public void Dispose()
        {
            if (transaction.IsNotNull())
            {
                try
                {
                    if (IsError) transaction.Rollback();
                    else transaction.Commit();
                }
                catch { }
                finally { transaction.Dispose(); }
            }

            if (connection.IsNotNull())
            {
                try { connection.Close(); }
                catch { }
                finally { connection.Dispose(); }
            }        
        }
        #endregion
    }
}