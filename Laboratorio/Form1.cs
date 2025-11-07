using Laboratorio.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laboratorio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsuario.Text.Trim();
            string pass = txtPass.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Ingrese usuario y contraseña.");
                return;
            }

            var u = UserRepository.Authenticate(user, pass);
            if (u == null)
            {
                MessageBox.Show("Credenciales inválidas o usuario inactivo.");
                return;
            }

            this.Hide();
            var main = new MainForm(u);
            main.ShowDialog();
            this.Hide();
        }

        private void btnRegistro_Click(object sender, EventArgs e)
        {
            var reg = new Register();
            reg.ShowDialog();
        }

        private void btnRecuperarClave_Click(object sender, EventArgs e)
        {
            new RecuperarClave().Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

    }

}



