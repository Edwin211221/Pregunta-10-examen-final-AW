using System.Net.Http.Json;
using TiendaMascotasWeb.Models;

namespace TiendaMascotasWeb.Services
{
    public class MascotaService
    {
        private readonly HttpClient _httpClient;

        public MascotaService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://localhost:5101/api/");
        }

        public async Task<List<Mascota>> ObtenerMascotas()
        {
            return await _httpClient.GetFromJsonAsync<List<Mascota>>("Mascotas")
                ?? new List<Mascota>();
        }

        public async Task<Mascota?> ObtenerMascota(int id)
        {
            return await _httpClient.GetFromJsonAsync<Mascota>($"Mascotas/{id}");
        }

        public async Task CrearMascota(Mascota mascota)
        {
            await _httpClient.PostAsJsonAsync("Mascotas", mascota);
        }

        public async Task EditarMascota(Mascota mascota)
        {
            await _httpClient.PutAsJsonAsync($"Mascotas/{mascota.MascotaId}", mascota);
        }

        public async Task EliminarMascota(int id)
        {
            await _httpClient.DeleteAsync($"Mascotas/{id}");
        }
    }
}