using CapaEntidad;
using CapaLogica;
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
    public partial class Clientes : Form
    {
        private string placeholderText = "Escriba el DNI del cliente...";
        private int idClienteSeleccionado;
        private bool estadoCliente;
        public Clientes()
        {
            InitializeComponent();
            listarCliente();
            // Inicializar placeholder
            txtBuscar.Text = placeholderText;
            txtBuscar.ForeColor = Color.Gray;

            // Asignar eventos
            txtBuscar.Enter += TxtBuscar_Enter;
            txtBuscar.Leave += TxtBuscar_Leave;

        }
        private void Clientes_Load(object sender, EventArgs e)
        {

        }
        private void TxtBuscar_Enter(object sender, EventArgs e)
        {
            if (txtBuscar.Text == placeholderText)
            {
                txtBuscar.Text = "";
                txtBuscar.ForeColor = Color.Black;
            }
        }

        private void TxtBuscar_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                txtBuscar.Text = placeholderText;
                txtBuscar.ForeColor = Color.Gray;
            }
        }

        public void listarCliente()
        {
            dgvCliente.DataSource = logCliente.Instancia.ListarCliente();
        }
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evita errores si se hace doble clic en el encabezado
            if (e.RowIndex < 0) return;

            // Obtenemos la fila actual
            DataGridViewRow filaActual = dgvCliente.Rows[e.RowIndex];

            // Guardamos el ID del cliente y estado de forma interna
            idClienteSeleccionado = Convert.ToInt32(filaActual.Cells["idCliente"].Value);
            estadoCliente = Convert.ToBoolean(filaActual.Cells["estCliente"].Value);

            // Llenamos los campos visibles
            txtDNI.Text = filaActual.Cells["dni"].Value.ToString();
            txtNombre.Text = filaActual.Cells["nombre"].Value.ToString();
            txtDireccion.Text = filaActual.Cells["direccion"].Value.ToString();
            txtTelefono.Text = filaActual.Cells["telefono"].Value.ToString();
            dtPickerFecha.Value = Convert.ToDateTime(filaActual.Cells["fecha"].Value);
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // insertar
            try
            {
                entCliente c = new entCliente();

                // Asignamos los valores desde los TextBox
                c.dni = txtDNI.Text.Trim();
                c.nombre = txtNombre.Text.Trim();
                c.direccion = txtDireccion.Text.Trim();
                c.telefono = txtTelefono.Text.Trim();

                // Se generan automáticamente
                c.fecha = DateTime.Now;   // fecha actual del sistema
                c.estCliente = true;      // el cliente se registra como activo

                // Insertamos a través de la capa lógica
                logCliente.Instancia.InsertaCliente(c);

                MessageBox.Show("Cliente registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error... " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Limpiamos los campos y refrescamos la tabla
            LimpiarCampos();
            listarCliente();
        }
        private void LimpiarCampos()
        {
            txtDNI.Clear();
            txtNombre.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            dtPickerFecha.Value = DateTime.Now; // si tienes un DateTimePicker
            idClienteSeleccionado = 0;
        }

        private void btnDeshabilitar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCliente.CurrentRow != null)
                {
                    entCliente c = new entCliente();

                    // ✅ Toma el idCliente directamente de la fila seleccionada
                    c.idCliente = Convert.ToInt32(dgvCliente.CurrentRow.Cells["idCliente"].Value);
                    c.estCliente = false; // marcar como inactivo

                    // Llama a la capa lógica
                    logCliente.Instancia.DeshabilitarCliente(c);
                }
                else
                {
                    MessageBox.Show("Seleccione un cliente para deshabilitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex);
            }

            LimpiarCampos();
            listarCliente();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCliente.CurrentRow != null)
                {
                    entCliente c = new entCliente();

                    // Obtenemos el ID desde la fila seleccionada
                    c.idCliente = Convert.ToInt32(dgvCliente.CurrentRow.Cells["idCliente"].Value);

                    // Nuevos valores desde los TextBox
                    c.dni = txtDNI.Text.Trim();
                    c.nombre = txtNombre.Text.Trim();
                    c.direccion = txtDireccion.Text.Trim();
                    c.telefono = txtTelefono.Text.Trim();
                    c.fecha = dtPickerFecha.Value;
                    c.estCliente = true; // al modificar, sigue activo

                    // Llamada a la capa lógica
                    logCliente.Instancia.EditaCliente(c);
                }
                else
                {
                    MessageBox.Show("Seleccione un cliente para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error.." + ex.Message);
            }

            LimpiarCampos();
            listarCliente();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            grupBoxDatos.Enabled = true;
            LimpiarCampos();
            btnModificar.Enabled = false;
            txtDNI.Enabled = true;
            btnAgregar.Enabled = true;
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            grupBoxDatos.Enabled = true;
            btnAgregar.Enabled = false;
            txtDNI.Enabled = false;
            btnModificar.Enabled = true;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            // Evita buscar mientras el placeholder está activo
            if (txtBuscar.Text == placeholderText)
                return;

            string filtro = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(filtro))
            {
                listarCliente(); // Si está vacío, lista todos
            }
            else
            {
                dgvCliente.DataSource = logCliente.Instancia.BuscarCliente(filtro);
            }
        }
    }
}
