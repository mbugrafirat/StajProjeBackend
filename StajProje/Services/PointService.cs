using StajProje.Interfaces;
using StajProje.Models;
using StajProje.UnitOfWork;
using System.Collections.Generic;

namespace StajProje.Services
{
    public class PointService : IPointService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PointService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public List<Point> GetAll()
        {
            return _unitOfWork.Points.GetAll();
        }

        public Point GetById(int id)
        {
            return _unitOfWork.Points.GetById(id);
        }

        public Point Add(Point point)
        {
            var added = _unitOfWork.Points.Add(point);
            _unitOfWork.Complete(); // SaveChanges çağrısı burada
            return added;
        }

        public Point Update(int id, Point updated)
        {
            var result = _unitOfWork.Points.Update(id, updated);
            _unitOfWork.Complete(); // SaveChanges
            return result;
        }

        public bool Delete(int id)
        {
            var success = _unitOfWork.Points.Delete(id);
            if (success)
                _unitOfWork.Complete(); // SaveChanges
            return success;
        }
    }
}
