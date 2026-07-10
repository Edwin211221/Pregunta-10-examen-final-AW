using Microsoft.AspNetCore.Mvc;
using TiendaMascotasWeb.Models;
using TiendaMascotasWeb.Services;

namespace TiendaMascotasWeb.Controllers
{
    public class ProductosController : Controller
    {
        private readonly ProductoService _productoService;

        public ProductosController(ProductoService productoService)
        {
            _productoService = productoService;
        }


        public async Task<IActionResult> Index()
        {
            var productos = await _productoService.ObtenerProductos();
            return View(productos);
        }


        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                await _productoService.CrearProducto(producto);
                return RedirectToAction(nameof(Index));
            }

            return View(producto);
        }


        public async Task<IActionResult> Edit(int id)
        {
            var producto = await _productoService.ObtenerProducto(id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }


        [HttpPost]
        public async Task<IActionResult> Edit(Producto producto)
        {
            if (ModelState.IsValid)
            {
                await _productoService.EditarProducto(producto);
                return RedirectToAction(nameof(Index));
            }

            return View(producto);
        }


        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _productoService.ObtenerProducto(id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }


        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _productoService.EliminarProducto(id);
            return RedirectToAction(nameof(Index));
        }

    
        public async Task<IActionResult> Details(int id)
        {
            var producto = await _productoService.ObtenerProducto(id);

            if (producto == null)
                return NotFound();

            return View(producto);
        }
    }
}