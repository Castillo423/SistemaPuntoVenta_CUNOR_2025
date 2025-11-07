using Laboratorio.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace Laboratorio.Repositorios
{
    public static class ProveedorRepository
    {
        public static List<ProveedorDto> GetAll()
        {
            var lista = new List<ProveedorDto>();
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("SELECT * FROM tbProveedor", con);
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    lista.Add(new ProveedorDto
                    {
                        IdProveedor = (int)dr["idProveedor"],
                        Nombre = dr["nombre"].ToString(),
                        NIT = dr["nit"].ToString(),
                        Telefono = dr["telefono"].ToString(),
                        Correo = dr["correo"].ToString(),
                        Direccion = dr["direccion"].ToString()
                    });
                }
            }
            return lista;
        }

        public static void Add(ProveedorDto p)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("INSERT INTO tbProveedor (nombre, nit, telefono, correo, direccion) VALUES (@n, @nit, @tel, @cor, @dir)", con);
                cmd.Parameters.AddWithValue("@n", p.Nombre);
                cmd.Parameters.AddWithValue("@nit", p.NIT);
                cmd.Parameters.AddWithValue("@tel", p.Telefono);
                cmd.Parameters.AddWithValue("@cor", p.Correo);
                cmd.Parameters.AddWithValue("@dir", p.Direccion);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Update(ProveedorDto p)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("UPDATE tbProveedor SET nombre=@n, nit=@nit, telefono=@tel, correo=@cor, direccion=@dir WHERE idProveedor=@id", con);
                cmd.Parameters.AddWithValue("@n", p.Nombre);
                cmd.Parameters.AddWithValue("@nit", p.NIT);
                cmd.Parameters.AddWithValue("@tel", p.Telefono);
                cmd.Parameters.AddWithValue("@cor", p.Correo);
                cmd.Parameters.AddWithValue("@dir", p.Direccion);
                cmd.Parameters.AddWithValue("@id", p.IdProveedor);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Delete(int id)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("DELETE FROM tbProveedor WHERE idProveedor=@id", con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public static bool ExisteNIT(string nit)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("SELECT COUNT(*) FROM tbProveedor WHERE nit=@nit", con);
                cmd.Parameters.AddWithValue("@nit", nit);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }
}
