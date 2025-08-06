using StajProje.Models;

namespace StajProje.Interfaces
{
    public interface IPolygonService
    {
        List<Polygon> GetAll();
        Polygon GetById(int id);
        Polygon Add(Polygon polygon);
        Polygon Update(int id, Polygon updated);
        bool Delete(int id);
    }
}