using System.Net.Http.Json;
using TiendaMascotasWeb.Models;

namespace TiendaMascotasWeb.Services
{
    public class ClienteService
    {
        private readonly HttpClient _httpClient;

        public ClienteService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://localhost:5101/api/");
        }

        public async Task<List<Cliente>> ObtenerClientes()
        {
            return await _httpClient.GetFromJsonAsync<List<Cliente>>("Clientes")
                ?? new List<Cliente>();
        }

        public async Task<Cliente?> ObtenerCliente(int id)
        {
            return await _httpClient.GetFromJsonAsync<Cliente>($"Clientes/{id}");
        }

        public async Task CrearCliente(Cliente cliente)
        {
            await _httpClient.PostAsJsonAsync("Clientes", cliente);
        }

        public async Task EditarCliente(Cliente cliente)
        {
            await _httpClient.PutAsJsonAsync($"Clientes/{cliente.ClienteId}", cliente);
        }

        public async Task EliminarCliente(int id)
        {
            await _httpClient.DeleteAsync($"Clientes/{id}");
        }
    }
}