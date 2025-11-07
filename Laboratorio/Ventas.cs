using Laboratorio.Data;
using Laboratorio.Repositorios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laboratorio
{
    public partial class Ventas : Form
    {
        private UserDto usuario;

        public Ventas(UserDto u)
        {
            if (!UserRepository.TienePermiso(u.IdUsuario, "Ventas", "lectura"))
            {
                MessageBox.Show("No tiene permiso para acceder al módulo de Ventas.");
                this.Close();
                return;
            }

            InitializeComponent();
            usuario = u;
        }

        private void Ventas_Load(object sender, EventArgs e)
        {
            dgvVentas.DataSource = VentaRepository.GetAll();

            dgvVentas.Columns["IdVenta"].HeaderText = "ID";
            dgvVentas.Columns["NumeroFactura"].HeaderText = "Factura";
            dgvVentas.Columns["FechaVenta"].HeaderText = "Fecha";
            dgvVentas.Columns["TotalVenta"].HeaderText = "Total";
            dgvVentas.Columns["FormaPago"].HeaderText = "Pago";
            dgvVentas.Columns["NITCliente"].HeaderText = "NIT";
            dgvVentas.Columns["NombreCliente"].HeaderText = "Cliente";

            btnAgregar.Enabled = UserRepository.TienePermiso(usuario.IdUsuario, "Ventas", "escritura");
            btnCancelar.Enabled = UserRepository.TienePermiso(usuario.IdUsuario, "Ventas", "eliminacion");
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var form = new AgregarVenta(usuario);
            form.ShowDialog();
            dgvVentas.DataSource = VentaRepository.GetAll();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (dgvVentas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una venta.");
                return;
            }

            int id = Convert.ToInt32(dgvVentas.SelectedRows[0].Cells["idVenta"].Value);
            VentaRepository.Cancelar(id);
            dgvVentas.DataSource = VentaRepository.GetAll();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            new MainForm(usuario).Show();
            this.Close();
        }
    }
}
