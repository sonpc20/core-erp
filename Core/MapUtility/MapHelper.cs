using System;
namespace Core.MapUtility
{
    public static class MapHelper
    {
        //private const double _MilesToNautical = 0.8684;

        /// <summary>
        /// Converts degrees to Radians.
        /// </summary>
        /// <returns>Returns a radian from degrees.</returns>
        public static double ToRadian(this float degree) => degree * Math.PI / 180.0;
        /// <summary>
        /// To degress from a radian value.
        /// </summary>
        /// <returns>Returns degrees from radians.</returns>
        public static double ToDegree(this double radian) => radian / Math.PI * 180.0;

        /// <summary>
        /// Calculates the distance between two points of latitude and longitude.
        /// Great Link - http://www.movable-type.co.uk/scripts/latlong.html
        /// </summary>
        /// <param name="coordinate1">First coordinate.</param>
        /// <param name="coordinate2">Second coordinate.</param>
        /// <param name="unitsOfLength">Sets the return value unit of length.</param>
        public static double Distance(float fromLat, float fromLng, float toLat, float toLng, UnitsOfLength unitsOfLength)
        {
            if (fromLng == 0 || fromLat == 0 || toLng == 0 || toLat == 0) return 0;
            if (fromLng == toLng && fromLat == toLat) return 0;

            var theta = fromLng - toLng;
            var distance = Math.Sin(fromLat.ToRadian()) * Math.Sin(toLat.ToRadian()) + Math.Cos(fromLat.ToRadian()) * Math.Cos(toLat.ToRadian()) * Math.Cos(theta.ToRadian());
            distance = Math.Acos(distance).ToDegree() * 60 * 1.1515;

            switch (unitsOfLength)
            {
                case UnitsOfLength.Kilometer: return distance * Constant.MilesToKilometers;
                case UnitsOfLength.NauticalMiles: return distance * Constant.MilesToNautical;
                default: return distance;
            }
        }

        /// <summary>
        /// check điểm trong hình chữ nhật
        /// chính là hình chữ nhật ngoại tiếp đường tròn
        /// </summary>
        /// <param name="point">điểm cần check</param>
        /// <param name="radius">bán kính</param>
        /// <param name="center">tâm đường tròn</param>
        /// <returns></returns>
        public static bool CheckPointInRectangle(Coordinate point, Coordinate center, double radius)
        {
            double deltaLat = radius * Constant.DeltaCoordinate;  // độ rộng vĩ độ            
            double deltaLng = deltaLat / Math.Cos(center.Lat * Math.PI / 180); // độ rộng vĩ độ            
            if (point.Lat > center.Lat + deltaLat || point.Lat < center.Lat - deltaLat) return false; // check điểm có nằm trong khoảng vĩ độ
            return !(point.Lng > center.Lng + deltaLng || point.Lng < center.Lng - deltaLng); // check điểm có nằm trong khoảng kinh độ
        }
        /// <summary>
        /// Hàm kiểm tra một điểm có nằm trong một đa giác hay không
        /// theo thuật toán xét xe nằm trên hay dưới đường thẳng của đa giac
        /// </summary>
        /// <param name="point">điểm cần check</param>
        /// <param name="polygon">list điểm của đa giác</param>
        /// <returns></returns>
        public static bool CheckPointInsidePolygon(Coordinate point, Coordinate[] polygon)
        {
            int cn = 0;
            for (int i = 0; i < polygon.Length - 1; i++)
            {
                if (((polygon[i].Lng <= point.Lng) && (polygon[i + 1].Lng > point.Lng)) || ((polygon[i].Lng > point.Lng) && (polygon[i + 1].Lng <= point.Lng)))
                {
                    double vt = (point.Lng - polygon[i].Lng) / (polygon[i + 1].Lng - polygon[i].Lng);
                    if (point.Lat < polygon[i].Lat + vt * (polygon[i + 1].Lat - polygon[i].Lat))
                        ++cn;
                }
            }
            return (cn & 1) == 1;
            // 0 if even (out), and 1 if odd (in)
        }

        /// <summary>
        /// XÁc định hướng
        /// </summary>
        public static byte Bearing(double Distance, byte _OldBearing, double _OldLongitude, double _OldLatitude, double Longitude, double Latitude)
        {
            //If longitude and latitude are not valid, don't change car's direction
            if (Longitude == 0 | Latitude == 0) return _OldBearing;

            //If distance between two cars is too small, retur old Bearing
            if (Distance < 0.02) return _OldBearing;

            //Calculate new direction
            double DeltaX = Latitude - _OldLatitude;
            double DeltaY = Longitude - _OldLongitude;
            double S = Math.Sqrt(Math.Pow(DeltaX, 2) + Math.Pow(DeltaY, 2));
            double G = Math.Acos(DeltaX / S);
            if (DeltaY < 0) G = 2 * Math.PI - G;
            G = Math.Round(4 * G / Math.PI);
            if (G > 7 || G < 0) G = 0;

            byte _bearing;
            try
            { _bearing = (byte)G; }
            catch
            { _bearing = 0; }

            return _bearing;
        }
        public static byte Bearing(double distance, byte oldBearing, Coordinate old, Coordinate now) => Bearing(distance, oldBearing, old.Lng, old.Lat, now.Lng, now.Lat);
        public class Constant
        {
            public const int EarthRadius = 6380000;                         // bán kính trái đất        
            public const double DeltaCoordinate = 0.0000089805297042448772; // hằng số delta tọa độ: delta= 180/pi*R(bán kính trái đất)
            public const double MilesToKilometers = 1.609344;
            public const double MilesToNautical = 0.8684;
        }
    }

    public enum UnitsOfLength
    {
        Kilometer,
        NauticalMiles
    }
}