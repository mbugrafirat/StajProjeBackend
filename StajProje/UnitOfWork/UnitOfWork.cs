using StajProje.Data;
using StajProje.Interfaces;
using StajProje.Repositories;

namespace StajProje.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IPointRepository Points { get; private set; }
        public IPolygonRepository Polygons { get; private set; }
        public ILineRepository Lines { get; private set; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Points = new PointRepository(_context);
            Polygons = new PolygonRepository(_context);
            Lines = new LineRepository(_context);
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}