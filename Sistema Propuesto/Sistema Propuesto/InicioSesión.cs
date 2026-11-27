using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_Propuesto
{
    public partial class InicioSesión : Form
    {
        public InicioSesión()
        {
            InitializeComponent();





        }

        private void button1_Click(object sender, EventArgs e)
        {


            if (textBox1.Text == "ODUVAL" && int.Parse(textBox2.Text) == 2221)
            {

                MenuPrincipal menuPrincipal = new MenuPrincipal();

                menuPrincipal.FormClosed += (s, args) => this.Close();
                this.Hide();

                menuPrincipal.Show();

            }

            else
            {

                MessageBox.Show(
                    "Usuario o contraseña incorrectos.",
                    "Error de inicio de sesión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

            };

        }
    }
}
