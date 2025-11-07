using Laboratorio.Data;
using Laboratorio.Repositorios;
using Laboratorio.Dtos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laboratorio
{
    public partial class ReportesClientes : Form
    {
        private static string cadena = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=UsuariosDB;Integrated Security=True";
        private UserDto usuario;

        public ReportesClientes(UserDto u)
        {
            InitializeComponent();
            usuario = u;
        }

        private void ReportesClientes_Load(object sender, EventArgs e)
        {
            CargarFiltros();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Hide();
            var reportes = new Reportes(usuario);
            reportes.Show();
        }

        private void CargarFiltros()
        {
            cmbCliente.DataSource = ClienteRepository.GetAll();
            cmbCliente.DisplayMember = "Nombre";
            cmbCliente.ValueMember = "IdCliente";

            cmbProducto.DataSource = ProductoRepository.GetAll();
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.ValueMember = "IdProducto";

            cmbAgrupacion.Items.Clear();
            cmbAgrupacion.Items.Add("Día");
            cmbAgrupacion.Items.Add("Mes");
            cmbAgrupacion.Items.Add("Año");
            cmbAgrupacion.SelectedIndex = 0;
        }

        private void btnBuscarVentas_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null)
            {
                MessageBox.Show("Por favor, selecciona un cliente válido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idCliente = Convert.ToInt32(cmbCliente.SelectedValue);
            DateTime fechaInicio = dtInicioVentas.Value.Date;
            DateTime fechaFin = dtFinVentas.Value.Date;

            string query = @"
                SELECT 
                    v.numeroFactura,
                    v.fecha,
                    c.nombre AS Cliente,
                    p.nombre AS Producto,
                    dv.cantidad,
                    dv.precioUnitario,
                    (dv.precioUnitario * dv.cantidad) AS Total
                FROM tbVenta v
                INNER JOIN tbCliente c ON v.idCliente = c.idCliente
                INNER JOIN tbDetalleVenta dv ON v.idVenta = dv.idVenta
                INNER JOIN tbProducto p ON dv.idProducto = p.idProducto
                WHERE v.estado = 1
                  AND c.estado = 1
                  AND v.idCliente = @idCliente
                  AND v.fecha BETWEEN @fechaInicio AND @fechaFin
                ORDER BY v.fecha DESC;
            ";

            using (SqlConnection conn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@idCliente", idCliente);
                cmd.Parameters.AddWithValue("@fechaInicio", fechaInicio);
                cmd.Parameters.AddWithValue("@fechaFin", fechaFin);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                try
                {
                    conn.Open();
                    da.Fill(dt);
                    dgvVentas.DataSource = dt;

                    decimal ingresoTotal = dt.AsEnumerable()
                        .Sum(row => row.Field<decimal>("Total"));

                    lblTotalIngresos.Text = $"Ingreso total: Q{ingresoTotal:F2}";

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No se encontraron ventas para el cliente seleccionado en el rango de fechas.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al consultar ventas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnProductosVendidos_Click(object sender, EventArgs e)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand(@"
                    SELECT pr.nombre AS Producto, SUM(d.cantidad) AS CantidadVendida
                    FROM tbDetalleVenta d
                    JOIN tbProducto pr ON d.idProducto = pr.idProducto
                    GROUP BY pr.nombre
                    ORDER BY CantidadVendida DESC", con);

                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvProductosVendidos.DataSource = dt;
            }
        }

        private void btnIngresosAgrupados_Click(object sender, EventArgs e)
        {
            string agrupacion = cmbAgrupacion.SelectedItem.ToString();
            string campo = agrupacion == "Día" ? "CONVERT(date, v.fecha)" :
                           agrupacion == "Mes" ? "FORMAT(v.fecha, 'yyyy-MM')" :
                           "YEAR(v.fecha)";

            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand($@"
                    SELECT {campo} AS Periodo, SUM(v.total) AS Ingresos
                    FROM tbVenta v
                    WHERE v.estado = 1
                    GROUP BY {campo}
                    ORDER BY {campo}", con);

                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvIngresosAgrupados.DataSource = dt;
            }
        }

        private void btnFacturasEmitidas_Click(object sender, EventArgs e)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand(@"
                    SELECT v.numeroFactura, v.fecha, c.nombre AS Cliente, v.total, v.formaPago
                    FROM tbVenta v
                    JOIN tbCliente c ON v.idCliente = c.idCliente
                    WHERE v.estado = 1
                    ORDER BY v.fecha DESC", con);

                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvFacturas.DataSource = dt;
            }
        }

        private void btnProductosMasVendidos_Click(object sender, EventArgs e)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand(@"
            SELECT 
                pr.nombre AS Producto, 
                SUM(dv.cantidad) AS CantidadVendida,
                SUM(dv.precioUnitario * dv.cantidad) AS TotalGenerado
            FROM tbDetalleVenta dv
            INNER JOIN tbProducto pr ON dv.idProducto = pr.idProducto
            GROUP BY pr.nombre
            ORDER BY CantidadVendida DESC", con);

                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvProductosVendidos.DataSource = dt;
            }
        }
    }
}
