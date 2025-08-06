using Microsoft.AspNetCore.Mvc;
using StajProje.Dtos;
using StajProje.Interfaces;
using StajProje.Models;
using NetTopologySuite.Geometries;

namespace StajProje.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LineController : ControllerBase
    {
        private readonly ILineService _lineService;
        private readonly IGeometryConverter _geometryConverter;

        public LineController(ILineService lineService, IGeometryConverter geometryConverter)
        {
            _lineService = lineService;
            _geometryConverter = geometryConverter;
        }

        [HttpGet]
        public ActionResult<GenericResponse<List<LineDto>>> GetAllLines()
        {
            var data = _lineService.GetAll()
                        .Select(LineDto.FromModel)
                        .ToList();

            return Ok(new GenericResponse<List<LineDto>>
            {
                Success = true,
                Message = "Tüm çizgiler başarıyla getirildi.",
                Data = data
            });
        }

        [HttpGet("{id}")]
        public ActionResult<GenericResponse<LineDto>> GetById(int id)
        {
            var line = _lineService.GetById(id);
            if (line == null)
            {
                return NotFound(new GenericResponse<LineDto>
                {
                    Success = false,
                    Message = $"ID {id} bulunamadı.",
                    Data = null
                });
            }

            return Ok(new GenericResponse<LineDto>
            {
                Success = true,
                Message = $"ID {id} başarıyla getirildi.",
                Data = LineDto.FromModel(line)
            });
        }

        [HttpPost]
        public ActionResult<GenericResponse<LineDto>> AddLine([FromBody] LineCreateDto dto)
        {
            if (dto.Points == null || dto.Points.Count < 2)
            {
                return BadRequest(new GenericResponse<LineDto>
                {
                    Success = false,
                    Message = "Çizgi için en az 2 nokta gereklidir.",
                    Data = null
                });
            }

            var coordinates = dto.Points.Select(p => new Coordinate(p[1], p[0])).ToArray(); // [lng, lat]
            var lineString = _geometryConverter.CreateLineString(coordinates);
            string wkt = _geometryConverter.GeometryToWkt(lineString);

            var newLine = new StajProje.Models.Line
            {
                Name = dto.Name,
                WKT = wkt,
                Geometry = lineString
            };

            var added = _lineService.Add(newLine);

            return Ok(new GenericResponse<LineDto>
            {
                Success = true,
                Message = "Yeni çizgi başarıyla eklendi.",
                Data = LineDto.FromModel(added)
            });
        }

        [HttpPut("{id}")]
        public ActionResult<GenericResponse<LineDto>> UpdateLine(int id, [FromBody] LineCreateDto dto)
        {
            if (dto.Points == null || dto.Points.Count < 2)
            {
                return BadRequest(new GenericResponse<LineDto>
                {
                    Success = false,
                    Message = "Çizgi için en az 2 nokta gereklidir.",
                    Data = null
                });
            }

            var coordinates = dto.Points.Select(p => new Coordinate(p[1], p[0])).ToArray();
            var lineString = _geometryConverter.CreateLineString(coordinates);
            string wkt = _geometryConverter.GeometryToWkt(lineString);

            var updated = new StajProje.Models.Line
            {
                Name = dto.Name,
                WKT = wkt,
                Geometry = lineString
            };

            var result = _lineService.Update(id, updated);
            if (result == null)
            {
                return NotFound(new GenericResponse<LineDto>
                {
                    Success = false,
                    Message = $"ID {id} bulunamadı.",
                    Data = null
                });
            }

            return Ok(new GenericResponse<LineDto>
            {
                Success = true,
                Message = $"ID {id} başarıyla güncellendi.",
                Data = LineDto.FromModel(result)
            });
        }

        [HttpDelete("{id}")]
        public ActionResult<GenericResponse<string>> DeleteLine(int id)
        {
            var deleted = _lineService.Delete(id);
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