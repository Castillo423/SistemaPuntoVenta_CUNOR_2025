using Laboratorio.Data;
using Laboratorio.Dtos;
using Laboratorio.Repositorios;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace Laboratorio
{
    public partial class AgregarVenta : Form
    {
        private UserDto usuario;
        private List<DetalleVentaDto> detalle = new List<DetalleVentaDto>();

        public AgregarVenta(UserDto u)
        {
            InitializeComponent();
            usuario = u;
            dgvDetalle.CellValueChanged += dgvDetalle_CellValueChanged;
            cbCliente.SelectedIndexChanged += cbCliente_SelectedIndexChanged;
        }

        private void AgregarVenta_Load(object sender, EventArgs e)
        {
            dtFecha.Value = DateTime.Now;

            txtNumeroFactura.Text = VentaRepository.GenerarNumeroFactura();

            cbCliente.DataSource = ClienteRepository.GetAll();
            cbCliente.DisplayMember = "Nombre";
            cbCliente.ValueMember = "IdCliente";

            if (cbCliente.SelectedItem is ClienteDto cliente)
            {
                txtNITCliente.Text = cliente.NIT;
            }

            cmbFormaDePago.Items.Clear();
            cmbFormaDePago.Items.Add("Efectivo");
            cmbFormaDePago.Items.Add("Tarjeta");
            cmbFormaDePago.Items.Add("Transferencia");
            cmbFormaDePago.SelectedIndex = 0;
        }

        private void cbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbCliente.SelectedItem is ClienteDto cliente)
            {
                txtNITCliente.Text = cliente.NIT;
            }
        }

        private void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            var inventario = new InventarioForm(usuario, seleccionar: true);
            if (inventario.ShowDialog() == DialogResult.OK)
            {
                if (inventario.ProductosSeleccionados == null || !inventario.ProductosSeleccionados.Any())
                {
                    MessageBox.Show("No se seleccionó ningún producto.");
                    return;
                }

                foreach (var producto in inventario.ProductosSeleccionados)
                {
                    int stockActual = ProductoRepository.ObtenerStock(producto.IdProducto);
                    if (stockActual < 1)
                    {
                        MessageBox.Show($"El producto '{producto.Nombre}' no tiene stock disponible.");
                        continue;
                    }

                    var detalleItem = new DetalleVentaDto
                    {
                        IdProducto = producto.IdProducto,
                        NombreProducto = producto.Nombre,
                        Cantidad = 1,
                        PrecioUnitario = producto.Precio,
                        Descuento = 0
                    };

                    detalle.Add(detalleItem);
                }

                ActualizarDetalle();
            }
        }

        private void ActualizarDetalle()
        {
            dgvDetalle.DataSource = null;
            dgvDetalle.DataSource = detalle;

            decimal subtotal = detalle.Sum(d => d.Cantidad * d.PrecioUnitario * (1 - d.Descuento / 100m));
            decimal descuentoGeneral = nudDescuentoGeneral.Value;
            decimal totalFinal = subtotal * (1 - descuentoGeneral / 100m);

            lblTotal.Text = $"Total: Q{totalFinal:F2}";
        }

        private void dgvDetalle_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            ActualizarDetalle();
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (detalle.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un producto.");
                return;
            }

            string numeroFactura = txtNumeroFactura.Text.Trim();
            if (VentaRepository.ExisteFactura(numeroFactura))
            {
                MessageBox.Show("El número de factura ya existe.");
                return;
            }

            foreach (var item in detalle)
            {
                if (!ValidadorTransacciones.PrecioValido(item.PrecioUnitario))
                {
                    MessageBox.Show("Hay un precio inválido.");
                    return;
                }

                if (!ValidadorTransacciones.CantidadValida(item.Cantidad))
                {
                    MessageBox.Show("Hay una cantidad inválida.");
                    return;
                }

                if (!ValidadorTransacciones.DescuentoValido(item.Descuento))
                {
                    MessageBox.Show("Hay un descuento fuera de rango (0–100%).");
                    return;
                }

                int stockActual = ProductoRepository.ObtenerStock(item.IdProducto);
                if (item.Cantidad > stockActual)
                {
                    MessageBox.Show($"No hay suficiente stock para el producto '{item.NombreProducto}'. Stock disponible: {stockActual}");
                    return;
                }
            }

            DateTime fecha = dtFecha.Value;
            decimal subtotal = detalle.Sum(d => d.Cantidad * d.PrecioUnitario * (1 - d.Descuento / 100m));
            decimal descuentoGeneral = nudDescuentoGeneral.Value;
            decimal total = subtotal * (1 - descuentoGeneral / 100m);
            int idCliente = (int)cbCliente.SelectedValue;
            int idUsuario = usuario.IdUsuario;
            string formaPago = cmbFormaDePago.SelectedItem.ToString();

            int idVenta = VentaRepository.InsertarVenta(numeroFactura, fecha, total, idCliente, idUsuario, formaPago, descuentoGeneral);

            foreach (var item in detalle)
            {
                VentaRepository.InsertarDetalle(idVenta, item);
                ProductoRepository.ActualizarStock(item.IdProducto, -item.Cantidad);
            }

            MessageBox.Show("Venta registrada correctamente.");
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtNumeroFactura_TextChanged(object sender, EventArgs e)
        {
            // 
        }

        private void btnEliminarProducto_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow != null)
            {
                int index = dgvDetalle.CurrentRow.Index;
                detalle.RemoveAt(index);
                ActualizarDetalle();
            }
        }

        private void btnNuevoCliente_Click(object sender, EventArgs e)
        {
            var clientesForm = new Clientes(usuario);
            clientesForm.ShowDialog();

            cbCliente.DataSource = ClienteRepository.GetAll();
        }
    }
}
