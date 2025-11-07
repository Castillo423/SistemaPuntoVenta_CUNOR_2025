using Laboratorio.Data.Laboratorio.Data;
using Laboratorio.Dtos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Laboratorio.Data
{
    public static class ProductoRepository
    {
        public static DataTable GetAll()
        {
            return DbHelper.ExecuteQuery("SELECT * FROM tbProducto");
        }

        public static List<ProductoDto> GetAllAsDto()
        {
            var lista = new List<ProductoDto>();

            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("SELECT idProducto, nombre, cantidad, precio FROM tbProducto WHERE estado = 1", con);
                var dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new ProductoDto
                    {
                        IdProducto = (int)dr["idProducto"],
                        Nombre = dr["nombre"].ToString(),
                        Cantidad = Convert.ToInt32(dr["cantidad"]),
                        Precio = Convert.ToDecimal(dr["precio"])
                    });
                }
            }

            return lista;
        }

        public static void Add(string nombre, int cantidad, decimal precio)
        {
            DbHelper.ExecuteNonQuery("INSERT INTO tbProducto (nombre, cantidad, precio, estado) VALUES (@n, @c, @p, 1)",
                new SqlParameter("@n", nombre),
                new SqlParameter("@c", cantidad),
                new SqlParameter("@p", precio));
        }

        public static void Delete(int idProducto)
        {
            DbHelper.ExecuteNonQuery("DELETE FROM tbProducto WHERE idProducto = @id",
                new SqlParameter("@id", idProducto));
        }

        public static void ActualizarStock(int idProducto, int cantidad)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("UPDATE tbProducto SET cantidad = cantidad + @cantidad WHERE idProducto = @idProducto", con);
                cmd.Parameters.AddWithValue("@cantidad", cantidad);
                cmd.Parameters.AddWithValue("@idProducto", idProducto);
                cmd.ExecuteNonQuery();
            }
        }

        public static void ActualizarCantidad(int idProducto, int nuevaCantidad)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("UPDATE tbProducto SET cantidad = @cantidad WHERE idProducto = @id", con);
                cmd.Parameters.AddWithValue("@cantidad", nuevaCantidad);
                cmd.Parameters.AddWithValue("@id", idProducto);
                cmd.ExecuteNonQuery();
            }
        }

        public static int ObtenerStock(int idProducto)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("SELECT cantidad FROM tbProducto WHERE idProducto = @id", con);
                cmd.Parameters.AddWithValue("@id", idProducto);

                var resultado = cmd.ExecuteScalar();
                return resultado != null ? Convert.ToInt32(resultado) : 0;
            }
        }

    }
}
