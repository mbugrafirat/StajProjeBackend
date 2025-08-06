using StajProje.Interfaces;
using StajProje.Models;
using StajProje.UnitOfWork;

namespace StajProje.Services
{
    public class LineService : ILineService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LineService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public List<Line> GetAll()
        {
            return _unitOfWork.Lines.GetAll();
        }

        public Line GetById(int id)
        {
            return _unitOfWork.Lines.GetById(id);
        }

        public Line Add(Line line)
        {
            var added = _unitOfWork.Lines.Add(line);
            _unitOfWork.Complete();
            return added;
        }

        public Line Update(int id, Line updated)
        {
            var result = _unitOfWork.Lines.Update(id, updated);
            _unitOfWork.Complete();
            return result;
        }

        public bool Delete(int id)
        {
            var success = _unitOfWork.Lines.Delete(id);
            if (success)
                _unitOfWork.Complete();
            return success;
        }
    }
}