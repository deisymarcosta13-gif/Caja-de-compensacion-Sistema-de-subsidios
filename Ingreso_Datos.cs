using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caja_de_Compensacion
{
    public partial class Ingreso_Datos : Form
    {


        public Ingreso_Datos()
        {
            InitializeComponent();
            txtValorSubsidio.ReadOnly = true;
            txtValorSubsidio.TabStop = false;


        }
        //creo mis estructuras, pila, cola y lista
        List<Estructura_Afiliados> listaAfiliados = new List<Estructura_Afiliados>();
        Queue<Estructura_Afiliados> colaAfiliados = new Queue<Estructura_Afiliados>();
        Stack<Estructura_Afiliados> pilaAfiliados = new Stack<Estructura_Afiliados>();

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void cmbTipoIdentificacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbTipoIdentificacion.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void cmbEstrato_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbEstrato.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void cmbEstructura_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbEstructura.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)//borro la informacion que el usuario a puesto dentro de los campos
        {
            txtnombre.Clear();
            txtIdentificacio.Clear();
            txtSalario.Clear();
            txtValorSubsidio.Clear();
            cmbTipoIdentificacion.SelectedIndex = -1;
            cmbEstructura.SelectedIndex = -1;
            cmbEstrato.SelectedIndex = -1;
            optSi.Checked = false;
            optNo.Checked = false;

        }

        private bool ValidarCampos()//valido que todos los campos esten llenos y cumplan con las condiciones
        {
            if (cmbTipoIdentificacion.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un tipo de identificación.");
                cmbTipoIdentificacion.Focus();
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtnombre.Text, @"^[a-zA-Z\s]+$"))
            {
                MessageBox.Show("El nombre solo debe contener letras.");
                txtnombre.Focus();
                return false;
            }
            if (cmbEstrato.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione el estrato al que pertenece.");
                cmbEstrato.Focus();
                return false;
            }
            if (cmbEstructura.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un tipo de estructura");
                cmbEstructura.Focus();
                return false;
            }
            if (!long.TryParse(txtIdentificacio.Text, out _))
            {
                MessageBox.Show("La identificacion solo debe contener numeros");
                txtIdentificacio.Focus();
                return false;

            }
            if (!decimal.TryParse(txtSalario.Text, out decimal salario) || salario <= 0)
            {
                MessageBox.Show("Ingrese un salario válido (mayor a 0).", "Validación");
                txtSalario.Focus();
                return false;
            }
            if (!optSi.Checked && !optNo.Checked)
            {
                MessageBox.Show("Seleccione si está afiliado al SISBEN.");
                return false;
            }

            return true;
        }

        private void btnRegistrar_Click(object sender, EventArgs e) //Creo un nuevo usuario y lo guardo en datagrive de acuerdo con la estructura elegida por el usuario
        {
            if (ValidarCampos())
            {
                var afiliado = CrearAfiliado();

                string estructuraSeleccionada = cmbEstructura.SelectedItem.ToString();

                if (estructuraSeleccionada == "Lista")
                {
                    listaAfiliados.Add(afiliado);
                    dataGridView3.DataSource = null;
                    dataGridView3.DataSource = listaAfiliados;
             
                }
                else if (estructuraSeleccionada == "Cola")
                {
                    colaAfiliados.Enqueue(afiliado);
                    dataGridView2.DataSource = null;
                    dataGridView2.DataSource = colaAfiliados.ToList();
                }
                else if (estructuraSeleccionada == "Pila")
                {
                    pilaAfiliados.Push(afiliado);
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = pilaAfiliados.ToList();
                }

                MessageBox.Show("Afiliado registrado correctamente.");
                limpiarDatos();

            }


        }

        private void txtValorSubsidio_TextChanged(object sender, EventArgs e)
        {
        }



        private void cmbEstrato_SelectedIndexChanged_1(object sender, EventArgs e)
        {

            AsignarValor();
            CalcularSubsidioAfiliado();
        }

        private void txtSalario_TextChanged(object sender, EventArgs e)
        {
            CalcularSubsidioAfiliado();
            AsignarValor();
        }


        private void optSi_CheckedChanged(object sender, EventArgs e)
        {
            AsignarValor();
            CalcularSubsidioAfiliado();
        }

        private void optNo_CheckedChanged(object sender, EventArgs e)
        {
            AsignarValor();
            CalcularSubsidioAfiliado();
        }

        public void CalcularSubsidioAfiliado()//calculo el subsidio teniendo en cuenta el estrato y si esta afiliado al sisben
        {

            if (!decimal.TryParse(txtSalario.Text, out decimal salario))
            {
                txtValorSubsidio.Text = "0";
                return;
            }

            if (cmbEstrato.SelectedIndex == -1)
            {
                txtValorSubsidio.Text = "0";
                return;
            }

            string estrato = cmbEstrato.SelectedItem.ToString();
            decimal valorSubsidio = 0;

            bool afiliadoSISBEN = optSi.Checked;
            bool noAfiliado = optNo.Checked;

            if (afiliadoSISBEN)
            {
                switch (estrato)
                {
                    case "1": valorSubsidio = 450000; break;
                    case "2": valorSubsidio = 350000; break;
                    case "3": valorSubsidio = 250000; break;
                    case "4": valorSubsidio = 150000; break;
                    case "5":
                    case "6": valorSubsidio = 0; break;
                    default: valorSubsidio = 0; break;
                }
                if (salario < 500000)
                {
                    valorSubsidio += 50000;
                }
            }
            else if (noAfiliado)
            {
                switch (estrato)
                {
                    case "1": valorSubsidio = 300000; break;
                    case "2": valorSubsidio = 200000; break;
                    case "3": valorSubsidio = 100000; break;
                    case "4": valorSubsidio = 50000; break;
                    case "5":
                    case "6": valorSubsidio = 0; break;
                    default: valorSubsidio = 0; break;
                }
                if (salario < 1000000)
                {
                    valorSubsidio += 150000;
                }
            }

            // 🛠️ Aquí se asigna correctamente el subsidio al TextBox
            txtValorSubsidio.Text = valorSubsidio.ToString("N0"); // Formato de número con separador de miles
        }


        private void txtSalario_TextChanged_1(object sender, EventArgs e)
        {
            CalcularSubsidioAfiliado();
        }

        private void cmbEstrato_SelectedIndexChanged_2(object sender, EventArgs e)
        {
            CalcularSubsidioAfiliado();
        }

        private void optSi_CheckedChanged_1(object sender, EventArgs e)
        {
            CalcularSubsidioAfiliado();
        }
        public void AsignarValor()
        {
            string estrato = cmbEstrato.SelectedItem?.ToString() ?? "0";


        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnReporte_Click(object sender, EventArgs e)//La suma de los valores de los subsidios de los registros que se encuentran actualmente en el DataGridView de la pila.
        {
            decimal promedio = listaAfiliados.Average(a => a.Salario);
            lblreporteDatos.Text = $"Promedio de salarios: {promedio:C0}";
            lblreporteDatos.Visible = true;
        }
        public void limpiarDatos() //vacio los campos
        {
            txtnombre.Text = "";
            txtIdentificacio.Text = "";
            txtSalario.Text = "";
            txtValorSubsidio.Text = "";
            cmbTipoIdentificacion.SelectedIndex = -1;
            cmbEstrato.SelectedIndex = -1;
            cmbEstructura.SelectedIndex = -1;
            optSi.Checked = false;
            optNo.Checked = false;
            txtIdentificacio.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Seguro que quieres salir?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
        }
        private Estructura_Afiliados CrearAfiliado()//creo el metodo para crear un nuevo afiliado
        {
            return new Estructura_Afiliados
            {
                TipoIdentificacion = cmbTipoIdentificacion.SelectedItem.ToString(),
                NumeroIdentificacion = txtIdentificacio.Text,
                Nombre = txtnombre.Text,
                Estrato = int.Parse(cmbEstrato.SelectedItem.ToString()),
                AfiliadoSisben = optSi.Checked,
                Salario = decimal.Parse(txtSalario.Text),
                FechaAfiliacion = dtpFechaAfiliacion.Value,
                ValorSubsidio = decimal.Parse(txtValorSubsidio.Text, System.Globalization.NumberStyles.AllowThousands),
                tipoEstructura = cmbEstructura.SelectedItem.ToString()
            };
        }



        private void btnReporteLista_Click(object sender, EventArgs e)//El promedio de los salarios de los registros que se encuentran actualmente en el DataGridView de la lista.
        {
            decimal promedio = listaAfiliados.Average(a => a.Salario);
            lblreporteDatos.Text = $"Promedio de salarios: {promedio:C0}";
            lblreporteDatos.Visible = true;
        }

        private void btnReporteCola_Click(object sender, EventArgs e)//La cantidad de registros que se encuentran actualmente en el DataGridView de la cola.
        {
            int cantidad = colaAfiliados.Count;
            lblreporteDatos.Text = $"Cantidad de registros: {cantidad}";
            lblreporteDatos.Visible = true;
        }

        private void btnEliminarPila_Click(object sender, EventArgs e)//desapila
        {
            if (pilaAfiliados.Count > 0)
            {
                var confirm = MessageBox.Show("¿Deseas eliminar el último afiliado?", "Confirmar", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    pilaAfiliados.Pop();
                    dataGridView1.DataSource = null;
                    dataGridView1.DataSource = pilaAfiliados.ToList();
                }
            }
            else
            {
                MessageBox.Show("No hay registros en la pila.");
            }
        }

        private void btnEliminarCola_Click(object sender, EventArgs e)//desencola
        {
            if (colaAfiliados.Count > 0)
            {
                var confirm = MessageBox.Show("¿Deseas eliminar el primer afiliado?", "Confirmar", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    colaAfiliados.Dequeue();
                    dataGridView2.DataSource = null;
                    dataGridView2.DataSource = colaAfiliados.ToList();
                }
            }
            else
            {
                MessageBox.Show("No hay registros en la cola.");
            }
        }

        private void btnEliminarLista_Click(object sender, EventArgs e)//(eliminar el usuario buscado ingresando el numero de identificacion el el campo de no.identifiacion
        {
            string idEliminar = txtIdentificacio.Text;

            var afiliadoEliminar = listaAfiliados.FirstOrDefault(a => a.NumeroIdentificacion == idEliminar);

            if (afiliadoEliminar != null)
            {
                var confirm = MessageBox.Show("¿Deseas eliminar el afiliado con ID " + idEliminar + "?", "Confirmar", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    listaAfiliados.Remove(afiliadoEliminar);
                    dataGridView3.DataSource = null;
                    dataGridView3.DataSource = listaAfiliados;
                }
            }
            else
            {
                MessageBox.Show("No se encontró ningún afiliado con esa identificación.");
            }
        }
    }
}
