using Microsoft.AspNetCore.Mvc;
using TiendaMascotasWeb.Models;
using TiendaMascotasWeb.Services;

namespace TiendaMascotasWeb.Controllers
{
    public class MascotasController : Controller
    {
        private readonly MascotaService _mascotaService;

        public MascotasController(MascotaService mascotaService)
        {
            _mascotaService = mascotaService;
        }

        
        public async Task<IActionResult> Index()
        {
            var mascotas = await _mascotaService.ObtenerMascotas();
            return View(mascotas);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Mascota mascota)
        {
            if (ModelState.IsValid)
            {
                await _mascotaService.CrearMascota(mascota);
                return RedirectToAction(nameof(Index));
            }

            return View(mascota);
        }

        
        public async Task<IActionResult> Edit(int id)
        {
            var mascota = await _mascotaService.ObtenerMascota(id);

            if (mascota == null)
                return NotFound();

            return View(mascota);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Mascota mascota)
        {
            if (ModelState.IsValid)
            {
                await _mascotaService.EditarMascota(mascota);
                return RedirectToAction(nameof(Index));
            }

            return View(mascota);
        }

        
        public async Task<IActionResult> Delete(int id)
        {
            var mascota = await _mascotaService.ObtenerMascota(id);

            if (mascota == null)
                return NotFound();

            return View(mascota);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _mascotaService.EliminarMascota(id);
            return RedirectToAction(nameof(Index));
        }

        
        public async Task<IActionResult> Details(int id)
        {
            var mascota = await _mascotaService.ObtenerMascota(id);

            if (mascota == null)
                return NotFound();

            return View(mascota);
        }
    }
}