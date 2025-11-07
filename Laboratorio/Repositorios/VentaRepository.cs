using Laboratorio.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Laboratorio.Dtos;
using System.Linq;

namespace Laboratorio.Repositorios
{
    internal class VentaRepository
    {
        public static string GenerarNumeroFactura()
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("SELECT TOP 1 numeroFactura FROM tbVenta ORDER BY idVenta DESC", con);
                var resultado = cmd.ExecuteScalar();

                if (resultado == null || resultado == DBNull.Value)
                {
                    return "VEN-00001";
                }

                string ultimo = resultado.ToString();
                int numero = int.Parse(ultimo.Substring(4));
                numero++;

                return "VEN-" + numero.ToString("D5");
            }
        }

        public static List<VentaDto> GetAll()
        {
            var lista = new List<VentaDto>();

            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand(@"
            SELECT v.idVenta, v.numeroFactura, v.fecha, v.total, v.formaPago, c.nit 
            FROM tbVenta v
            INNER JOIN tbCliente c ON v.idCliente = c.idCliente
            WHERE v.estado = 1", con);

                var dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new VentaDto
                    {
                        IdVenta = (int)dr["idVenta"],
                        NumeroFactura = dr["numeroFactura"].ToString(),
                        FechaVenta = (DateTime)dr["fecha"],
                        TotalVenta = (decimal)dr["total"],
                        FormaPago = dr["formaPago"].ToString(),
                        NITCliente = dr["nit"].ToString()
                    });
                }
            }

            return lista;
        }

        public static void Cancelar(int idVenta)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("UPDATE tbVenta SET estado = 0 WHERE idVenta = @id", con);
                cmd.Parameters.AddWithValue("@id", idVenta);
                cmd.ExecuteNonQuery();
            }
        }

        public static int InsertarVenta(string numeroFactura, DateTime fecha, decimal total, int idCliente, int idUsuario, string formaPago, decimal descuentoGeneral)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand(@"INSERT INTO tbVenta 
            (numeroFactura, fecha, total, idCliente, idUsuario, formaPago, descuentoGeneral, estado) 
            OUTPUT INSERTED.idVenta 
            VALUES (@num, @fecha, @total, @cli, @usu, @pago, @descGen, 1)", con);

                cmd.Parameters.AddWithValue("@num", numeroFactura);
                cmd.Parameters.AddWithValue("@fecha", fecha);
                cmd.Parameters.AddWithValue("@total", total);
                cmd.Parameters.AddWithValue("@cli", idCliente);
                cmd.Parameters.AddWithValue("@usu", idUsuario);
                cmd.Parameters.AddWithValue("@pago", formaPago);
                cmd.Parameters.AddWithValue("@descGen", descuentoGeneral);

                return (int)cmd.ExecuteScalar();
            }
        }

        public static void InsertarDetalle(int idVenta, DetalleVentaDto item)
        {
            decimal subtotal = item.Cantidad * item.PrecioUnitario;

            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand(@"INSERT INTO tbDetalleVenta 
                    (idVenta, idProducto, cantidad, precioUnitario, subtotal) 
                    VALUES (@idv, @idp, @cant, @precio, @sub)", con);

                cmd.Parameters.AddWithValue("@idv", idVenta);
                cmd.Parameters.AddWithValue("@idp", item.IdProducto);
                cmd.Parameters.AddWithValue("@cant", item.Cantidad);
                cmd.Parameters.AddWithValue("@precio", item.PrecioUnitario);
                cmd.Parameters.AddWithValue("@sub", subtotal);

                cmd.ExecuteNonQuery();
            }
        }

        public static bool ExisteFactura(string numeroFactura)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("SELECT COUNT(*) FROM tbVenta WHERE numeroFactura = @num", con);
                cmd.Parameters.AddWithValue("@num", numeroFactura);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }
}
