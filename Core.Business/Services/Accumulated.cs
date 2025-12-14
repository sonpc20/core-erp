using Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Business.Services
{
    public abstract class Accumulated<TItem, TDataItem, TKey> where TItem : class, IAccumulatedItem<TKey>, new() where TDataItem : IAccumulatedDataItem<TKey>
    {
        public List<TItem> Get(DateTime fromDate, DateTime toDate)
        {
            var rdt = RangeDateTime.Get(fromDate, toDate);

            IEnumerable<TDataItem> previous = GetLesserMonthYear(rdt.MonthYear_Previous);
            if (rdt.FromDate_Previous.IsNotNull())
                previous = previous.Concat(GetInRangeDate(rdt.FromDate_Previous.Value, rdt.ToDate_Previous.Value));

            IEnumerable<TDataItem> inPeriod = Enumerable.Empty<TDataItem>();
            if (rdt.FromDate_InPeriod_1.IsNotNull())
                inPeriod = inPeriod.Concat(GetInRangeDate(rdt.FromDate_InPeriod_1.Value, rdt.ToDate_InPeriod_1.Value));

            if (rdt.Month_InPeriod_From > 0)
            {
                if (rdt.Month_InPeriod_From == rdt.Month_InPeriod_To && rdt.Year_InPeriod_From == rdt.Year_InPeriod_To)
                    inPeriod = inPeriod.Concat(GetInMonthYear(rdt.MonthYear_InPeriod_From));
                else
                    inPeriod = inPeriod.Concat(GetInRangeMonthYear(rdt.MonthYear_InPeriod_From, rdt.MonthYear_InPeriod_To));
            }

            if (rdt.FromDate_InPeriod_2.IsNotNull())
                inPeriod = inPeriod.Concat(GetInRangeDate(rdt.FromDate_InPeriod_2.Value, rdt.ToDate_InPeriod_2.Value));

            var dataPrevious = previous.Select(p =>
            {
                var item = new TItem { Key = p.Key };
                OnNewItem(item, p);
                item.Previous = p.Total;
                OnPreviousItem(item, p);
                return item;
            });
            var dataInPeriod = inPeriod.Select(ip => 
            {
                var item = new TItem { Key = ip.Key };
                OnNewItem(item, ip);
                item.InPeriod_In  = ip.InValue;
                item.InPeriod_Out = ip.OutValue;
                item.InPeriod     = ip.Total;
                OnInPeriodItem(item, ip);
                return item;
            });

            var data = dataPrevious.Concat(dataInPeriod)
                       .GroupBy(t => t.Key)
                       .Select(g =>
                       {
                           var item = new TItem { Key = g.Key }; //g.First();

                           item.Previous     = 0;
                           item.InPeriod_In  = 0;
                           item.InPeriod_Out = 0;
                           item.InPeriod     = 0;

                           OnItemBeforeSum(item);

                           foreach(var gi in g)
                           {
                               item.Previous     += gi.Previous;
                               item.InPeriod_In  += gi.InPeriod_In;
                               item.InPeriod_Out += gi.InPeriod_Out;
                               item.InPeriod     += gi.InPeriod;

                               OnItemOnSum(item, gi);
                           }    

                           item.Final        = item.Previous + item.InPeriod;
                           OnResultItem(item);
                           return item;
                       });

            return data.ToList();
        }

        protected virtual void OnItemBeforeSum(TItem item                   ) { }
        protected virtual void OnItemOnSum    (TItem item, TItem    gi      ) { }
                                                                                    
        protected virtual void OnPreviousItem(TItem item, TDataItem p       ) { }
        protected virtual void OnInPeriodItem(TItem item, TDataItem ip      ) { }

        protected virtual void OnNewItem     (TItem item, TDataItem dataItem) { }
        protected virtual void OnResultItem  (TItem item)                     { }

        protected abstract List<TDataItem> GetLesserMonthYear (int monthYear);
        protected abstract List<TDataItem> GetInMonthYear     (int monthYear);
        protected abstract List<TDataItem> GetInRangeMonthYear(int fromMonthYear, int toMonthYear);
        protected abstract List<TDataItem> GetInRangeDate     (DateTime fromDate, DateTime toDate);
    }

    public class RangeDateTime
    {
        public int       Month_Previous     { set; get; }
        public int       Year_Previous      { set; get; }
        public int       MonthYear_Previous      => Month_Previous + Year_Previous * 12;

        public DateTime? FromDate_Previous   { set; get; }
        public DateTime? ToDate_Previous     { set; get; }

        public DateTime? FromDate_InPeriod_1 { set; get; }
        public DateTime? ToDate_InPeriod_1   { set; get; }

        public int       Month_InPeriod_From { set; get; }
        public int       Year_InPeriod_From  { set; get; }
        public int       MonthYear_InPeriod_From => Month_InPeriod_From + Year_InPeriod_From * 12;

        public int       Month_InPeriod_To   { set; get; }
        public int       Year_InPeriod_To    { set; get; }
        public int       MonthYear_InPeriod_To   => Month_InPeriod_To + Year_InPeriod_To * 12;

        public DateTime? FromDate_InPeriod_2 { set; get; }
        public DateTime? ToDate_InPeriod_2   { set; get; }

        public static RangeDateTime Get(DateTime fromDate, DateTime toDate)
        {
            var rdt = new RangeDateTime { };

            var fromMonth = fromDate.Month;
            var fromYear  = fromDate.Year;

            var startDateOfMonthFromDate = new DateTime(fromYear, fromMonth, 1);

            var endDateOfMonthFromDate = startDateOfMonthFromDate.AddMonths(1).AddSeconds(-1);

            if (startDateOfMonthFromDate != fromDate)
            {
                rdt.FromDate_Previous = startDateOfMonthFromDate;
                rdt.ToDate_Previous   = fromDate.AddSeconds(-1);
            }

            var toMonth = toDate.Month;
            var toYear = toDate.Year;

            var startDateOfMonthToDate = new DateTime(toYear, toMonth, 1);
            var endDateOfMonthToDate   = startDateOfMonthToDate.AddMonths(1).AddSeconds(-1);

            rdt.Month_Previous = startDateOfMonthFromDate.AddDays(-1).Month;
            rdt.Year_Previous  = startDateOfMonthFromDate.AddDays(-1).Year;

            if (startDateOfMonthFromDate != fromDate)
            {
                if (toDate <= endDateOfMonthFromDate)
                {
                    rdt.FromDate_InPeriod_1 = fromDate;
                    rdt.ToDate_InPeriod_1 = toDate;
                }
                else
                {
                    if (toDate == endDateOfMonthToDate)
                    {
                        var endDateOfMonthFromDate_plus_1 = endDateOfMonthFromDate.AddDays(1);
                        rdt.FromDate_InPeriod_1 = fromDate;
                        //rdt.ToDate_InPeriod_1 = endDateOfMonthFromDate_plus_1.AddSeconds(-1);
                        rdt.ToDate_InPeriod_1 = endDateOfMonthFromDate.AddSeconds(-1);

                        rdt.Month_InPeriod_From = endDateOfMonthFromDate_plus_1.Month;
                        rdt.Year_InPeriod_From  = endDateOfMonthFromDate_plus_1.Year;

                        rdt.Month_InPeriod_To = endDateOfMonthToDate.Month;
                        rdt.Year_InPeriod_To  = endDateOfMonthToDate.Year;
                    }
                    else
                    {
                        if (startDateOfMonthToDate == endDateOfMonthFromDate.Date.AddDays(1))
                        {
                            rdt.FromDate_InPeriod_1 = fromDate;
                            rdt.ToDate_InPeriod_1   = toDate;
                        }
                        else
                        {
                            rdt.FromDate_InPeriod_1 = fromDate;
                            rdt.ToDate_InPeriod_1   = endDateOfMonthFromDate;
                            rdt.FromDate_InPeriod_2 = startDateOfMonthToDate;
                            rdt.ToDate_InPeriod_2   = toDate;

                            var endDateOfMonthFromDate_plus_1 = endDateOfMonthFromDate.Date.AddDays(1);
                            rdt.Month_InPeriod_From           = endDateOfMonthFromDate_plus_1.Month;
                            rdt.Year_InPeriod_From            = endDateOfMonthFromDate_plus_1.Year;

                            var startDateOfMonthToDate_sub_1  = startDateOfMonthToDate.AddDays(-1);
                            rdt.Month_InPeriod_To             = startDateOfMonthToDate_sub_1.Month;
                            rdt.Year_InPeriod_To              = startDateOfMonthToDate_sub_1.Year;
                        }
                    }
                }
            }
            else
            {
                if (toDate == endDateOfMonthFromDate)
                {
                    rdt.Month_InPeriod_From = fromMonth;
                    rdt.Year_InPeriod_From  = fromYear;

                    rdt.Month_InPeriod_To   = fromMonth;
                    rdt.Year_InPeriod_To    = fromYear;
                }
                else if (toDate < endDateOfMonthFromDate)
                {
                    rdt.FromDate_InPeriod_1 = startDateOfMonthFromDate;
                    rdt.ToDate_InPeriod_1   = toDate;
                }
                else
                {
                    if (toDate == endDateOfMonthToDate)
                    {
                        rdt.Month_InPeriod_From = fromMonth;
                        rdt.Year_InPeriod_From  = fromYear;
                        rdt.Month_InPeriod_To   = toMonth;
                        rdt.Year_InPeriod_To    = toYear;
                    }
                    else
                    {
                        rdt.Month_InPeriod_From = fromMonth;
                        rdt.Year_InPeriod_From  = fromYear;

                        rdt.Month_InPeriod_To = startDateOfMonthToDate.AddDays(-1).Month;
                        rdt.Year_InPeriod_To  = startDateOfMonthToDate.AddDays(-1).Year;

                        rdt.FromDate_InPeriod_1 = startDateOfMonthToDate;
                        rdt.ToDate_InPeriod_1   = toDate;
                    }
                }
            }

            return rdt;
        }
    }
    public interface IAccumulatedItem<TKey>
    {
        TKey    Key          { set; get; }
        decimal Previous     { set; get; }

        decimal InPeriod_In  { set; get; }
        decimal InPeriod_Out { set; get; }
        decimal InPeriod     { set; get; }

        decimal Final        { set; get; }
    }
    public interface IAccumulatedDataItem<TKey>
    {
        TKey    Key      { get; }
        decimal InValue  { get; }
        decimal OutValue { get; }
        decimal Total    { get; }
    }
}