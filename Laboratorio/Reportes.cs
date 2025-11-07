using Laboratorio.Data;
using Laboratorio.Repositorios;
using Laboratorio.Dtos;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Laboratorio
{
    public partial class Reportes : Form

    {
        private UserDto usuario;

        public Reportes(UserDto u)
        {
            InitializeComponent();
            usuario = u;
        }

        private void Reportes_Load(object sender, EventArgs e)
        {
            CargarProveedores();
        }

        private void CargarProveedores()
        {
            var lista = ProveedorRepository.GetAll();
            cmbProveedor.DataSource = lista;
            cmbProveedor.DisplayMember = "Nombre";
            cmbProveedor.ValueMember = "IdProveedor";
        }

        private void btnBuscarCompras_Click(object sender, EventArgs e)
        {
            int idProveedor = (int)cmbProveedor.SelectedValue;
            DateTime inicio = dtInicio.Value.Date;
            DateTime fin = dtFin.Value.Date;

            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand(@"
                    SELECT c.numeroFactura, c.fechaCompra, p.nombre AS Proveedor, pr.nombre AS Producto,
                           d.cantidad, d.precioUnitario, d.descuento,
                           (d.cantidad * d.precioUnitario * (1 - d.descuento / 100.0)) AS Total
                    FROM tbCompra c
                    JOIN tbProveedor p ON c.idProveedor = p.idProveedor
                    JOIN tbDetalleCompra d ON c.idCompra = d.idCompra
                    JOIN tbProducto pr ON d.idProducto = pr.idProducto
                    WHERE c.idProveedor = @id AND c.fechaCompra BETWEEN @inicio AND @fin", con);

                cmd.Parameters.AddWithValue("@id", idProveedor);
                cmd.Parameters.AddWithValue("@inicio", inicio);
                cmd.Parameters.AddWithValue("@fin", fin);

                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvCompras.DataSource = dt;
            }
        }

        private void btnStockBajo_Click(object sender, EventArgs e)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand(@"
                    SELECT nombre AS Producto, cantidad AS Existencias, stockMinimo AS StockMinimo
                    FROM tbProducto
                    WHERE cantidad < stockMinimo", con);

                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvStockBajo.DataSource = dt;
            }
        }

        private void btnSinExistencia_Click(object sender, EventArgs e)
        {
            using (var con = Conexion.Conectar())
            {
                var cmd = new SqlCommand(@"
                    SELECT nombre AS Producto, cantidad AS Existencias
                    FROM tbProducto
                    WHERE cantidad = 0", con);

                var dt = new DataTable();
                dt.Load(cmd.ExecuteReader());
                dgvSinExistencia.DataSource = dt;
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Hide();
            var main = new MainForm(usuario);
            main.Show();
        }

        private void btnReportesClientes_Click(object sender, EventArgs e)
        {
            this.Hide();
            var reportesClientes = new ReportesClientes(usuario);
            reportesClientes.Show();
        }
    }
}
