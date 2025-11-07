using Laboratorio.Data;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Laboratorio
{
    public partial class CambiarClave : Form
    {
        private UserDto usuario;

        public CambiarClave(UserDto u)
        {
            InitializeComponent();
            usuario = u;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string actual = txtActual.Text;
            string nueva = txtNueva.Text;
            string confirmar = txtConfirmar.Text;

            if (string.IsNullOrEmpty(actual) || string.IsNullOrEmpty(nueva) || string.IsNullOrEmpty(confirmar))
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            var dt = DbHelper.ExecuteQuery(
                "SELECT contrasena FROM tbUsuario WHERE idUsuario = @id",
                new SqlParameter("@id", usuario.IdUsuario));

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Usuario no encontrado.");
                return;
            }

            string storedHash = dt.Rows[0]["contrasena"].ToString();
            if (!SeguridadHelpers.VerifyPassword(storedHash, actual))
            {
                MessageBox.Show("La contraseña actual es incorrecta.");
                return;
            }

            if (nueva != confirmar)
            {
                MessageBox.Show("La nueva contraseña no coincide con la confirmación.");
                return;
            }

            if (nueva == actual)
            {
                MessageBox.Show("La nueva contraseña no puede ser igual a la anterior.");
                return;
            }

            string claveHasheada = SeguridadHelpers.HashPassword(nueva);
            UserRepository.UpdatePassword(usuario.IdUsuario, claveHasheada);
            MessageBox.Show("Contraseña actualizada correctamente.");
            new MainForm(usuario).Show();
            this.Close();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            new MainForm(usuario).Show();
            this.Close();
        }
    }
}
