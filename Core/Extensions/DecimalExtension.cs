using System;
using System.Globalization;

namespace Core.Extensions
{
    public static class DecimalExtension
    {
        public static bool NullOrZero(this decimal? value) => value == null || value == 0;
        public static decimal? ZeroToNull(this decimal value) => value == 0 ? (decimal?)null : value;

        public static decimal? RoundNumberFloor(this decimal? num, int? scale = 2) => RoundNumberHelper(num, scale, "floor");
        public static decimal? RoundNumberCeil(this decimal? num, int? scale = 2) => RoundNumberHelper(num, scale, "ceil");

        private static decimal? RoundNumberHelper(decimal? num, int? scale, string method)
        {
            if (num == null) return null;
            if (scale == null) scale = 2;

            decimal powScale = (decimal)Math.Pow(10, (int)scale);
            decimal powScale_1 = (decimal)Math.Pow(10, (int)(scale + 1));

            decimal number = Math.Round((decimal)num * powScale) / powScale;
            if ((decimal)num - number > 0)
            {
                decimal number1 = number * powScale;
                decimal percent = (MathCeilOrFloor((2 * Math.Round(((decimal)num - number) * powScale_1) / 10), method) / powScale) * powScale;
                return (number1 + percent) / powScale;
            }
            else
            {
                return number;
            }
        }
        private static decimal MathCeilOrFloor(decimal value, string method) => method == "ceil" ? Math.Ceiling(value) : Math.Floor(value);

        public static string FormatFloat(decimal? num, int? scale = 2)
        {
            if (num == null) return string.Empty;

            string numStr = num.ToString();
            string[] parts = numStr.Split('.');

            string integerPart = parts[0];
            string decimalPart = parts.Length > 1 ? parts[1] : string.Empty;

            if (scale == null || scale < 0) scale = 2;

            if (decimalPart.Length > scale) decimalPart = decimalPart.Substring(0, scale.Value);
            var formattedIntegerPart = int.Parse(integerPart).ToString("N0", CultureInfo.InvariantCulture);

            return !string.IsNullOrEmpty(decimalPart) ? $"{formattedIntegerPart}.{decimalPart}" : formattedIntegerPart;
        }
        public static string FormatRoundNumberCeil(this decimal? data, int? scale = 2) => FormatFloat(RoundNumberCeil(data, scale));
        public static string FormatRoundNumberCeil(this decimal data, int? scale = 2) => FormatFloat(RoundNumberCeil(data, scale));
        public static string FormatRoundNumberFloor(this decimal? data, int? scale = 2) => FormatFloat(RoundNumberFloor(data, scale));
    }
}