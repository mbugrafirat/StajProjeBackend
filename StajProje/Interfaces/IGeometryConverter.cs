using NetTopologySuite.Geometries;

namespace StajProje.Interfaces
{
    public interface IGeometryConverter
    {
        NetTopologySuite.Geometries.Geometry WktToGeometry(string wkt);
        string GeometryToWkt(NetTopologySuite.Geometries.Geometry geometry);
        NetTopologySuite.Geometries.Point CreatePoint(double x, double y);
        LineString CreateLineString(Coordinate[] coordinates);
        Polygon CreatePolygon(Coordinate[] coordinates);
    }
}