using Laboratorio.Data;
using System;
using System.Windows.Forms;

namespace Laboratorio
{
    public partial class MainForm : Form
    {
        private UserDto usuario;

        public MainForm(UserDto u)
        {
            InitializeComponent();
            usuario = u;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Bienvenido, {usuario.NombreUsuario}";

            btnVerUsuarios.Visible = true;

        }

        private void btnVerUsuarios_Click_1(object sender, EventArgs e)
        {
            if (!UserRepository.TienePermiso(usuario.IdUsuario, "Usuarios", "lectura"))
            {
                MessageBox.Show("No tiene permiso para acceder a este módulo.");
                return;
            }

            var form = new UsuariosForm(usuario);
            form.ShowDialog();
            this.Hide();
        }

        private void salirToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void cerrarSesionToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Close();
        }

        private void cambiarClaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new CambiarClave(usuario).Show();
            this.Close();
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            if (!UserRepository.TienePermiso(usuario.IdUsuario, "Inventario", "lectura"))
            {
                MessageBox.Show("No tiene permiso para acceder al módulo de Inventario.");
                return;
            }

            var form = new InventarioForm(usuario);
            form.Show();
            this.Hide();
        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            if (!UserRepository.TienePermiso(usuario.IdUsuario, "Compras", "lectura"))
            {
                MessageBox.Show("No tiene permiso para acceder al módulo de Compras.");
                return;
            }

            var form = new Compras(usuario);
            form.Show();
            this.Hide();
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            if (!UserRepository.TienePermiso(usuario.IdUsuario, "Ventas", "lectura"))
            {
                MessageBox.Show("No tiene permiso para acceder al módulo de Ventas.");
                return;
            }

            var form = new Ventas(usuario);
            form.Show();
            this.Hide();
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            var proveedores = new Proveedores(usuario); 
            proveedores.Show();
            this.Hide();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            var reportes = new Reportes(usuario); 
            reportes.Show();
            this.Hide();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            var clientes = new Clientes(usuario);
            clientes.Show();
            this.Hide();
        }
    }
}
