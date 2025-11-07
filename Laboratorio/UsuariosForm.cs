using Laboratorio.Data;
using System;
using System.Windows.Forms;

namespace Laboratorio
{
    public partial class UsuariosForm : Form
    {
        private UserDto usuarioActual;

        public UsuariosForm(UserDto u)
        {
            InitializeComponent();
            usuarioActual = u;
        }

        private void UsuariosForm_Load(object sender, EventArgs e)
        {
            dgvUsuarios.DataSource = UserRepository.GetAllUsers();
            dgvUsuarios.Visible = true;

            btnEditar.Visible = true;
            btnEliminar.Visible = true;
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!UserRepository.TienePermiso(usuarioActual.IdUsuario, "Usuarios", "eliminacion"))
            {
                MessageBox.Show("No tiene permiso para eliminar usuarios.");
                return;
            }

            if (dgvUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para eliminar.");
                return;
            }

            int idUsuario = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["IdUsuario"].Value);

            var confirm = MessageBox.Show("¿Está seguro de que desea eliminar este usuario?", "Confirmar", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                UserRepository.DeleteUser(idUsuario);
                MessageBox.Show("Usuario eliminado correctamente.");
                dgvUsuarios.DataSource = UserRepository.GetAllUsers();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (!UserRepository.TienePermiso(usuarioActual.IdUsuario, "Usuarios", "escritura"))
            {
                MessageBox.Show("No tiene permiso para editar usuarios.");
                return;
            }

            if (dgvUsuarios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una fila para editar.");
                return;
            }

            int idUsuario = Convert.ToInt32(dgvUsuarios.SelectedRows[0].Cells["IdUsuario"].Value);

            var form = new EditarUsuario(idUsuario);
            form.ShowDialog();
            dgvUsuarios.DataSource = UserRepository.GetAllUsers();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            new MainForm(usuarioActual).Show();
            this.Close();
        }
    }
}
