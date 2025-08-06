using StajProje.Data;
using StajProje.Interfaces;
using StajProje.Models;

namespace StajProje.Repositories
{
    public class PolygonRepository : IPolygonRepository
    {
        private readonly AppDbContext _context;

        public PolygonRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Polygon> GetAll()
        {
            return _context.Polygons.ToList();
        }

        public Polygon GetById(int id)
        {
            return _context.Polygons.Find(id);
        }

        public Polygon Add(Polygon polygon)
        {
            _context.Polygons.Add(polygon);
            return polygon;
        }

        public Polygon Update(int id, Polygon updated)
        {
            var existing = _context.Polygons.Find(id);
            if (existing == null) return null;

            existing.Name = updated.Name;
            existing.WKT = updated.WKT;
            existing.Geometry = updated.Geometry;

            return existing;
        }

        public bool Delete(int id)
        {
            var polygon = _context.Polygons.Find(id);
            if (polygon == null) return false;

            _context.Polygons.Remove(polygon);
            return true;
        }
    }
}