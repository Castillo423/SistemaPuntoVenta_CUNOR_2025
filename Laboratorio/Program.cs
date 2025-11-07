using Laboratorio.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laboratorio
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                if (!UserRepository.AnyAdmin())
                {
                    UserRepository.CreateUser(
                        username: "admin",
                        email: "admin@local",
                        password: "Admin123!",
                        rol: "Administrador",
                        estado: true,
                        pregunta1: "¿Color favorito?", respuesta1: "azul",
                        pregunta2: "¿Ciudad natal?", respuesta2: "Guatemala"
                    );
                    MessageBox.Show("Administrador creado: user=admin / pass=Admin123!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al crear admin: " + ex.Message);
            }

            Application.Run(new Form1());
        }
    }
}
