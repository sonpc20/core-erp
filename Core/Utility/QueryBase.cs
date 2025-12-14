using Core.DataBase.ADOProvider;
using Core.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Core.Utility
{
    public interface IQueryBase
    {
        string FieldOrder { set; get; }
        string Dir        { set; get; }
        int    Start      { set; get; }
        int    Length     { set; get; }

        void        Prepair();
        object      GetData();
        DataSummary GetDataSummary();
    }
    public abstract class QueryBase<TEntity> : IQueryBase
    {
                               public string        KeySearch   {         set; get; } = string.Empty;
                               public List<TEntity> Data        { private set; get; }
                               public string        FieldOrder  {         set; get; } = string.Empty;
                               public string        Dir         {         set; get; } = string.Empty;
        [JsonProperty("skip")] public int           Start       {         set; get; }
        [JsonProperty("take")] public int           Length      {         set; get; }

        void IQueryBase.Prepair() => PrepairHelper();
        protected virtual void PrepairHelper() { }

        object IQueryBase.GetData()
        {
            BeforeGet?.Invoke();
            OnBeforeGet();
            Data = GetEntities();
            AfterGet?.Invoke(Data);
            OnAfterGet(Data);
            return Data;
        }

        public virtual List<TEntity> GetList()
        {
            PrepairHelper();
            var data = GetEntities();
            AfterGet?.Invoke(data);
            OnAfterGet(data);
            return data;
        }
        public TEntity GetFirst() { Length = 1; return GetList().FirstOrDefault(); }
        public DataSummary GetSummary() { PrepairHelper(); return GetDataSummaryHelper(); }

        public event Action<List<TEntity>> AfterGet;
        protected virtual void OnAfterGet(List<TEntity> data) { }

        public event Action BeforeGet;
        protected virtual void OnBeforeGet() { }

        DataSummary IQueryBase.GetDataSummary() => GetDataSummaryHelper();
        protected abstract DataSummary GetDataSummaryHelper();

        protected abstract List<TEntity> GetEntities();

        public abstract class Module : QueryBase<TEntity>
        {
            sealed protected override DataSummary GetDataSummaryHelper()
            {
                var ds = new DataSummary { };

                if (typeof(TEntity).HasInterface(typeof(IReportSummary)))
                {
                    var summary = GetSummary();
                    if (Equals(summary, default))
                    {
                        ds.Total = GetTotal();
                        return ds;
                    }

                    ds.Total = summary.As<IReportSummary>().Total ?? 0;
                    ds.Summaries = new List<object> { summary };
                    return ds;
                }

                ds.Total = GetTotal();
                return ds;
            }
            protected virtual int GetTotal() => 0;
            public int Count()
            {
                PrepairHelper();
                return GetTotal();
            }
            new protected virtual TEntity GetSummary() => default;
        }
    }
    public class DataSummary
    {
        public object Summaries { set; get; }
        public int    Total     { set; get; }
    }
}