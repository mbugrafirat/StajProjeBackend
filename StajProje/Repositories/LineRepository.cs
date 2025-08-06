using StajProje.Data;
using StajProje.Interfaces;
using StajProje.Models;

namespace StajProje.Repositories
{
    public class LineRepository : ILineRepository
    {
        private readonly AppDbContext _context;

        public LineRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Line> GetAll()
        {
            return _context.Lines.ToList();
        }

        public Line GetById(int id)
        {
            return _context.Lines.Find(id);
        }

        public Line Add(Line line)
        {
            _context.Lines.Add(line);
            return line;
        }

        public Line Update(int id, Line updated)
        {
            var existing = _context.Lines.Find(id);
            if (existing == null) return null;

            existing.Name = updated.Name;
            existing.WKT = updated.WKT;
            existing.Geometry = updated.Geometry;

            return existing;
        }

        public bool Delete(int id)
        {
            var line = _context.Lines.Find(id);
            if (line == null) return false;

            _context.Lines.Remove(line);
            return true;
        }
    }
}