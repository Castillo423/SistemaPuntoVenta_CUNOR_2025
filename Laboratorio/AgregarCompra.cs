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
    public partial class AgregarCompra : Form
    {
        public AgregarCompra()
        {
            InitializeComponent();
        }

        private void txtFactura_TextChanged(object sender, EventArgs e)
        {

        }

        private void InicializarDetalle()
        {
            dgvDetalle.Columns.Clear(); 

            dgvDetalle.Columns.Add("IdProducto", "ID");
            dgvDetalle.Columns.Add("NombreProducto", "Producto");
            dgvDetalle.Columns.Add("Cantidad", "Cantidad");
            dgvDetalle.Columns.Add("PrecioUnitario", "Precio");
            dgvDetalle.Columns.Add("Descuento", "Descuento");
            dgvDetalle.Columns.Add("Subtotal", "Subtotal");

            dgvDetalle.AllowUserToAddRows = false;
        }

        private void dgvDetalle_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvDetalle.Rows)
            {
                if (row.IsNewRow) continue;

                if (decimal.TryParse(row.Cells["PrecioUnitario"].Value?.ToString(), out decimal precio) &&
                    int.TryParse(row.Cells["Cantidad"].Value?.ToString(), out int cantidad) &&
                    decimal.TryParse(row.Cells["Descuento"].Value?.ToString(), out decimal descuento))
                {
                    var subtotal = (precio * cantidad) * (1 - descuento / 100);
                    row.Cells["Subtotal"].Value = subtotal;
                    total += subtotal;
                }
            }

            lblTotal.Text = $"Total: Q{total:N2}";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            {
                if (cmbProveedor.SelectedItem == null || string.IsNullOrWhiteSpace(txtFactura.Text))
                {
                    MessageBox.Show("Debe ingresar proveedor y número de factura.");
                    return;
                }

                if (CompraRepository.ExisteFactura(txtFactura.Text.Trim()))
                {
                    MessageBox.Show("El número de factura ya existe.");
                    return;
                }

                foreach (DataGridViewRow row in dgvDetalle.Rows)
                {
                    if (row.IsNewRow) continue;

                    decimal precio = Convert.ToDecimal(row.Cells["PrecioUnitario"].Value);
                    int cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value);
                    decimal descuento = Convert.ToDecimal(row.Cells["Descuento"].Value);

                    if (!ValidadorTransacciones.PrecioValido(precio))
                    {
                        MessageBox.Show("Hay un precio inválido.");
                        return;
                    }

                    if (!ValidadorTransacciones.CantidadValida(cantidad))
                    {
                        MessageBox.Show("Hay una cantidad inválida.");
                        return;
                    }

                    if (!ValidadorTransacciones.DescuentoValido(descuento))
                    {
                        MessageBox.Show("Hay un descuento fuera de rango (0–100%).");
                        return;
                    }
                }

                var compra = new CompraDto
                {
                    IdProveedor = (int)cmbProveedor.SelectedValue,
                    NumeroFactura = txtFactura.Text.Trim(),
                    FechaCompra = dtpFecha.Value,
                    TotalCompra = CalcularTotal()
                };

                int idCompra = CompraRepository.Add(compra);

                foreach (DataGridViewRow row in dgvDetalle.Rows)
                {
                    if (row.IsNewRow) continue;

                    var detalle = new DetalleCompraDto
                    {
                        IdCompra = idCompra,
                        IdProducto = Convert.ToInt32(row.Cells["IdProducto"].Value),
                        Cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value),
                        PrecioUnitario = Convert.ToDecimal(row.Cells["PrecioUnitario"].Value),
                        Descuento = Convert.ToDecimal(row.Cells["Descuento"].Value),
                        Subtotal = Convert.ToDecimal(row.Cells["Subtotal"].Value)
                    };

                    DetalleCompraRepository.Add(detalle);
                    ProductoRepository.ActualizarStock(detalle.IdProducto, detalle.Cantidad);
                }

                MessageBox.Show("Compra registrada correctamente.");
                this.Close();
            }
        }

        private decimal CalcularTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvDetalle.Rows)
            {
                if (row.IsNewRow) continue;
                total += Convert.ToDecimal(row.Cells["Subtotal"].Value);
            }
            return total;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            var form = new SeleccionarProducto();
            if (form.ShowDialog() == DialogResult.OK)
            {
                var p = form.ProductoSeleccionado;
                if (p == null)
                {
                    MessageBox.Show("No se seleccionó ningún producto.");
                    return;
                }

                decimal subtotal = (p.PrecioUnitario * p.Cantidad) * (1 - p.Descuento / 100);

                dgvDetalle.Rows.Add(p.IdProducto, p.Nombre, p.Cantidad, p.PrecioUnitario, p.Descuento, subtotal);
                ActualizarTotal();
            }
        }

        private void ActualizarTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvDetalle.Rows)
            {
                if (row.IsNewRow) continue;
                total += Convert.ToDecimal(row.Cells["Subtotal"].Value);
            }
            lblTotal.Text = $"Total: Q{total:N2}";
        }

        private void AgregarCompra_Load(object sender, EventArgs e)
        {
            var proveedores = ProveedorRepository.GetAll();
            cmbProveedor.DataSource = proveedores;
            cmbProveedor.DisplayMember = "Nombre";
            cmbProveedor.ValueMember = "IdProveedor";

            dtpFecha.Value = DateTime.Now;
            txtFactura.Text = CompraRepository.GenerarNumeroFactura();
            txtFactura.ReadOnly = true;

            InicializarDetalle();
        }
    }
}
