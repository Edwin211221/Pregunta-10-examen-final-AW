using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;
using System.Threading.Tasks;
using TiendaMascotasWeb.Models;
using TiendaMascotasWeb.Services;

namespace TiendaMascotasWeb.Controllers
{
    public class VentasController : Controller
    {
        private readonly VentaService _ventaService;
        private readonly ClienteService _clienteService;
        private readonly ProductoService _productoService;

        public VentasController(
            VentaService ventaService,
            ClienteService clienteService,
            ProductoService productoService)
        {
            _ventaService = ventaService;
            _clienteService = clienteService;
            _productoService = productoService;
        }
        
        public async Task<IActionResult> Index()
        {
            var ventas = await _ventaService.ObtenerVentas();
            return View(ventas);
        }
        
        
        public async Task<IActionResult> Create()
        {
            var vm = new VentaViewModel();

            var clientes = await _clienteService.ObtenerClientes();
            var productos = await _productoService.ObtenerProductos();

            vm.Clientes = clientes.Select(c => new SelectListItem
            {
                Value = c.ClienteId.ToString(),
                Text = c.Nombre
            }).ToList();

            vm.Productos = productos.Select(p => new SelectListItem
            {
                Value = p.ProductoId.ToString(),
                Text = p.Nombre
            }).ToList();

            vm.Venta.Fecha = DateTime.Now;

            return View(vm);
        }

        
        [HttpPost]
        public async Task<IActionResult> Create(VentaViewModel vm)
        {
            if (ModelState.IsValid)
            {
                await _ventaService.CrearVenta(vm.Venta);
                return RedirectToAction(nameof(Index));
            }


            return View(vm);
        }
        
        public async Task<IActionResult> Edit(int id)
        {
            var venta = await _ventaService.ObtenerVenta(id);

            if (venta == null)
                return NotFound();

            return View(venta);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Venta venta)
        {
            if (ModelState.IsValid)
            {
                await _ventaService.EditarVenta(venta);
                return RedirectToAction(nameof(Index));
            }

            return View(venta);
        }
        
        public async Task<IActionResult> Delete(int id)
        {
            var venta = await _ventaService.ObtenerVenta(id);

            if (venta == null)
                return NotFound();

            return View(venta);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _ventaService.EliminarVenta(id);
            return RedirectToAction(nameof(Index));
        }
        
        public async Task<IActionResult> Details(int id)
        {
            var venta = await _ventaService.ObtenerVenta(id);

            if (venta == null)
                return NotFound();

            return View(venta);
        }
    }
}