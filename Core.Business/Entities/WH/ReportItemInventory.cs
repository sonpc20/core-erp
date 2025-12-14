using Core.Business.Services;
using System;
using System.Collections.Generic;

namespace Core.Business.Entities.WH
{
    public class ReportItemInventory : Accumulated<ItemInventoryAccumulated, ItemInventoryDataAccumulated, string>, IQueryItemInventoryAccumulated
    {
        public int       CompanyId       { set; get; }
        public List<int> ItemIds         { set; get; }
        public int       CompanyBranchId { set; get; }

        protected override void OnPreviousItem(ItemInventoryAccumulated item, ItemInventoryDataAccumulated p) => item.PreviousCost = p.TotalCost;
        protected override void OnInPeriodItem(ItemInventoryAccumulated item, ItemInventoryDataAccumulated ip)
        {
            item.InPeriodCost_In  = ip.TotalCost_In;
            item.InPeriodCost_Out = ip.TotalCost_Out;
            item.InPeriodCost     = ip.TotalCost;
        }
        protected override void OnItemBeforeSum(ItemInventoryAccumulated item)
        {
            item.PreviousCost     = 0;
            item.InPeriodCost_In  = 0;
            item.InPeriodCost_Out = 0;
            item.InPeriodCost     = 0;
        }
        protected override void OnItemOnSum(ItemInventoryAccumulated item, ItemInventoryAccumulated gi)
        {
            item.PreviousCost     += gi.PreviousCost;
            item.InPeriodCost_In  += gi.InPeriodCost_In;
            item.InPeriodCost_Out += gi.InPeriodCost_Out;
            item.InPeriodCost     += gi.InPeriodCost;
        }
        protected override void OnResultItem(ItemInventoryAccumulated item) => item.FinalCost = item.PreviousCost + item.InPeriodCost;

        private TSource NewSource<TSource>(Action<TSource> action) where TSource : IQueryItemInventoryAccumulated, new()
        {
            var source = new TSource { CompanyId = CompanyId, ItemIds   = ItemIds };            
            action?.Invoke(source);
            return source;
        }

        protected override List<ItemInventoryDataAccumulated> GetInMonthYear     (int monthYear                     ) => NewSource<ItemInventoryByMonth.QueryInMonthYear>     (s => s.MonthYear = monthYear                                            ).Get<ItemInventoryDataAccumulated>();
        protected override List<ItemInventoryDataAccumulated> GetInRangeDate     (DateTime fromDate, DateTime toDate) => NewSource<ItemInventoryByDay.QueryInRangeDate>       (s => { s.FromDate = fromDate; s.ToDate = toDate; }                      ).Get<ItemInventoryDataAccumulated>();
        protected override List<ItemInventoryDataAccumulated> GetInRangeMonthYear(int fromMonthYear, int toMonthYear) => NewSource<ItemInventoryByMonth.QueryInRangeMonthYear>(s => { s.FromMonthYear = fromMonthYear; s.ToMonthYear = s.ToMonthYear; }).Get<ItemInventoryDataAccumulated>();
        protected override List<ItemInventoryDataAccumulated> GetLesserMonthYear (int monthYear                     ) => NewSource<ItemInventoryByMonth.QueryLesserMonthYear> (s => s.MonthYear = monthYear                                            ).Get<ItemInventoryDataAccumulated>();
    }
}