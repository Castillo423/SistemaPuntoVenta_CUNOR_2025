using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Laboratorio.Data;

namespace Laboratorio.Repositorios
{
    public static class CompraRepository
    {
      public static int Add(CompraDto dto)
{
    using (var con = Conexion.Conectar())
    {
        var cmd = new SqlCommand(@"
            INSERT INTO tbCompra (idProveedor, numeroFactura, fechaCompra, totalCompra, estado)
            OUTPUT INSERTED.idCompra
            VALUES (@idProveedor, @factura, @fecha, @total, @estado)", con);

        cmd.Parameters.AddWithValue("@idProveedor", dto.IdProveedor);
        cmd.Parameters.AddWithValue("@factura", dto.NumeroFactura);
        cmd.Parameters.AddWithValue("@fecha", dto.FechaCompra);
        cmd.Parameters.AddWithValue("@total", dto.TotalCompra);
        cmd.Parameters.AddWithValue("@estado", 1);

        return (int)cmd.ExecuteScalar();
    }
}



        public static List<CompraDto> GetAll()
        {
            var lista = new List<CompraDto>();
            using (var con = Conexion.Conectar())
            {
                var query = "SELECT * FROM tbCompra WHERE estado = 1";
                var cmd = new SqlCommand(query, con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new CompraDto
                    {
                        IdCompra = Convert.ToInt32(reader["idCompra"]),
                        IdProveedor = Convert.ToInt32(reader["idProveedor"]),
                        NumeroFactura = reader["numeroFactura"].ToString(),
                        FechaCompra = Convert.ToDateTime(reader["fechaCompra"]),
                        TotalCompra = Convert.ToDecimal(reader["totalCompra"])
                    });
                }
            }
            return lista;
        }


        public static void Delete(int idCompra)
        {
            using (var con = Conexion.Conectar())
            {
                var query = "UPDATE tbCompra SET estado = 0 WHERE idCompra = @id";
                var cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", idCompra);
                cmd.ExecuteNonQuery();
            }
        }

        public static bool ExisteFactura(string numeroFactura)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("SELECT COUNT(*) FROM tbCompra WHERE numeroFactura = @factura AND estado = 1", con);
                cmd.Parameters.AddWithValue("@factura", numeroFactura);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public static string GenerarNumeroFactura()
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("SELECT TOP 1 numeroFactura FROM tbCompra ORDER BY idCompra DESC", con);
                var result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    string ultimo = result.ToString(); 
                    string[] partes = ultimo.Split('-');
                    if (partes.Length == 2 && int.TryParse(partes[1], out int numero))
                    {
                        return $"FAC-{(numero + 1).ToString("D5")}";
                    }
                }

                return "FAC-00001"; 
            }
        }
    }
}
