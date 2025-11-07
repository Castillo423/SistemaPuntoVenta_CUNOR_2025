using Laboratorio.Data;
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
    public partial class SeleccionarProducto : Form
    {
        public ProductoSeleccionadoDto ProductoSeleccionado { get; private set; }
        public SeleccionarProducto()
        {
            InitializeComponent();
        }

        private void SeleccionarProducto_Load(object sender, EventArgs e)
        {
            dgvProductos.DataSource = ProductoRepository.GetAll();

            if (dgvProductos.Columns["idProducto"] != null)
                dgvProductos.Columns["idProducto"].HeaderText = "ID";

            if (dgvProductos.Columns["nombre"] != null)
                dgvProductos.Columns["nombre"].HeaderText = "Producto";

            if (dgvProductos.Columns["precio"] != null)
                dgvProductos.Columns["precio"].HeaderText = "Precio";

            if (dgvProductos.Columns["cantidad"] != null)
                dgvProductos.Columns["cantidad"].HeaderText = "Cantidad";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            var fila = dgvProductos.SelectedRows[0];

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida.");
                return;
            }

            if (!decimal.TryParse(txtDescuento.Text, out decimal descuento) || descuento < 0 || descuento > 100)
            {
                MessageBox.Show("Ingrese un descuento entre 0 y 100.");
                return;
            }

            int stockDisponible = Convert.ToInt32(fila.Cells["cantidad"].Value);
            if (cantidad > stockDisponible)
            {
                MessageBox.Show($"Solo hay {stockDisponible} unidades disponibles.");
                return;
            }

            ProductoSeleccionado = new ProductoSeleccionadoDto
            {
                IdProducto = Convert.ToInt32(fila.Cells["idProducto"].Value),
                Nombre = fila.Cells["nombre"].Value.ToString(),
                PrecioUnitario = Convert.ToDecimal(fila.Cells["precio"].Value),
                Cantidad = cantidad,
                Descuento = descuento
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
