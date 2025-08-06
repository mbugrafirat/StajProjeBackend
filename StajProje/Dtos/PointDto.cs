using System.ComponentModel.DataAnnotations;

namespace StajProje.Dtos
{
    public class PointDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string WKT { get; set; }
        public double? X { get; set; }
        public double? Y { get; set; }

        public static PointDto FromModel(Models.Point point)
        {
            return new PointDto
            {
                Id = point.Id,
                Name = point.Name,
                WKT = point.WKT,
                X = point.Geometry != null ? (point.Geometry as NetTopologySuite.Geometries.Point)?.X : null,
                Y = point.Geometry != null ? (point.Geometry as NetTopologySuite.Geometries.Point)?.Y : null
            };
        }
    }
}