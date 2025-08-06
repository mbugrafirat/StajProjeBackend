using StajProje.Data;
using StajProje.Models;
using System.Collections.Generic;
using System.Linq;

namespace StajProje.Repositories
{
    public class PointRepository : IPointRepository
    {
        private readonly AppDbContext _context;

        public PointRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Point> GetAll()
        {
            return _context.Points.ToList();
        }

        public Point GetById(int id)
        {
            return _context.Points.Find(id);
        }

        public Point Add(Point point)
        {
            _context.Points.Add(point);
            _context.SaveChanges();
            return point;
        }

        public Point Update(int id, Point updatedPoint)
        {
            var existing = _context.Points.Find(id);
            if (existing == null) return null;

            existing.Name = updatedPoint.Name;
            existing.WKT = updatedPoint.WKT;
            existing.Geometry = updatedPoint.Geometry;

            _context.SaveChanges();
            return existing;
        }

        public bool Delete(int id)
        {
            var existing = _context.Points.Find(id);
            if (existing == null) return false;

            _context.Points.Remove(existing);
            _context.SaveChanges();
            return true;
        }
    }
}
