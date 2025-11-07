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
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }

        private void Register_Load(object sender, EventArgs e)
        {

            cmbPregunta1.Items.AddRange(new string[]
            {
                "¿Cuál es el nombre de tu primera mascota?",
                "¿Cuál es tu comida favorita?",
                "¿En qué ciudad naciste?"
            });

            cmbPregunta2.Items.AddRange(new string[]
            {
                "¿Cuál es tu color favorito?",
                "¿Cuál fue tu primer trabajo?",
                "¿Cuál es tu película favorita?"
            });


            cmbPregunta1.SelectedIndex = 0;
            cmbPregunta2.SelectedIndex = 0;
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            string user = txtUsuario.Text.Trim();
            string email = txtEmail.Text.Trim();
            string pass = txtPass.Text;
            string confirm = txtConfirm.Text;
            string pregunta1 = cmbPregunta1.SelectedItem?.ToString();
            string respuesta1 = txtRespuesta1.Text.Trim();
            string pregunta2 = cmbPregunta2.SelectedItem?.ToString();
            string respuesta2 = txtRespuesta2.Text.Trim();


            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(confirm))
            {
                MessageBox.Show("Complete todos los campos obligatorios.");
                return;
            }

            if (pass.Length < 8)
            {
                MessageBox.Show("La contraseña debe tener al menos 8 caracteres.");
                return;
            }

            if (pass != confirm)
            {
                MessageBox.Show("La contraseña y su confirmación no coinciden.");
                return;
            }

            if (string.IsNullOrEmpty(pregunta1) || string.IsNullOrEmpty(respuesta1) ||
                string.IsNullOrEmpty(pregunta2) || string.IsNullOrEmpty(respuesta2))
            {
                MessageBox.Show("Complete ambas preguntas de seguridad.");
                return;
            }

            if (UserRepository.UsernameExists(user))
            {
                MessageBox.Show("El nombre de usuario ya existe.");
                return;
            }

            if (UserRepository.EmailExists(email))
            {
                MessageBox.Show("El correo ya está registrado.");
                return;
            }

            try
            {
                UserRepository.CreateUser(
                    username: user,
                    email: email,
                    password: pass,
                    rol: "Usuario",
                    estado: true,
                    pregunta1: pregunta1,
                    respuesta1: respuesta1,
                    pregunta2: pregunta2,
                    respuesta2: respuesta2
                );

                MessageBox.Show("Usuario creado correctamente.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear usuario: " + ex.Message);
            }
        }
    }
}
