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
    public partial class EditarUsuario : Form
    {
        private int idUsuario;

        public EditarUsuario(int id)
        {
            InitializeComponent();
            idUsuario = id;
        }


        private void EditarUsuario_Load(object sender, EventArgs e)
        {
            var usuario = UserRepository.GetUserById(idUsuario);
            if (usuario == null)
            {
                MessageBox.Show("Usuario no encontrado.");
                this.Close();
                return;
            }

            txtCorreo.Text = usuario.Correo;

            cmbRol.Items.Clear();
            cmbRol.Items.AddRange(new string[] { "Usuario", "Supervisor", "Administrador" });
            cmbRol.SelectedItem = usuario.Rol;

            chkEstado.Checked = usuario.Estado;

            var permisos = UserRepository.GetPermisos(idUsuario);
            dgvPermisos.Columns.Clear();
            dgvPermisos.Columns.Add("nombreFormulario", "Formulario");
            dgvPermisos.Columns.Add(new DataGridViewCheckBoxColumn() { Name = "lectura", HeaderText = "Lectura" });
            dgvPermisos.Columns.Add(new DataGridViewCheckBoxColumn() { Name = "escritura", HeaderText = "Escritura" });
            dgvPermisos.Columns.Add(new DataGridViewCheckBoxColumn() { Name = "eliminacion", HeaderText = "Eliminación" });
            dgvPermisos.Columns.Add("idFormulario", "ID");
            dgvPermisos.Columns["idFormulario"].Visible = false;



            dgvPermisos.Rows.Clear();

            if (permisos.Rows.Count > 0)
            {
                foreach (DataRow row in permisos.Rows)
                {
                    dgvPermisos.Rows.Add(
                        row["nombreFormulario"].ToString(),
                        Convert.ToBoolean(row["lectura"]),
                        Convert.ToBoolean(row["escritura"]),
                        Convert.ToBoolean(row["eliminacion"]),
                        row["idFormulario"]
                    );
                }
            }
            else
            {
                var formularios = UserRepository.GetFormularios();
                foreach (DataRow row in formularios.Rows)
                {
                    dgvPermisos.Rows.Add(
                        row["nombreFormulario"].ToString(),
                        false, false, false,
                        row["idFormulario"]
                    );
                }
            }
        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string correo = txtCorreo.Text.Trim();
            string rol = cmbRol.SelectedItem?.ToString();
            bool estado = chkEstado.Checked;

            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(rol))
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            try
            {
                UserRepository.UpdateUser(idUsuario, correo, rol, estado);

                var permisos = new List<(int idFormulario, bool lectura, bool escritura, bool eliminacion)>();

                foreach (DataGridViewRow row in dgvPermisos.Rows)
                {
                    if (row.IsNewRow) continue;

                    int idFormulario = Convert.ToInt32(row.Cells["idFormulario"].Value);
                    bool lectura = Convert.ToBoolean(row.Cells["lectura"].Value);
                    bool escritura = Convert.ToBoolean(row.Cells["escritura"].Value);
                    bool eliminacion = Convert.ToBoolean(row.Cells["eliminacion"].Value);

                    permisos.Add((idFormulario, lectura, escritura, eliminacion));
                }

                UserRepository.GuardarPermisos(idUsuario, permisos);

                MessageBox.Show("Usuario y permisos actualizados correctamente.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar usuario: " + ex.Message);
            }
        }

        private void dgvPermisos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
