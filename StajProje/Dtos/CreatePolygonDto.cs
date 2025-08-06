using System.ComponentModel.DataAnnotations;

namespace StajProje.Dtos
{
    public class PolygonCreateDto
    {
        [Required(ErrorMessage = "İsim alanı zorunludur.")]
        [StringLength(50, ErrorMessage = "İsim en fazla 50 karakter olabilir.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Koordinat noktaları zorunludur.")]
        public List<double[]> Points { get; set; }
    }
}