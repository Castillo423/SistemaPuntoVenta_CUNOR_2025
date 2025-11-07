using Laboratorio.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio.Repositorios
{
    public static class DetalleCompraRepository
    {
        public static void Add(DetalleCompraDto dto)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("INSERT INTO tbDetalleCompra (idCompra, idProducto, cantidad, precioUnitario, descuento, subtotal) VALUES (@idCompra, @idProducto, @cantidad, @precioUnitario, @descuento, @subtotal)", con);
                cmd.Parameters.AddWithValue("@idCompra", dto.IdCompra);
                cmd.Parameters.AddWithValue("@idProducto", dto.IdProducto);
                cmd.Parameters.AddWithValue("@cantidad", dto.Cantidad);
                cmd.Parameters.AddWithValue("@precioUnitario", dto.PrecioUnitario);
                cmd.Parameters.AddWithValue("@descuento", dto.Descuento);
                cmd.Parameters.AddWithValue("@subtotal", dto.Subtotal);
                cmd.ExecuteNonQuery();
            }
        }
    }

}
