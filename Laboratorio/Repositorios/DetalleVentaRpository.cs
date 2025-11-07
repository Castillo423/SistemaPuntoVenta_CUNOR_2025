using Laboratorio.Data;
using Laboratorio.Dtos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio.Repositorios
{
    public static class DetalleVentaRepository
    {
        public static void Add(DetalleVentaDto detalle)
        {
            var query = @"INSERT INTO tbDetalleVenta (IdVenta, IdProducto, Cantidad, PrecioUnitario, Descuento, Subtotal)
                          VALUES (@venta, @producto, @cantidad, @precio, @descuento, @subtotal)";

            DbHelper.ExecuteNonQuery(query,
                new SqlParameter("@venta", detalle.IdVenta),
                new SqlParameter("@producto", detalle.IdProducto),
                new SqlParameter("@cantidad", detalle.Cantidad),
                new SqlParameter("@precio", detalle.PrecioUnitario),
                new SqlParameter("@descuento", detalle.Descuento),
                new SqlParameter("@subtotal", detalle.Subtotal));
        }
    }
}
