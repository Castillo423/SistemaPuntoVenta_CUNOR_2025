using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Laboratorio.Data
{
    public class UserDto
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Correo { get; set; }
        public string Rol { get; set; }
        public bool Estado { get; set; }
        public string Clave { get; set; }
    }

    internal class UserRepository
    {
        public static bool UsernameExists(string username)
        {
            var res = DbHelper.ExecuteScalar("SELECT COUNT(1) FROM tbUsuario WHERE nombreUsuario = @u", new SqlParameter("@u", username));
            return Convert.ToInt32(res) > 0;
        }

        public static bool EmailExists(string email)
        {
            var res = DbHelper.ExecuteScalar("SELECT COUNT(1) FROM tbUsuario WHERE correo = @c", new SqlParameter("@c", email));
            return Convert.ToInt32(res) > 0;
        }

        public static int CreateUser(string username, string email, string password, string rol, bool estado, string pregunta1 = null, string respuesta1 = null, string pregunta2 = null, string respuesta2 = null)
        {
            string hash = SeguridadHelpers.HashPassword(password);

            var sql = @"INSERT INTO tbUsuario (nombreUsuario, correo, contrasena, rol, estado) VALUES (@u, @c, @p, @r, @e); SELECT SCOPE_IDENTITY();";

            var idObj = DbHelper.ExecuteScalar(sql,
                new SqlParameter("@u", username),
                new SqlParameter("@c", email),
                new SqlParameter("@p", hash),
                new SqlParameter("@r", rol),
                new SqlParameter("@e", estado ? 1 : 0)
            );

            int newId = Convert.ToInt32(idObj);

            if (!string.IsNullOrEmpty(pregunta1) || !string.IsNullOrEmpty(pregunta2))
            {
                var sql2 = @"INSERT INTO tbPreguntaSeguridad (idUsuario, pregunta1, respuesta1, pregunta2, respuesta2) VALUES (@id, @q1, @a1, @q2, @a2)";
                DbHelper.ExecuteNonQuery(sql2,
                    new SqlParameter("@id", newId),
                    new SqlParameter("@q1", (object)pregunta1 ?? DBNull.Value),
                    new SqlParameter("@a1", (object)respuesta1 ?? DBNull.Value),
                    new SqlParameter("@q2", (object)pregunta2 ?? DBNull.Value),
                    new SqlParameter("@a2", (object)respuesta2 ?? DBNull.Value)
                );
            }

            return newId;
        }

        public static UserDto Authenticate(string usernameOrEmail, string password)
        {
            var dt = DbHelper.ExecuteQuery("SELECT idUsuario, nombreUsuario, correo, contrasena, rol, estado FROM tbUsuario WHERE (nombreUsuario = @ue OR correo = @ue)", new SqlParameter("@ue", usernameOrEmail));

            if (dt.Rows.Count == 0) return null;

            var row = dt.Rows[0];
            bool estado = Convert.ToBoolean(row["estado"]);
            if (!estado) return null;

            string storedHash = Convert.ToString(row["contrasena"]);
            if (!SeguridadHelpers.VerifyPassword(storedHash, password)) return null;

            return new UserDto
            {
                IdUsuario = Convert.ToInt32(row["idUsuario"]),
                NombreUsuario = Convert.ToString(row["nombreUsuario"]),
                Correo = Convert.ToString(row["correo"]),
                Rol = Convert.ToString(row["rol"]),
                Estado = estado
            };
        }

        public static bool AnyAdmin()
        {
            var res = DbHelper.ExecuteScalar("SELECT COUNT(1) FROM tbUsuario WHERE rol = 'Administrador'");
            return Convert.ToInt32(res) > 0;
        }

        public static List<UserDto> GetAllUsers()
        {
            var dt = DbHelper.ExecuteQuery("SELECT idUsuario, nombreUsuario, correo, rol, estado FROM tbUsuario");

            var list = new List<UserDto>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new UserDto
                {
                    IdUsuario = Convert.ToInt32(row["idUsuario"]),
                    NombreUsuario = Convert.ToString(row["nombreUsuario"]),
                    Correo = Convert.ToString(row["correo"]),
                    Rol = Convert.ToString(row["rol"]),
                    Estado = Convert.ToBoolean(row["estado"])
                });
            }
            return list;
        }

        public static (string pregunta1, string pregunta2) GetPreguntas(string usuarioCorreo)
        {
            var dt = DbHelper.ExecuteQuery($@"SELECT pregunta1, pregunta2 FROM tbPreguntaSeguridad 
                INNER JOIN tbUsuario ON tbUsuario.idUsuario = tbPreguntaSeguridad.idUsuario 
                WHERE tbUsuario.nombreUsuario = @uc OR tbUsuario.correo = @uc", new SqlParameter("@uc", usuarioCorreo));

            if (dt.Rows.Count == 0) return (null, null);
            var row = dt.Rows[0];
            return (row["pregunta1"].ToString(), row["pregunta2"].ToString());
        }

        public static bool ValidarRespuestas(string usuarioCorreo, string r1, string r2)
        {
            var dt = DbHelper.ExecuteQuery($@"SELECT respuesta1, respuesta2 FROM tbPreguntaSeguridad 
                INNER JOIN tbUsuario ON tbUsuario.idUsuario = tbPreguntaSeguridad.idUsuario 
                WHERE tbUsuario.nombreUsuario = @uc OR tbUsuario.correo = @uc", new SqlParameter("@uc", usuarioCorreo));

            if (dt.Rows.Count == 0) return false;
            var row = dt.Rows[0];
            return row["respuesta1"].ToString() == r1 && row["respuesta2"].ToString() == r2;
        }

        public static void ActualizarClave(string usuarioCorreo, string nuevaClave)
        {
            string hash = SeguridadHelpers.HashPassword(nuevaClave);
            DbHelper.ExecuteNonQuery(@"UPDATE tbUsuario SET contrasena = @clave WHERE nombreUsuario = @uc OR correo = @uc",
                new SqlParameter("@clave", hash),
                new SqlParameter("@uc", usuarioCorreo));
        }

        public static UserDto GetUserById(int idUsuario)
        {
            var dt = DbHelper.ExecuteQuery("SELECT idUsuario, nombreUsuario, correo, rol, estado FROM tbUsuario WHERE idUsuario = @id", new SqlParameter("@id", idUsuario));

            if (dt.Rows.Count == 0) return null;

            var row = dt.Rows[0];
            return new UserDto
            {
                IdUsuario = Convert.ToInt32(row["idUsuario"]),
                NombreUsuario = Convert.ToString(row["nombreUsuario"]),
                Correo = Convert.ToString(row["correo"]),
                Rol = Convert.ToString(row["rol"]),
                Estado = Convert.ToBoolean(row["estado"])
            };
        }

        public static void UpdateUser(int idUsuario, string correo, string rol, bool estado)
        {
            DbHelper.ExecuteNonQuery(@"UPDATE tbUsuario SET correo = @c, rol = @r, estado = @e WHERE idUsuario = @id",
                new SqlParameter("@c", correo),
                new SqlParameter("@r", rol),
                new SqlParameter("@e", estado ? 1 : 0),
                new SqlParameter("@id", idUsuario));
        }

        public static void DeleteUser(int idUsuario)
        {
            DbHelper.ExecuteNonQuery("DELETE FROM tbPermisoFormulario WHERE idUsuario = @id",
                new SqlParameter("@id", idUsuario));

            DbHelper.ExecuteNonQuery("DELETE FROM tbPreguntaSeguridad WHERE idUsuario = @id",
                new SqlParameter("@id", idUsuario));

            DbHelper.ExecuteNonQuery("DELETE FROM tbUsuario WHERE idUsuario = @id",
                new SqlParameter("@id", idUsuario));
        }


        public static void UpdatePassword(int idUsuario, string nuevaClave)
        {
            DbHelper.ExecuteNonQuery("UPDATE tbUsuario SET contrasena = @clave WHERE idUsuario = @id",
                new SqlParameter("@clave", nuevaClave),
                new SqlParameter("@id", idUsuario));
        }

        public static UserDto AuthenticateByPassword(string clave)
        {
            var dt = DbHelper.ExecuteQuery("SELECT * FROM tbUsuario WHERE contrasena = @clave", new SqlParameter("@clave", clave));

            if (dt.Rows.Count == 0) return null;

            var row = dt.Rows[0];
            return new UserDto
            {
                IdUsuario = Convert.ToInt32(row["idUsuario"]),
                NombreUsuario = row["nombreUsuario"].ToString(),
                Clave = row["contrasena"].ToString(),
                Rol = row["rol"].ToString()
            };
        }

        public static DataTable GetPermisos(int idUsuario)
        {
            return DbHelper.ExecuteQuery(@"
        SELECT pf.idFormulario, f.nombreFormulario, pf.lectura, pf.escritura, pf.eliminacion
        FROM tbPermisoFormulario pf
        INNER JOIN tbFormulario f ON pf.idFormulario = f.idFormulario
        WHERE pf.idUsuario = @id",
        new SqlParameter("@id", idUsuario));
        }

        public static void GuardarPermisos(int idUsuario, List<(int idFormulario, bool lectura, bool escritura, bool eliminacion)> permisos)
        {
            DbHelper.ExecuteNonQuery("DELETE FROM tbPermisoFormulario WHERE idUsuario = @id", new SqlParameter("@id", idUsuario));

            foreach (var p in permisos)
            {
                DbHelper.ExecuteNonQuery(@"INSERT INTO tbPermisoFormulario (idUsuario, idFormulario, lectura, escritura, eliminacion)VALUES (@u, @f, @l, @w, @d)",
                    new SqlParameter("@u", idUsuario),
                    new SqlParameter("@f", p.idFormulario),
                    new SqlParameter("@l", p.lectura),
                    new SqlParameter("@w", p.escritura),
                    new SqlParameter("@d", p.eliminacion));
            }
        }

        public static bool TienePermiso(int idUsuario, string nombreFormulario, string tipo)
        {
            var usuario = GetUserById(idUsuario);
            if (usuario != null && usuario.Rol == "Administrador")
                return true;

            var dt = DbHelper.ExecuteQuery(@"
        SELECT pf.lectura, pf.escritura, pf.eliminacion
        FROM tbPermisoFormulario pf
        INNER JOIN tbFormulario f ON pf.idFormulario = f.idFormulario
        WHERE pf.idUsuario = @id AND f.nombreFormulario = @form",
                new SqlParameter("@id", idUsuario),
                new SqlParameter("@form", nombreFormulario));

            if (dt.Rows.Count == 0) return false;

            var row = dt.Rows[0];

            if (tipo == "lectura")
                return Convert.ToBoolean(row["lectura"]);
            else if (tipo == "escritura")
                return Convert.ToBoolean(row["escritura"]);
            else if (tipo == "eliminacion")
                return Convert.ToBoolean(row["eliminacion"]);
            else
                return false;
        }


        public static DataTable GetFormularios()
        {
            return DbHelper.ExecuteQuery("SELECT idFormulario, nombreFormulario FROM tbFormulario");
        }

    }
}
