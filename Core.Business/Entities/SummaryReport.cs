using Core.Business.Services;
using Core.DataBase.ADOProvider;
using System.Collections.Generic;
using System.Linq;
using System;
using Core.Extensions;

namespace Core.Business.Entities
{
    public abstract class SummaryReport<TKey, TItem> where TItem : IModelGet<TKey>
    {
        public IEnumerable<TItem> Get(DateTime fromDate, DateTime toDate)
        {
            var rdt = RangeDateTime.Get(fromDate, toDate);

            var data = Enumerable.Empty<TItem>();

            if (rdt.FromDate_InPeriod_1.IsNotNull())
                // data = data.Concat(GetInRangeDate(rdt.FromDate_InPeriod_1.Value, rdt.ToDate_InPeriod_1_Time.Value));
                data = data.Concat(GetInRangeDate(rdt.FromDate_InPeriod_1.Value, rdt.ToDate_InPeriod_1.Value));

            if (rdt.Month_InPeriod_From > 0)
            {
                if (rdt.Month_InPeriod_From == rdt.Month_InPeriod_To && rdt.Year_InPeriod_From == rdt.Year_InPeriod_To)
                    data = data.Concat(GetInMonthYear(rdt.MonthYear_InPeriod_From));
                else
                    data = data.Concat(GetInRangeMonthYear(rdt.MonthYear_InPeriod_From, rdt.MonthYear_InPeriod_To));
            }

            if (rdt.FromDate_InPeriod_2.IsNotNull())
                // data = data.Concat(GetInRangeDate(rdt.FromDate_InPeriod_2.Value, rdt.ToDate_InPeriod_2_Time.Value));
                data = data.Concat(GetInRangeDate(rdt.FromDate_InPeriod_2.Value, rdt.ToDate_InPeriod_2.Value));

            data = data.GroupBy(item => item.Key).Select(g =>
            {
                var item = g.First();
                Build(item, g);
                return item;
            });

            return data;
        }

        protected abstract void Build(TItem item, IEnumerable<TItem> groups);

        protected abstract List<TItem> GetInMonthYear     (int monthYear);
        protected abstract List<TItem> GetInRangeMonthYear(int fromMonthYear, int toMonthYear);
        protected abstract List<TItem> GetInRangeDate     (DateTime fromDate, DateTime toDate);
    }
}