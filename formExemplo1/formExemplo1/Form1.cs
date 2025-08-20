using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace formExemplo1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btCalcular_Click(object sender, EventArgs e)
        {
            double valor1 = 0;
            double valor2 = 0;
            double total = 0;
            // vou retirar o valor do campo txtvalor1
            valor1 = Convert.ToDouble(txtValor1.Text);
            valor2 = Convert.ToDouble(txtValor2.Text);

            //processamento
            total = valor1 + valor2;

            //devolutiva para o usuario
            txtResultado.Text = total.ToString();
        }

        private void btNovo_Click(object sender, EventArgs e)
        {
            //limpa os campos
            txtValor1.Clear();txtResultado.Clear();txtValor2.Clear();
            //volta para o campo escolhidov
            txtValor1.Select();
        }
    }
}
