using System.Data.SqlClient;

namespace Laboratorio.Data
{
    public static class Conexion
    {
        private static readonly string ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=UsuariosDB;Integrated Security=True;";

        public static SqlConnection Conectar()
        {
            var con = new SqlConnection(ConnectionString);
            con.Open();
            return con;
        }
    }
}
