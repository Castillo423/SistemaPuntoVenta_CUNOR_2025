using Laboratorio.Data;
using Laboratorio.Data.Laboratorio.Data;
using Laboratorio.Dtos;
using Laboratorio.Repositorios;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Laboratorio
{
    public partial class InventarioForm : Form
    {
        private UserDto usuario;

        private bool modoSeleccion = false;
        public List<ProductoDto> ProductosSeleccionados { get; private set; } = new List<ProductoDto>();

        public InventarioForm(UserDto u)
        {
            if (!UserRepository.TienePermiso(u.IdUsuario, "Inventario", "lectura"))
            {
                MessageBox.Show("No tiene permiso para acceder al módulo de Inventario.");
                this.Hide();
                return;
            }

            InitializeComponent();
            usuario = u;
        }

        public InventarioForm(UserDto u, bool seleccionar) : this(u)
        {
            modoSeleccion = seleccionar;
        }

        private void Inventario_Load(object sender, EventArgs e)
        {
            if (modoSeleccion)
            {
                dgvInventario.DataSource = ProductoRepository.GetAllAsDto(); 
            }
            else
            {
                dgvInventario.DataSource = ProductoRepository.GetAll(); 
            }

            btnAgregar.Enabled = UserRepository.TienePermiso(usuario.IdUsuario, "Inventario", "escritura");
            btnEliminar.Enabled = UserRepository.TienePermiso(usuario.IdUsuario, "Inventario", "eliminacion");

            btnSeleccionar.Visible = modoSeleccion;

            dgvInventario.ReadOnly = false;
            foreach (DataGridViewColumn col in dgvInventario.Columns)
            {
                col.ReadOnly = col.Name != "cantidad";
            }

            dgvInventario.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventario.MultiSelect = true;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var form = new AgregarProducto();
            form.ShowDialog();
            dgvInventario.DataSource = ProductoRepository.GetAll();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvInventario.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            int id = Convert.ToInt32(dgvInventario.SelectedRows[0].Cells["idProducto"].Value);
            ProductoRepository.Delete(id);
            dgvInventario.DataSource = ProductoRepository.GetAll();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            new MainForm(usuario).Show();
            this.Close();
        }

        private void dgvInventario_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgvInventario_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvInventario.Columns[e.ColumnIndex].Name == "cantidad")
            {
                if (!UserRepository.TienePermiso(usuario.IdUsuario, "Inventario", "escritura"))
                {
                    MessageBox.Show("No tiene permiso para modificar la cantidad.");
                    dgvInventario.CancelEdit();
                    return;
                }

                var fila = dgvInventario.Rows[e.RowIndex];
                int id = Convert.ToInt32(fila.Cells["idProducto"].Value);
                string valor = fila.Cells["cantidad"].Value?.ToString();

                if (!int.TryParse(valor, out int nuevaCantidad) || nuevaCantidad < 0)
                {
                    MessageBox.Show("La cantidad debe ser un número entero mayor o igual a cero.");
                    fila.Cells["cantidad"].Value = 0;
                    return;
                }

                ProductoRepository.ActualizarCantidad(id, nuevaCantidad);
            }
        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            if (dgvInventario.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione al menos un producto.");
                return;
            }

            foreach (DataGridViewRow row in dgvInventario.SelectedRows)
            {
                var producto = row.DataBoundItem as ProductoDto;
                ProductosSeleccionados.Add(producto);
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

