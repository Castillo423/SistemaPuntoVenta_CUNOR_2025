using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Laboratorio.Data;
using Laboratorio.Dtos;

namespace Laboratorio.Repositorios
{
    public static class ClienteRepository
    {
        public static List<ClienteDto> GetAll()
        {
            var lista = new List<ClienteDto>();

            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand(@"SELECT idCliente, nombre, nit, direccion, telefono, correo 
                                           FROM tbCliente WHERE estado = 1", con);
                var dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new ClienteDto
                    {
                        IdCliente = (int)dr["idCliente"],
                        Nombre = dr["nombre"].ToString(),
                        NIT = dr["nit"].ToString(),
                        Direccion = dr["direccion"].ToString(),
                        Telefono = dr["telefono"].ToString(),
                        Correo = dr["correo"].ToString()
                    });
                }
            }

            return lista;
        }

        public static bool ExisteNIT(string nit)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand("SELECT COUNT(*) FROM tbCliente WHERE nit = @nit", con);
                cmd.Parameters.AddWithValue("@nit", nit);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public static void Insertar(ClienteDto cliente)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand(@"INSERT INTO tbCliente (nombre, nit, direccion, telefono, correo, estado)
                                           VALUES (@nombre, @nit, @direccion, @telefono, @correo, 1)", con);
                cmd.Parameters.AddWithValue("@nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@nit", cliente.NIT);
                cmd.Parameters.AddWithValue("@direccion", cliente.Direccion);
                cmd.Parameters.AddWithValue("@telefono", cliente.Telefono);
                cmd.Parameters.AddWithValue("@correo", cliente.Correo);
                cmd.ExecuteNonQuery();
            }
        }

        public static List<ClienteDto> Buscar(string filtro)
        {
            var lista = new List<ClienteDto>();
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand(@"SELECT idCliente, nombre, nit, direccion, telefono, correo 
                                           FROM tbCliente 
                                           WHERE estado = 1 AND (nombre LIKE @filtro OR nit LIKE @filtro)", con);
                cmd.Parameters.AddWithValue("@filtro", $"%{filtro}%");
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    lista.Add(new ClienteDto
                    {
                        IdCliente = (int)reader["idCliente"],
                        Nombre = reader["nombre"].ToString(),
                        NIT = reader["nit"].ToString(),
                        Direccion = reader["direccion"].ToString(),
                        Telefono = reader["telefono"].ToString(),
                        Correo = reader["correo"].ToString()
                    });
                }
            }
            return lista;
        }
    }
}
