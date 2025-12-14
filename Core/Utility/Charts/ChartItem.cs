using Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Utility.Charts
{
    public static class ChartItemExtension
    {
        public static List<T> GetEmpty<T>(this int year, bool checkOldYear, Action<T> newItem = null) where T : IChartMonthItem, new()
        {
            var toMonth = checkOldYear ? (DateTime.Today.Year == year ? DateTime.Today.Month : (DateTime.Today.Year < year ? 0 : 12)) : 12;
            var monthYearNow = DateTime.Today.Year * 12 + DateTime.Today.Month;
            return Enumerable.Range(1, toMonth).Select((r, i) => 
            {
                var item = new T { Row = i + 1, Month = r, Year = year, Future = year * 12 + r > monthYearNow };
                newItem?.Invoke(item);
                return item;
            }).ToList();
        }

        public static List<T> GetEmpty<T>(this int month, int year, Action<T> newItem = null) where T : IChartDayItem, new()
        {
            var range = year.GetRangeDateInMonth(month);
            var dataReturn = range.From.RangeTo(range.To).Select((r, i) => 
            {
                var item = new T { Row = i + 1, Day = r.Day };
                newItem?.Invoke(item);
                return item;
            }).ToList();
            return dataReturn;
        }
    }

    public interface IChartMonthItem
    {
        int  Row    { set; get; }
        int  Year   { set; get; }
        int  Month  { set; get; }
        bool Future { set; get; }
    }

    public interface IChartDayItem
    {
        int Row { set; get; }
        int Day { set; get; }
    }
}