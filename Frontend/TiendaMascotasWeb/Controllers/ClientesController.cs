using Microsoft.AspNetCore.Mvc;
using TiendaMascotasWeb.Models;
using TiendaMascotasWeb.Services;

namespace TiendaMascotasWeb.Controllers
{
    public class ClientesController : Controller
    {
        private readonly ClienteService _clienteService;

        public ClientesController(ClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        
        public async Task<IActionResult> Index()
        {
            var clientes = await _clienteService.ObtenerClientes();
            return View(clientes);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                await _clienteService.CrearCliente(cliente);
                return RedirectToAction(nameof(Index));
            }

            return View(cliente);
        }

        
        public async Task<IActionResult> Edit(int id)
        {
            var cliente = await _clienteService.ObtenerCliente(id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                await _clienteService.EditarCliente(cliente);
                return RedirectToAction(nameof(Index));
            }

            return View(cliente);
        }

        
        public async Task<IActionResult> Delete(int id)
        {
            var cliente = await _clienteService.ObtenerCliente(id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _clienteService.EliminarCliente(id);
            return RedirectToAction(nameof(Index));
        }

       
        public async Task<IActionResult> Details(int id)
        {
            var cliente = await _clienteService.ObtenerCliente(id);

            if (cliente == null)
                return NotFound();

            return View(cliente);
        }
    }
}