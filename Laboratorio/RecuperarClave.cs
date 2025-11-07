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
    public partial class RecuperarClave : Form
    {
        public RecuperarClave()
        {
            InitializeComponent();
        }

        private void RecuperarClave_Load(object sender, EventArgs e)
        {

        }

        private void btnValidar_Click(object sender, EventArgs e)
        {
            string usuarioCorreo = txtUsuarioCorreo.Text.Trim();

            var preguntas = UserRepository.GetPreguntas(usuarioCorreo);

            if (preguntas.pregunta1 == null)
            {
                MessageBox.Show("Usuario o correo no encontrado.");
                return;
            }

            lblPregunta1.Text = preguntas.pregunta1;
            lblPregunta2.Text = preguntas.pregunta2;


            txtRespuesta1.Enabled = true;
            txtRespuesta2.Enabled = true;
            txtNuevaClave.Enabled = true;
            txtConfirmarClave.Enabled = true;
            btnCambiarClave.Enabled = true;
        }

        private void btnCambiarClave_Click(object sender, EventArgs e)
        {
            string usuarioCorreo = txtUsuarioCorreo.Text.Trim();
            string r1 = txtRespuesta1.Text.Trim();
            string r2 = txtRespuesta2.Text.Trim();
            string nuevaClave = txtNuevaClave.Text;
            string confirmar = txtConfirmarClave.Text;

            if (string.IsNullOrEmpty(nuevaClave) || string.IsNullOrEmpty(confirmar))
            {
                MessageBox.Show("Ingrese y confirme la nueva contraseña.");
                return;
            }

            if (nuevaClave.Length < 8)
            {
                MessageBox.Show("La nueva contraseña debe tener al menos 8 caracteres.");
                return;
            }

            if (nuevaClave != confirmar)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                return;
            }

            if (!UserRepository.ValidarRespuestas(usuarioCorreo, r1, r2))
            {
                MessageBox.Show("Las respuestas no son correctas.");
                return;
            }

            UserRepository.ActualizarClave(usuarioCorreo, nuevaClave);
            MessageBox.Show("Contraseña actualizada correctamente.");
            this.Close();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Close();
        }
    }
}
