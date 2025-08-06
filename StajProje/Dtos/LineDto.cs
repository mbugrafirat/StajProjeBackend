using NetTopologySuite.Geometries;

namespace StajProje.Dtos
{
    public class LineDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string WKT { get; set; }
        public List<double[]> Points { get; set; }

        public static LineDto FromModel(Models.Line line)
        {
            var points = new List<double[]>();

            if (line.Geometry is LineString lineString)
            {
                foreach (var coord in lineString.Coordinates)
                {
                    points.Add(new double[] { coord.Y, coord.X }); // [lat, lng]
                }
            }

            return new LineDto
            {
                Id = line.Id,
                Name = line.Name,
                WKT = line.WKT,
                Points = points
            };
        }
    }
}