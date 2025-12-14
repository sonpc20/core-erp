using System;

namespace Core.Extensions
{
    public static class Int32Extension
    {
        public static bool NullOrZero(this int? value) => value == null || value == 0;
        public static bool NotNullAndEqual(this int? t1, int? t2) => !t1.NullOrZero() && !t2.NullOrZero() && t1 == t2;
        public static bool NullOrZero(this byte? value) => value == null || value == 0;

        public static int Ceiling(this int value, int number)
        {
            int ten = 10;
            var b = value;
            value /= ten;

            int pow = (int)Math.Pow(10, number);

            while (value > 0)
            {
                ten *= 10;
                value /= ten;
                if (pow == ten) break;
            }

            return (int)Math.Ceiling((decimal)b / ten) * ten;
        }

        public static MonthYear ToMonthYear(this int monthYear)
        {
            var year = (int)Math.Floor((decimal)monthYear / 12);
            var month = monthYear % 12;
            if (month == 0)
            {
                month = 12;
                year--;
            }

            return new MonthYear { Month = month, Year = year };
        }
    }

    public class MonthYear
    {
        public int Month { set; get; }
        public int Year { set; get; }
    }
}