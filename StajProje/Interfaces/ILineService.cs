using StajProje.Models;

namespace StajProje.Interfaces
{
    public interface ILineService
    {
        List<Line> GetAll();
        Line GetById(int id);
        Line Add(Line line);
        Line Update(int id, Line updated);
        bool Delete(int id);
    }
}
