using System.Collections.Generic;
using System.Linq;
using Core.Extensions;
namespace Core.MapUtility
{
    /// <summary>
    /// Polygon
    /// </summary>
    public class Polygon : IShape
    {
        /// <summary>
        /// Danh sách các đỉnh
        /// </summary>
        public List<Coordinate> Points { get; set; } = new List<Coordinate>();

        /// <summary>
        /// Kiểm tra xem một điểm có nằm ở trong hay không
        /// </summary>
        /// <param name="point"></param>
        /// <returns></returns>
        public bool IsPointIn(Coordinate point)
        {
            bool isIn = false;

            int i, j = 0;
            for (i = 0, j = Points.Count - 1; i < Points.Count; j = i++)
            {
                if (((Points[i].Lng <= point.Lng && point.Lng < Points[j].Lng) || (Points[j].Lng <= point.Lng && point.Lng < Points[i].Lng)) &&
                    (point.Lat < (Points[j].Lat - Points[i].Lat) * (point.Lng - Points[i].Lng) / (Points[j].Lng - Points[i].Lng) + Points[i].Lat))
                {
                    isIn = !isIn;
                }
            }

            return isIn;
        }

        private Coordinate center = null;
        /// <summary>
        /// Tâm polygon
        /// </summary>
        public Coordinate Center
        {
            get
            {
                if (Points.Count == 0) return null;
                if (center == null)
                {
                    int index = Points.Count - 1;
                    if (Points[0].Lat == Points[index].Lat && Points[0].Lng == Points[index].Lng)
                    {
                        var pp = Points.ToList(); pp.RemoveAt(index);
                        center = new Coordinate(pp.Average(p => p.Lng), Points.Average(p => p.Lat));
                    }
                    else
                    {
                        center = new Coordinate(Points.Average(p => p.Lng), Points.Average(p => p.Lat));
                    }
                }
                return center;
            }
        }

        /// <summary>
        /// Convert một string ra polygon
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static implicit operator Polygon(string str)
        {
            // nếu str rỗng thì làm gì có polygon mà tạo
            if (str.IsNull()) return new Polygon();

            // Tọa độ đỉnh
            var points = str.Split(',').Where(p => p.IsNotNull()).Select<string, Coordinate>(p => p).Where(p => p.IsNotNull()).ToList();

            // Kiểm tra điểm đầu vào điểm cuối.
            if (points.Count > 2)
            {
                int index = points.Count - 1;
                if (points[0].Lat != points[index].Lat || points[0].Lng != points[index].Lng)
                    points.Add(new Coordinate(points[0].Lat, points[0].Lng));
            }

            // return polygon
            return points.Count == 0 ? new Polygon() : new Polygon { Points = points };
        }
    }
}
