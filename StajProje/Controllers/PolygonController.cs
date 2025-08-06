using Microsoft.AspNetCore.Mvc;
using StajProje.Dtos;
using StajProje.Interfaces;
using StajProje.Models;
using System.Globalization;
using NetTopologySuite.Geometries;

namespace StajProje.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PolygonController : ControllerBase
    {
        private readonly IPolygonService _polygonService;
        private readonly IGeometryConverter _geometryConverter;

        public PolygonController(IPolygonService polygonService, IGeometryConverter geometryConverter)
        {
            _polygonService = polygonService;
            _geometryConverter = geometryConverter;
        }

        [HttpGet]
        public ActionResult<GenericResponse<List<PolygonDto>>> GetAllPolygons()
        {
            var data = _polygonService.GetAll()
                        .Select(PolygonDto.FromModel)
                        .ToList();

            return Ok(new GenericResponse<List<PolygonDto>>
            {
                Success = true,
                Message = "Tüm poligonlar başarıyla getirildi.",
                Data = data
            });
        }

        [HttpGet("{id}")]
        public ActionResult<GenericResponse<PolygonDto>> GetById(int id)
        {
            var polygon = _polygonService.GetById(id);
            if (polygon == null)
            {
                return NotFound(new GenericResponse<PolygonDto>
                {
                    Success = false,
                    Message = $"ID {id} bulunamadı.",
                    Data = null
                });
            }

            return Ok(new GenericResponse<PolygonDto>
            {
                Success = true,
                Message = $"ID {id} başarıyla getirildi.",
                Data = PolygonDto.FromModel(polygon)
            });
        }

        [HttpPost]
        public ActionResult<GenericResponse<PolygonDto>> AddPolygon([FromBody] PolygonCreateDto dto)
        {
            if (dto.Points == null || dto.Points.Count < 3)
            {
                return BadRequest(new GenericResponse<PolygonDto>
                {
                    Success = false,
                    Message = "Polygon için en az 3 nokta gereklidir.",
                    Data = null
                });
            }

            // WKT oluştur
            var coordinates = dto.Points.Select(p => new Coordinate(p[1], p[0])).ToArray(); // [lng, lat]

            // Poligon kapalı olmalı
            if (!coordinates[0].Equals(coordinates[coordinates.Length - 1]))
            {
                var closedCoords = new Coordinate[coordinates.Length + 1];
                Array.Copy(coordinates, closedCoords, coordinates.Length);
                closedCoords[closedCoords.Length - 1] = coordinates[0];
                coordinates = closedCoords;
            }

            var polygon = _geometryConverter.CreatePolygon(coordinates);
            string wkt = _geometryConverter.GeometryToWkt(polygon);

            var newPolygon = new StajProje.Models.Polygon
            {
                Name = dto.Name,
                WKT = wkt,
                Geometry = polygon
            };

            var added = _polygonService.Add(newPolygon);

            return Ok(new GenericResponse<PolygonDto>
            {
                Success = true,
                Message = "Yeni poligon başarıyla eklendi.",
                Data = PolygonDto.FromModel(added)
            });
        }

        [HttpPut("{id}")]
        public ActionResult<GenericResponse<PolygonDto>> UpdatePolygon(int id, [FromBody] PolygonCreateDto dto)
        {
            if (dto.Points == null || dto.Points.Count < 3)
            {
                return BadRequest(new GenericResponse<PolygonDto>
                {
                    Success = false,
                    Message = "Polygon için en az 3 nokta gereklidir.",
                    Data = null
                });
            }

            var coordinates = dto.Points.Select(p => new Coordinate(p[1], p[0])).ToArray();

            if (!coordinates[0].Equals(coordinates[coordinates.Length - 1]))
            {
                var closedCoords = new Coordinate[coordinates.Length + 1];
                Array.Copy(coordinates, closedCoords, coordinates.Length);
                closedCoords[closedCoords.Length - 1] = coordinates[0];
                coordinates = closedCoords;
            }

            var polygon = _geometryConverter.CreatePolygon(coordinates);
            string wkt = _geometryConverter.GeometryToWkt(polygon);

            var updated = new StajProje.Models.Polygon
            {
                Name = dto.Name,
                WKT = wkt,
                Geometry = polygon
            };

            var result = _polygonService.Update(id, updated);
            if (result == null)
            {
                return NotFound(new GenericResponse<PolygonDto>
                {
                    Success = false,
                    Message = $"ID {id} bulunamadı.",
                    Data = null
                });
            }

            return Ok(new GenericResponse<PolygonDto>
            {
                Success = true,
                Message = $"ID {id} başarıyla güncellendi.",
                Data = PolygonDto.FromModel(result)
            });
        }

        [HttpDelete("{id}")]
        public ActionResult<GenericResponse<string>> DeletePolygon(int id)
        {
            var deleted = _polygonService.Delete(id);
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