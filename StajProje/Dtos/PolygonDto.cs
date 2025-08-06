namespace StajProje.Dtos
{
    public class PolygonDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string WKT { get; set; }
        public List<double[]> Points { get; set; }

        public static PolygonDto FromModel(Models.Polygon polygon)
        {
            var points = new List<double[]>();

            if (polygon.Geometry is NetTopologySuite.Geometries.Polygon poly)
            {
                foreach (var coord in poly.ExteriorRing.Coordinates)
                {
                    points.Add(new double[] { coord.Y, coord.X }); // [lat, lng]
                }
            }

            return new PolygonDto
            {
                Id = polygon.Id,
                Name = polygon.Name,
                WKT = polygon.WKT,
                Points = points
            };
        }
    }
}