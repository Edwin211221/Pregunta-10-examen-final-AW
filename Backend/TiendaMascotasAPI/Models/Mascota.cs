using System.ComponentModel.DataAnnotations;

namespace TiendaMascotasAPI.Models
{
    public class Mascota
    {
        [Key]
        public int MascotaId { get; set; }

        [Required]
        public string Especie { get; set; } = string.Empty;

        [Required]
        public string Raza { get; set; } = string.Empty;

        [Required]
        public int Edad { get; set; }

        [Required]
        public decimal Precio { get; set; }
    }
}