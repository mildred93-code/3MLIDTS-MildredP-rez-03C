using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_MildredPérez_03
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        //Métodos auxiliares
        private float CelciusToFahrenheit(float c) => (c * 9f / 5f) + 32;
        private float CelciusToKelvin(float c) => c + 273.15f;
        private float FahrenheitToCelcius(float f) => (f - 32) * 5f / 9f;
        private float KelvinToCelcius(float k) => k - 273.15f;

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Presionó el botón de LIMPIAR");
            txtCelcius.Clear();
            txtFah.Clear();
            txtKelvin.Clear();
            txtCelcius.Focus();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int camposLlenos = 0;
            if (!string.IsNullOrWhiteSpace(txtCelcius.Text)) camposLlenos++;
            if (!string.IsNullOrWhiteSpace(txtFah.Text)) camposLlenos++;
            if (!string.IsNullOrWhiteSpace(txtKelvin.Text)) camposLlenos++;

            if (camposLlenos == 0)
            {
                MessageBox.Show("Por favor, ingrese un valor en uno de los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (camposLlenos > 1)
            {
                MessageBox.Show("Por favor, llene solo UN campo a la vez.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtCelcius.Text))
            {
                if (float.TryParse(txtCelcius.Text, out float ce))
                {
                    txtFah.Text = CelciusToFahrenheit(ce).ToString("0.00");
                    txtKelvin.Text = CelciusToKelvin(ce).ToString("0.00");
                }
                else
                    MessageBox.Show("Ingrese un número válido en Celcius.");
            }
            else if (!string.IsNullOrWhiteSpace(txtFah.Text))
            {
                if (float.TryParse(txtFah.Text, out float fah))
                {
                    float ce = FahrenheitToCelcius(fah);
                    txtCelcius.Text = ce.ToString("0.00");
                    txtKelvin.Text = CelciusToKelvin(ce).ToString("0.00");
                }
                else
                    MessageBox.Show("Ingrese un número válido en Fahrenheit.");
            }
            else if (!string.IsNullOrWhiteSpace(txtKelvin.Text))
            {
                if (float.TryParse(txtKelvin.Text, out float ke))
                {
                    float ce = KelvinToCelcius(ke);
                    txtCelcius.Text = ce.ToString("0.00");
                    txtFah.Text = CelciusToFahrenheit(ce).ToString("0.00");
                }
                else
                    MessageBox.Show("Ingrese un número válido en Kelvin.");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
