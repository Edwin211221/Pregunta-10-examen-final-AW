using Microsoft.AspNetCore.Mvc.Rendering;

namespace TiendaMascotasWeb.Models
{
    public class VentaViewModel
    {
        public Venta Venta { get; set; } = new();

        public List<SelectListItem> Clientes { get; set; } = new();

        public List<SelectListItem> Productos { get; set; } = new();
    }
}