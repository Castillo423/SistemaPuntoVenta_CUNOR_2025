using Laboratorio.Data;
using Laboratorio.Repositorios;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Laboratorio
{
    public partial class Compras : Form
    {
        private UserDto usuario;

        public Compras(UserDto u)
        {
            if (!UserRepository.TienePermiso(u.IdUsuario, "Compras", "lectura"))
            {
                MessageBox.Show("No tiene permiso para acceder al módulo de Compras.");
                this.Close();
                return;
            }

            InitializeComponent();
            usuario = u;
        }

        private void Compras_Load(object sender, EventArgs e)
        {
            CargarCompras();

            btnAgregar.Enabled = UserRepository.TienePermiso(usuario.IdUsuario, "Compras", "escritura");
            btnEliminar.Enabled = UserRepository.TienePermiso(usuario.IdUsuario, "Compras", "eliminacion");
        }

        private void CargarCompras()
        {
            dgvCompras.DataSource = CompraRepository.GetAll();
            dgvCompras.Columns["IdCompra"].HeaderText = "ID";
            dgvCompras.Columns["IdProveedor"].HeaderText = "Proveedor";
            dgvCompras.Columns["NumeroFactura"].HeaderText = "Factura";
            dgvCompras.Columns["FechaCompra"].HeaderText = "Fecha";
            dgvCompras.Columns["TotalCompra"].HeaderText = "Total";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var form = new AgregarCompra();
            form.FormClosed += (s, args) => CargarCompras();
            form.ShowDialog();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCompras.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una compra para eliminar.");
                return;
            }

            var id = Convert.ToInt32(dgvCompras.SelectedRows[0].Cells["IdCompra"].Value);
            CompraRepository.Delete(id);
            CargarCompras();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            var form = new MainForm(usuario);
            form.Show();
            this.Close();
        }
    }
}
