using System.Net.Http.Json;
using TiendaMascotasWeb.Models;

namespace TiendaMascotasWeb.Services
{
    public class VentaService
    {
        private readonly HttpClient _httpClient;

        public VentaService(HttpClient httpClient)
        {
            _httpClient.BaseAddress = new Uri("https://localhost:5101/api/");
        }

        public async Task<List<Venta>> ObtenerVentas()
        {
            return await _httpClient.GetFromJsonAsync<List<Venta>>("Ventas")
                ?? new List<Venta>();
        }

        public async Task<Venta?> ObtenerVenta(int id)
        {
            return await _httpClient.GetFromJsonAsync<Venta>($"Ventas/{id}");
        }

        public async Task CrearVenta(Venta venta)
        {
            await _httpClient.PostAsJsonAsync("Ventas", venta);
        }

        public async Task EditarVenta(Venta venta)
        {
            await _httpClient.PutAsJsonAsync($"Ventas/{venta.VentaId}", venta);
        }

        public async Task EliminarVenta(int id)
        {
            await _httpClient.DeleteAsync($"Ventas/{id}");
        }
    }
}