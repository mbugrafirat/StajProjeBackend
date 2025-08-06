using StajProje.Interfaces;
using StajProje.Repositories;

namespace StajProje.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IPointRepository Points { get; }
        IPolygonRepository Polygons { get; }
        ILineRepository Lines { get; }
        int Complete();
    }
}