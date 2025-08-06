using Microsoft.AspNetCore.Mvc;
using StajProje.Dtos;
using StajProje.Interfaces;
using StajProje.Models;
using StajProje.Services;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace StajProje.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PointController : ControllerBase
    {
        private readonly IPointService _pointService;
        private readonly IGeometryConverter _geometryConverter;

        public PointController(IPointService pointService, IGeometryConverter geometryConverter)
        {
            _pointService = pointService;
            _geometryConverter = geometryConverter;
        }

        [HttpGet]
        public ActionResult<GenericResponse<List<PointDto>>> GetAllPoints()
        {
            var data = _pointService.GetAll()
                        .Select(PointDto.FromModel)
                        .ToList();

            return Ok(new GenericResponse<List<PointDto>>
            {
                Success = true,
                Message = "Tüm noktalar başarıyla getirildi.",
                Data = data
            });
        }

        [HttpGet("{id}")]
        public ActionResult<GenericResponse<PointDto>> GetById(int id)
        {
            var point = _pointService.GetById(id);
            if (point == null)
            {
                return NotFound(new GenericResponse<PointDto>
                {
                    Success = false,
                    Message = $"ID {id} bulunamadı.",
                    Data = null
                });
            }

            return Ok(new GenericResponse<PointDto>
            {
                Success = true,
                Message = $"ID {id} başarıyla getirildi.",
                Data = PointDto.FromModel(point)
            });
        }

        [HttpPost]
        public ActionResult<GenericResponse<PointDto>> AddPoint([FromBody] PointCreateDto dto)
        {
            string wkt = $"POINT({dto.PointX.ToString(CultureInfo.InvariantCulture)} {dto.PointY.ToString(CultureInfo.InvariantCulture)})";

            var geometry = _geometryConverter.WktToGeometry(wkt);

            var newPoint = new Point
            {
                Name = dto.Name,
                WKT = wkt,
                Geometry = geometry
            };

            var added = _pointService.Add(newPoint);

            return Ok(new GenericResponse<PointDto>
            {
                Success = true,
                Message = "Yeni nokta başarıyla eklendi.",
                Data = PointDto.FromModel(added)
            });
        }

        [HttpPut("{id}")]
        public ActionResult<GenericResponse<PointDto>> UpdatePoint(int id, [FromBody] PointCreateDto dto)
        {
            string wkt = $"POINT({dto.PointX.ToString(CultureInfo.InvariantCulture)} {dto.PointY.ToString(CultureInfo.InvariantCulture)})";
            var geometry = _geometryConverter.WktToGeometry(wkt);

            var updated = new Point
            {
                Name = dto.Name,
                WKT = wkt,
                Geometry = geometry
            };

            var result = _pointService.Update(id, updated);
            if (result == null)
            {
                return NotFound(new GenericResponse<PointDto>
                {
                    Success = false,
                    Message = $"ID {id} bulunamadı.",
                    Data = null
                });
            }

            return Ok(new GenericResponse<PointDto>
            {
                Success = true,
                Message = $"ID {id} başarıyla güncellendi.",
                Data = PointDto.FromModel(result)
            });
        }

        [HttpDelete("{id}")]
        public ActionResult<GenericResponse<string>> DeletePoint(int id)
        {
            var deleted = _pointService.Delete(id);
            if (!deleted)
            {
                return NotFound(new GenericResponse<string>
                {
                    Success = false,
                    Message = $"ID {id} bulunamadı.",
                    Data = null
                });
            }

            return Ok(new GenericResponse<string>
            {
                Success = true,
                Message = "Silme işlemi başarılı.",
                Data = $"ID {id} silindi."
            });
        }
    }
}
