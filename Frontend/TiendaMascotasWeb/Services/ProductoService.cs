using System.Net.Http.Json;
using TiendaMascotasWeb.Models;

namespace TiendaMascotasWeb.Services
{
    public class ProductoService
    {
        private readonly HttpClient _httpClient;

        public ProductoService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://localhost:5101/api/");
        }

        public async Task<List<Producto>> ObtenerProductos()
        {
            return await _httpClient.GetFromJsonAsync<List<Producto>>("Productos")
                   ?? new List<Producto>();
        }

        public async Task<Producto?> ObtenerProducto(int id)
        {
            return await _httpClient.GetFromJsonAsync<Producto>($"Productos/{id}");
        }

        public async Task CrearProducto(Producto producto)
        {
            await _httpClient.PostAsJsonAsync("Productos", producto);
        }

        public async Task EditarProducto(Producto producto)
        {
            await _httpClient.PutAsJsonAsync($"Productos/{producto.ProductoId}", producto);
        }

        public async Task EliminarProducto(int id)
        {
            await _httpClient.DeleteAsync($"Productos/{id}");
        }
    }
}