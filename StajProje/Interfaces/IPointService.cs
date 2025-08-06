using StajProje.Models;
using System.Collections.Generic;

namespace StajProje.Interfaces
{
    public interface IPointService
    {
        List<Point> GetAll();
        Point GetById(int id);
        Point Add(Point point);
        Point Update(int id, Point updated);
        bool Delete(int id);
    }
}
