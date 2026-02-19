namespace Caja_de_Compensacion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {
            txtContraseña.Text += "1";
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            txtContraseña.Text += "2";
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            txtContraseña.Text += "3";
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            txtContraseña.Text += "4";
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            txtContraseña.Text += "5";
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            txtContraseña.Text += "6";
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            txtContraseña.Text += "7";
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            txtContraseña.Text += "8";
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            txtContraseña.Text += "9";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtContraseña.Text == "")
            {
                MessageBox.Show("Por favor ingrese la contraseña");
                txtContraseña.Focus();
            }
            else if (txtContraseña.Text == "1357")
            {
                MessageBox.Show("Contraseña correcta");
                this.Hide();
                Ingreso_Datos Datos = new Ingreso_Datos();
                Datos.Show();
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta");
                txtContraseña.Text = "";
                txtContraseña.Focus();
            }
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (txtContraseña.Text.Length > 0)
            {
                txtContraseña.Text = txtContraseña.Text.Substring(0, txtContraseña.Text.Length - 1);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Seguro que quieres salir?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            lblDatos.Visible = true;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
