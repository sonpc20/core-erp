using System;
using System.Collections.Generic;
namespace Core.MapUtility
{
    public class AreaInfor
    {
        public Coordinate Min { private set; get; }
        public Coordinate Max { private set; get; }

        private double width = 0;
        /// <summary>
        /// Khoảng cách giữa các ô, hay chiều rộng hình chữ nhật nhỏ trong vùng diện tích(đơn vị  chiều dài) mét
        /// </summary>
        public double Width
        {
            set
            {
                width = value;
                LatStep = width * MapHelper.Constant.DeltaCoordinate;
                LngStep = LatStep / Math.Cos(Min.Lat * Math.PI / 180);

                MaxLatIndex = GetLatIndex(Max.Lat);
                MaxLngIndex = GetLngIndex(Max.Lng);
            }
            get => width;
        }
        
        public double LatStep { private set; get; }  // độ lệch vĩ độ, phụ thuộc và độ rộng, đơn vị độ        
        public double LngStep { private set; get; }  // độ lệch kinh độ, phụ thuộc và độ rộng

        public int MaxLatIndex { private set; get; }
        public int MaxLngIndex { private set; get; }

        public AreaInfor(Coordinate min, Coordinate max, int width)
        {
            Min = min;
            Max = max;
            Width = width;
        }

        private int GetLatIndex(double lat) => (int)((lat - Min.Lat) / LatStep);
        private int GetLngIndex(double lng) => (int)((lng - Min.Lng) / LngStep);
        public int GetCell(Coordinate latlng) => GetCell(latlng.Lat, latlng.Lng);
        public int GetCell(double lat, double lng) => GetLatIndex(lat) + GetLngIndex(lng) * MaxLatIndex;
        public int GetCell(float lat, float lng) => GetCell(lat, (double)lng);

        public IEnumerable<int> FindCell(Coordinate min, Coordinate max)
        {
            // Hình chữ nhật ABCD. 
            // A = LatMin,LngMin => Min
            // B = LatMax,LngMin
            // C = LatMax,LngMax => Max
            var b = new Coordinate(max.Lat, min.Lng);
            var cellA = GetCell(min);
            var cellB = GetCell(b);
            var cellC = GetCell(max);

            for(var i = cellA; i <= cellB; i++)
            {
                yield return i;
                var index = i + MaxLatIndex;
                while(index <= cellC)
                {
                    yield return index;
                    index += MaxLatIndex;
                }
            }
        }

        /// <summary>
        /// Tìm những ô xung quanh theo một tọa độ
        /// </summary>
        /// <param name="radius">Bán kính tính theo m</param>
        /// <param name="lat"></param>
        /// <param name="lng"></param>
        /// <returns></returns>
        public IEnumerable<int> FindCell(double radius, double lat, double lng)
        {
            var maxStep = (int)(radius / Width);
            var latIndex = GetLatIndex(lat);
            var lngIndex = GetLngIndex(lng);
            var step = 0;

            // Duyệt các ô xung quanh cho đến khi quá bán kính
            while (step <= maxStep)
            {
                var maxLat = latIndex + step;
                var minLat = latIndex - step;

                var maxLng = lngIndex + step;
                var minLng = lngIndex - step;

                for (var i = minLat; i <= maxLat; i++)
                {
                    if (i == minLat || i == maxLat)
                    {
                        for (int j = minLng; j <= maxLng; j++)
                            yield return i + j * MaxLatIndex;
                    }
                    else
                    {
                        yield return i + minLng * MaxLatIndex;
                        yield return i + maxLng * MaxLatIndex;
                    }
                }

                step++;
            }
        }

        public static AreaInfor VN = new AreaInfor("8.340809 102.052251", "23.534257 109.536247", 500);
    }
}