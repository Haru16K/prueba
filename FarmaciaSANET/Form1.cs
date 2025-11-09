using CapaDatos;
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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Conexion.Instancia.ProbarConexion(); // prueba la conexión
        }
        private void AbrirFormularioEnPanel(Form formularioHijo)
        {
            // Limpia el contenido anterior
            if (this.panelContenedor.Controls.Count > 0)
                this.panelContenedor.Controls.RemoveAt(0);

            // Configura el formulario hijo
            formularioHijo.TopLevel = false;
            formularioHijo.Dock = DockStyle.Fill;
            this.panelContenedor.Controls.Add(formularioHijo);
            this.panelContenedor.Tag = formularioHijo;
            formularioHijo.Show();
        }

        private void AbrirFormularioEmergente(Form formularioHijo)
        {
            formularioHijo.StartPosition = FormStartPosition.CenterParent;  
            formularioHijo.ShowDialog(this);                                
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new Clientes());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AbrirFormularioEnPanel(new Mantenedor_Proveedor());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AbrirFormularioEmergente(new Mantenedor_Producto());
        }
    }
}
