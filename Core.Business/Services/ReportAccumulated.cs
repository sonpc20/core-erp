using Core.Attributes;
using Core.Attributes.Validators;
using Core.Business.Entities;
using Core.DataBase.ADOProvider;
using Core.Extensions;
using Core.Utility;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Business.Services
{
    public class ReportAccumulated
    {
        public interface IReportItem { }
        public abstract class ReportItem<TReportItem> : MainDb.Entity<TReportItem>, IReportItem where TReportItem : ReportItem<TReportItem>, new()
        {
            public abstract class DataSource : QueryBase.ForCompany { }
        }

        public class DataSource<TSummaryConrete, TReportDataItem> : ReportItem<TReportDataItem>.DataSource
            where TReportDataItem : ReportItem<TReportDataItem>, new()
        {

        }
        public class QueryLesserMonthYear<TSummaryMonth, TReportDataItem> : DataSource<TSummaryMonth, TReportDataItem>
            where TReportDataItem : ReportItem<TReportDataItem>, new()
        {
            [Where.LesserOrEqual(Alias = "s")] public int MonthYear { set; get; }
        }
        public class QueryInMonthYear<TSummaryMonth, TReportDataItem> : DataSource<TSummaryMonth, TReportDataItem>
            where TReportDataItem : ReportItem<TReportDataItem>, new()
        {
            [Where.Equal(Alias = "s")] public int MonthYear { set; get; }
        }
        public class QueryInRangeMonthYear<TSummaryMonth, TReportDataItem> : DataSource<TSummaryMonth, TReportDataItem>
            where TReportDataItem : ReportItem<TReportDataItem>, new()
        {
            [Where.GreaterOrEqual(Alias = "s", Field = "MonthYear")] public int FromMonthYear { set; get; }
            [Where.LesserOrEqual(Alias = "s", Field = "MonthYear")]  public int ToMonthYear   { set; get; }
        }
        public class QueryInRangeDate<TSummaryDay, TReportDataItem> : DataSource<TSummaryDay, TReportDataItem>
            where TReportDataItem : ReportItem<TReportDataItem>, new()
        {
            [Where.GreaterOrEqual(Alias = "s", Field = "Date")] public DateTime? FromDate { set; get; }
            [Where.LesserOrEqual(Alias = "s", Field = "Date")]  public DateTime? ToDate   { set; get; }
        }
    }
    public class ReportAccumulated<TReportItem, TReportDataItem, TSummaryMonth, TSummaryDay, TKey> : Accumulated<TReportItem, TReportDataItem, TKey>
        where TReportItem : ReportAccumulated.ReportItem<TReportItem>, IAccumulatedItem<TKey>, new()
        where TReportDataItem : ReportAccumulated.ReportItem<TReportDataItem>, IAccumulatedDataItem<TKey>, new()
    {
        public string KeySearch { set; get; }
        public int    CompanyId { set; get; }

        protected override List<TReportDataItem> GetInMonthYear(int monthYear)
        {
            var source = new ReportAccumulated.QueryInMonthYear<TSummaryMonth, TReportDataItem> { };
            source.Building += () => JoinMonth(source, source.Join<TSummaryMonth>("s"));
            FillQuery(source);

            source.MonthYear = monthYear;
            return source.GetList();
        }
        protected override List<TReportDataItem> GetInRangeMonthYear(int fromMonthYear, int toMonthYear)
        {
            var source = new ReportAccumulated.QueryInRangeMonthYear<TSummaryMonth, TReportDataItem> { };
            source.Building += () => JoinMonth(source, source.Join<TSummaryMonth>("s"));
            FillQuery(source);

            source.FromMonthYear = fromMonthYear;
            source.ToMonthYear = toMonthYear;
            return source.GetList();
        }
        protected override List<TReportDataItem> GetLesserMonthYear(int monthYear)
        {
            var source = new ReportAccumulated.QueryLesserMonthYear<TSummaryMonth, TReportDataItem> { };
            source.Building += () => JoinMonth(source, source.Join<TSummaryMonth>("s"));
            FillQuery(source);

            source.MonthYear = monthYear;
            return source.GetList();
        }
        protected override List<TReportDataItem> GetInRangeDate(DateTime fromDate, DateTime toDate)
        {
            var source = new ReportAccumulated.QueryInRangeDate<TSummaryDay, TReportDataItem> { };
            source.Building += () => JoinDay(source, source.Join<TSummaryDay>("s"));
            FillQuery(source);

            source.FromDate = fromDate;
            source.ToDate = toDate;
            return source.GetList();
        }

        private void FillQuery(IQuery<TReportDataItem> source)
        {
            source.KeySearch = KeySearch;
            source.CompanyId = CompanyId;
            source.BeforeBuilding += () => OnBeforeBuilding(source);
            source.Building += () => OnBuilding(source);
        }

        protected virtual void JoinMonth(IQuery<TReportDataItem> source, IJoinHelper<TSummaryMonth, TReportDataItem> join) { }
        protected virtual void JoinDay(IQuery<TReportDataItem> source, IJoinHelper<TSummaryDay, TReportDataItem> join) { }

        protected virtual void OnBuilding(IQuery<TReportDataItem> source) { }
        protected virtual void OnBeforeBuilding(IQuery<TReportDataItem> source) { }
    }
    public abstract class ReportAccumulatedSource<TItem> : QueryBase<TItem>.Module, ICompanyNeedDefault where TItem : IRow, IReportSummary, new()
    {
        [PropertyInfo(Name = "Từ ngày"), ValidatorRequire]                                    public DateTime?      FromDate  { set; get; }
        [PropertyInfo(Name = "Đến ngày"), ValidatorRequire, ValidatorDateGreater("FromDate")] public DateTime?      ToDate    { set; get; }
                                                                                              public int            CompanyId { set; get; }
                                                                                          new protected List<TItem> Data      { set; get; }

        protected abstract List<TItem> Get(DateTime from, DateTime to);
        protected virtual void OnEachItem(TItem item) { }
        protected virtual void FormatSummary(TItem summary) { }

        protected virtual bool Condition => true;

        protected sealed override List<TItem> GetEntities()
        {
            if (!Condition) return new List<TItem> { };

            IEnumerable<TItem> data = Data = Get(FromDate.Value, ToDate.Value);

            data = data.Select(t => { OnEachItem(t); return t; });

            if (FieldOrder.IsNotNull())
            {
                if (Dir == Const.DESC) data = data.OrderByDescending(t => t.Eval(FieldOrder));
                else data = data.OrderBy(t => t.Eval(FieldOrder));
            }

            if (Length > 0)
                data = data.Skip(Start).Take(Length).Select((t, i) => { t.Row = Start + i + 1; return t; });

            return data.ToList();
        }

        protected sealed override int GetTotal() => Data?.Count ?? 0;
        protected sealed override TItem GetSummary()
        {
            var item = new TItem { Total = Data?.Count };
            FormatSummary(item);
            return item;
        }
    }
}