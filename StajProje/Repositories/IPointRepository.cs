using StajProje.Models;
using System.Collections.Generic;

namespace StajProje.Repositories
{
    public interface IPointRepository
    {
        List<Point> GetAll();
        Point GetById(int id);
        Point Add(Point point);
        Point Update(int id, Point updatedPoint);
        bool Delete(int id);
    }
}
