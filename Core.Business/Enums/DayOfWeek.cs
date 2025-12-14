using Core.Attributes;
using Core.Extensions;
namespace Core.Business.Enums
{
    public enum DayOfWeek : byte
    {
        [DayOfWeek(Name = "Chủ nhật", Acronym = "CN")] Sunday = 0,
        [DayOfWeek(Name = "Thứ 2",    Acronym = "T2")] Monday = 1,
        [DayOfWeek(Name = "Thứ 3",    Acronym = "T3")] Tuesday = 2,
        [DayOfWeek(Name = "Thứ 4",    Acronym = "T4")] Wednesday = 3,
        [DayOfWeek(Name = "Thứ 5",    Acronym = "T5")] Thursday = 4,
        [DayOfWeek(Name = "Thứ 6",    Acronym = "T6")] Friday = 5,
        [DayOfWeek(Name = "Thứ 7",    Acronym = "T7")] Saturday = 6,
    }

    public class DayOfWeekAttribute : FieldInfoAttribute
    {
        private string acronym = string.Empty;
        public string Acronym { set => acronym = value; get => acronym.Translate(); }
    }

    public static class MyDayOfWeek
    {
        public static bool Equal(this DayOfWeek d, System.DayOfWeek dw) => (byte)d == (byte)dw;
        public static bool Equal(this System.DayOfWeek dw, DayOfWeek d) => d.Equal(dw);
    }
}