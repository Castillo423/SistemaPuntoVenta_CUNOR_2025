using Laboratorio.Data;
using Laboratorio.Dtos;
using Laboratorio.Repositorios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Laboratorio
{
    public partial class Clientes : Form
    {

        private UserDto usuario;

        public Clientes(UserDto u)
        {
            InitializeComponent();
            usuario = u;
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Hide();
            var main = new MainForm(usuario);
            main.Show();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string nit = mtxtNIT.Text.Trim();
            string direccion = txtDireccion.Text.Trim();
            string telefono = mtxtTelefono.Text.Trim();
            string correo = txtCorreo.Text.Trim();

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(nit))
            {
                MessageBox.Show("Nombre y NIT son obligatorios.");
                return;
            }

            if (!Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Correo no válido.");
                return;
            }

            if (ClienteRepository.ExisteNIT(nit))
            {
                MessageBox.Show("Ya existe un cliente con ese NIT.");
                return;
            }

            var cliente = new ClienteDto
            {
                Nombre = nombre,
                NIT = nit,
                Direccion = direccion,
                Telefono = telefono,
                Correo = correo,
                Estado = true
            };

            ClienteRepository.Insertar(cliente);
            MessageBox.Show("Cliente registrado correctamente.");
            LimpiarCampos();
            CargarClientes();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            mtxtNIT.Clear();
            txtDireccion.Clear();
            mtxtTelefono.Clear();
            txtCorreo.Clear();
        }
        private void CargarClientes()
        {
            var lista = ClienteRepository.Buscar("");
            dgvClientes.DataSource = lista;
        }

        private void Clientes_Load(object sender, EventArgs e)
        {
            CargarClientes();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                MessageBox.Show("Ingrese un nombre o NIT para buscar.");
                return;
            }

            var lista = ClienteRepository.Buscar(filtro);
            dgvClientes.DataSource = lista;
        }

        private void mtxtTelefono_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
