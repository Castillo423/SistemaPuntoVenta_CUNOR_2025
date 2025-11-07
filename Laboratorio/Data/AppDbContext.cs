using System.Data.Entity;
using Laboratorio.Entidades; // Asegurate de tener estas clases

namespace Laboratorio.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext()
            : base(@"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=UsuariosDB;Integrated Security=True;")
        {
        }

        public DbSet<Compra> tbCompra { get; set; }
        public DbSet<Venta> tbVenta { get; set; }
        public DbSet<Proveedor> tbProveedor { get; set; }
        public DbSet<Producto> tbProducto { get; set; }
        public DbSet<DetalleCompra> tbDetalleCompra { get; set; }
        public DbSet<DetalleVenta> tbDetalleVenta { get; set; }
    }
}
