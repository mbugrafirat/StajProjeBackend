using System.ComponentModel.DataAnnotations;

namespace StajProje.Dtos
{
    public class PointCreateDto
    {
        [Required(ErrorMessage = "İsim alanı zorunludur.")]
        [StringLength(20, ErrorMessage = "İsim en fazla 20 karakter olabilir.")]
        public string Name { get; set; }

        [Range(0, 100, ErrorMessage = "X koordinatı 0 ile 100 arasında olmalıdır.")]
        public double PointX { get; set; }

        [Range(0, 100, ErrorMessage = "Y koordinatı 0 ile 100 arasında olmalıdır.")]
        public double PointY { get; set; }
    }
}
