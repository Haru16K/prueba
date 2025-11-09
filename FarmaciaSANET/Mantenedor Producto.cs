using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FarmaciaSANET
{
    public partial class Mantenedor_Producto : Form
    {
        public Mantenedor_Producto()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            bool esMedicamento = rbtnMedicamento.Checked;

            txtPrincipioActivo.Enabled = esMedicamento;
            txtConcentracion.Enabled = esMedicamento;
            txtFormaFarmaceutica.Enabled = esMedicamento;
            txtRegistroSanitario.Enabled = esMedicamento;
            dtpFechaVencimiento.Enabled = esMedicamento;
            txtLote.Enabled = esMedicamento;
        }
    }
}
