using StajProje.Interfaces;
using StajProje.Models;
using StajProje.UnitOfWork;

namespace StajProje.Services
{
    public class PolygonService : IPolygonService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PolygonService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public List<Polygon> GetAll()
        {
            return _unitOfWork.Polygons.GetAll();
        }

        public Polygon GetById(int id)
        {
            return _unitOfWork.Polygons.GetById(id);
        }

        public Polygon Add(Polygon polygon)
        {
            var added = _unitOfWork.Polygons.Add(polygon);
            _unitOfWork.Complete();
            return added;
        }

        public Polygon Update(int id, Polygon updated)
        {
            var result = _unitOfWork.Polygons.Update(id, updated);
            _unitOfWork.Complete();
            return result;
        }

        public bool Delete(int id)
        {
            var success = _unitOfWork.Polygons.Delete(id);
            if (success)
                _unitOfWork.Complete();
            return success;
        }
    }
}