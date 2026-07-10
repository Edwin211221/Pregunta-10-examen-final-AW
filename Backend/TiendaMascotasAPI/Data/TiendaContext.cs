using Microsoft.EntityFrameworkCore;
using TiendaMascotasAPI.Models;

namespace TiendaMascotasAPI.Data
{
    public class TiendaContext : DbContext
    {
        public TiendaContext(DbContextOptions<TiendaContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }

        public DbSet<Mascota> Mascotas { get; set; }

        public DbSet<Cliente> Clientes { get; set; }

        public DbSet<Venta> Ventas { get; set; }
    }
}