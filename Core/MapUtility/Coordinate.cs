using Core.Extensions;
using System;
namespace Core.MapUtility
{
    /// <summary>
    /// định nghĩa tọa độ điểm
    /// </summary>
    public class Coordinate : IComparable<Coordinate>
    {
        /// <summary>
        /// Convert một str ra tọa độ
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static implicit operator Coordinate(string str)
        {
            if (str.IsNull()) return null;
            var latlng = str.Split(' ');
            if (latlng.Length != 2) return null;
            return new Coordinate(Convert.ToSingle(latlng[0]), Convert.ToSingle(latlng[1]));
        }

        public float Lng { get; private set; }
        public float Lat { get; private set; }

        /// <summary>
        /// khởi tạo điểm
        /// </summary>
        /// <param name="lng">kinh độ</param>
        /// <param name="lat">vĩ độ</param>
        public Coordinate(float lat, float lng)
        {
            Lng = lng;
            Lat = lat;
        }
        public override string ToString() => $"{Lat} {Lng}";
        public int CompareTo(Coordinate other)
        {
            if (Lat > other.Lat) return 1;
            if (Lat < other.Lat) return -1;
            else return 0;
        }

        public bool IsEmpty => Lng == 0 || Lat == 0;

        public static double operator -(Coordinate c1, Coordinate c2) => MapHelper.Distance(c1.Lat, c1.Lng, c2.Lat, c2.Lng, UnitsOfLength.Kilometer);
        public static readonly Coordinate Empty = new Coordinate(0, 0);
        public bool IsBetween(Coordinate min, Coordinate max) => min.Lat <= Lat && Lat <= max.Lat && min.Lng <= Lng && Lng <= max.Lng;
    }
}