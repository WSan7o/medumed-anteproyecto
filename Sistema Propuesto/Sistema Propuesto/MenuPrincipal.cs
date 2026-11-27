namespace Sistema_Propuesto
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Pacientes PacientesMenu = new Pacientes();

            PacientesMenu.FormClosed += (s, args) => this.Close();
            this.Hide();

            PacientesMenu.Show();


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
