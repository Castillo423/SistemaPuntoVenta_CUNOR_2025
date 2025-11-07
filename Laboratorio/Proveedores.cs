using Laboratorio.Data;
using Laboratorio.Dtos;
using Laboratorio.Repositorios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Laboratorio
{
    public partial class Proveedores : Form
    {
        private UserDto usuario;

        public Proveedores(UserDto u)
        {
            InitializeComponent();
            usuario = u;
            CargarProveedores();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            var proveedor = new ProveedorDto
            {
                Nombre = txtNombre.Text.Trim(),
                NIT = txtNIT.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Direccion = txtDireccion.Text.Trim()
            };

            if (ProveedorRepository.ExisteNIT(proveedor.NIT))
            {
                MessageBox.Show("El NIT ya está registrado.");
                return;
            }

            ProveedorRepository.Add(proveedor);
            MessageBox.Show("Proveedor registrado correctamente.");
            CargarProveedores();
            LimpiarCampos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            if (dgvProveedores.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un proveedor para editar.");
                return;
            }

            int id = (int)dgvProveedores.CurrentRow.Cells["IdProveedor"].Value;

            var proveedor = new ProveedorDto
            {
                IdProveedor = id,
                Nombre = txtNombre.Text.Trim(),
                NIT = txtNIT.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Direccion = txtDireccion.Text.Trim()
            };

            ProveedorRepository.Update(proveedor);
            MessageBox.Show("Proveedor actualizado correctamente.");
            CargarProveedores();
            LimpiarCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProveedores.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un proveedor para eliminar.");
                return;
            }

            int id = (int)dgvProveedores.CurrentRow.Cells["IdProveedor"].Value;

            var confirm = MessageBox.Show("¿Estás seguro de eliminar este proveedor?", "Confirmar", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                ProveedorRepository.Delete(id);
                MessageBox.Show("Proveedor eliminado correctamente.");
                CargarProveedores();
                LimpiarCampos();
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Hide();
            var main = new MainForm(usuario);
            main.Show();
        }

        private void dgvProveedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var fila = dgvProveedores.Rows[e.RowIndex];
                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtNIT.Text = fila.Cells["NIT"].Value.ToString();
                txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
                txtCorreo.Text = fila.Cells["Correo"].Value.ToString();
                txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            var filtro = txtBuscar.Text.Trim().ToLower();
            var lista = ProveedorRepository.GetAll()
                .Where(p => p.Nombre.ToLower().Contains(filtro) || p.NIT.ToLower().Contains(filtro))
                .ToList();
            dgvProveedores.DataSource = lista;
        }

        private void CargarProveedores()
        {
            dgvProveedores.DataSource = ProveedorRepository.GetAll();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtNIT.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio.");
                return false;
            }

            if (!Regex.IsMatch(txtNIT.Text, @"^\d{7}-[Kk0-9]$"))
            {
                MessageBox.Show("El NIT no tiene un formato válido.");
                return false;
            }

            if (!Regex.IsMatch(txtTelefono.Text, @"^\d{4}-\d{4}$"))
            {
                MessageBox.Show("El teléfono debe tener el formato 0000-0000.");
                return false;
            }

            if (!Regex.IsMatch(txtCorreo.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("El correo no tiene un formato válido.");
                return false;
            }

            return true;
        }
    }
}
