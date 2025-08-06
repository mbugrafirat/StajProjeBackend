using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NetTopologySuite.Geometries;

namespace StajProje.Models
{
    public class Point
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string WKT { get; set; }

        [Column(TypeName = "geometry")]
        public NetTopologySuite.Geometries.Geometry Geometry { get; set; }

        [NotMapped]
        public double? X => (Geometry as NetTopologySuite.Geometries.Point)?.X;

        [NotMapped]
        public double? Y => (Geometry as NetTopologySuite.Geometries.Point)?.Y;
    }
}