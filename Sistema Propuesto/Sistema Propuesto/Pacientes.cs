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
    public partial class Pacientes : Form
    {
        public Pacientes()
        {
            InitializeComponent();
        }

        private void Pacientes_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MenuPrincipal menuPrincipal = new MenuPrincipal();

            menuPrincipal.FormClosed += (s, args) => this.Close();
            this.Hide();

            menuPrincipal.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Citas menuPrincipal = new Citas();

            menuPrincipal.FormClosed += (s, args) => this.Close();
            this.Hide();

            menuPrincipal.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Reportes menuPrincipal = new Reportes();

            menuPrincipal.FormClosed += (s, args) => this.Close();
            this.Hide();

            menuPrincipal.Show();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            Reportes menuPrincipal = new Reportes();

            menuPrincipal.FormClosed += (s, args) => this.Close();
            this.Hide();

            menuPrincipal.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Historial menuPrincipal = new Historial();

            menuPrincipal.FormClosed += (s, args) => this.Close();
            this.Hide();

            menuPrincipal.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Facturacion menuPrincipal = new Facturacion();

            menuPrincipal.FormClosed += (s, args) => this.Close();
            this.Hide();

            menuPrincipal.Show();
        }
    }
}
