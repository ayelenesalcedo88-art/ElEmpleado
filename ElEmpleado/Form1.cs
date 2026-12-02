using System;
using System.Windows.Forms;

namespace ElEmpleado
{
    public partial class Form1 : Form
    {
        private Empleado empleado;

        public Form1()
        {
            InitializeComponent();
        }

        
        private bool CrearEmpleado()
        {
            decimal salario;

            if (txtNombre.Text == "" || txtApellido.Text == "" || cmbSexo.SelectedIndex == -1)
            {
                MessageBox.Show("Llene el nombre, el apellido y escoja el sexo");
                return false;
            }

            if (dtpIngreso.Value < dtpNacimiento.Value)
            {
                MessageBox.Show("La fecha de ingreso no puede ser antes de la de nacimiento");
                return false;
            }


            if (!decimal.TryParse(txtSalario.Text, out salario))
            {
                MessageBox.Show("Escriba un salario válido");
                return false;
            }

            empleado = new Empleado(txtNombre.Text, txtApellido.Text, cmbSexo.Text,
                                    dtpNacimiento.Value, dtpIngreso.Value, salario);
            return true;
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (CrearEmpleado())
            {
                MessageBox.Show("Salario modificado");
            }
        }

        private void btnEdad_Click(object sender, EventArgs e)
        {
            if (CrearEmpleado())
            {
                txtEdad.Text = empleado.CalcularEdad().ToString();
            }
        }

        private void btnAntiguedad_Click(object sender, EventArgs e)
        {
            if (CrearEmpleado())
            {
                txtAntiguedad.Text = empleado.CalcularAntiguedad().ToString();
            }
        }

        private void btnPrestaciones_Click(object sender, EventArgs e)
        {
            if (CrearEmpleado())
            {
                txtPrestaciones.Text = empleado.CalcularPrestaciones().ToString();
            }
        }

        private void btnOpcion1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Respuesta 1");
        }

        private void btnOpcion2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Respuesta 2");
        }
    }
}

