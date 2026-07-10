namespace TiendaMascotasWeb.Models
{
    public class Mascota
    {
        public int MascotaId { get; set; }

        public string Especie { get; set; } = string.Empty;

        public string Raza { get; set; } = string.Empty;

        public int Edad { get; set; }

        public decimal Precio { get; set; }
    }
}