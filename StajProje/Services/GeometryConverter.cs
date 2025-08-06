using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using StajProje.Interfaces;

namespace StajProje.Services
{
    public class GeometryConverter : IGeometryConverter
    {
        private readonly WKTReader _wktReader;
        private readonly WKTWriter _wktWriter;
        private readonly GeometryFactory _geometryFactory;

        public GeometryConverter()
        {
            _geometryFactory = new GeometryFactory();
            _wktReader = new WKTReader(_geometryFactory);
            _wktWriter = new WKTWriter();
        }

        public NetTopologySuite.Geometries.Geometry WktToGeometry(string wkt)
        {
            if (string.IsNullOrEmpty(wkt)) return null;

            try
            {
                return _wktReader.Read(wkt);
            }
            catch (Exception ex)
            {
                throw new ArgumentException($"Invalid WKT: {wkt}", ex);
            }
        }

        public string GeometryToWkt(NetTopologySuite.Geometries.Geometry geometry)
        {
            if (geometry == null) return string.Empty;
            return _wktWriter.Write(geometry);
        }

        public NetTopologySuite.Geometries.Point CreatePoint(double x, double y)
        {
            return _geometryFactory.CreatePoint(new Coordinate(x, y));
        }

        public LineString CreateLineString(Coordinate[] coordinates)
        {
            return _geometryFactory.CreateLineString(coordinates);
        }

        public Polygon CreatePolygon(Coordinate[] coordinates)
        {
            // Polygon için ring kapalı olmalı (first == last)
            if (coordinates.Length > 0 && !coordinates[0].Equals(coordinates[^1]))
            {
                var closedCoords = new Coordinate[coordinates.Length + 1];
                Array.Copy(coordinates, closedCoords, coordinates.Length);
                closedCoords[^1] = coordinates[0];
                coordinates = closedCoords;
            }

            return _geometryFactory.CreatePolygon(coordinates);
        }
    }
}