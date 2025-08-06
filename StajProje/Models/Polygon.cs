using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using NetTopologySuite.Geometries;

namespace StajProje.Models
{
    public class Polygon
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
    }
}