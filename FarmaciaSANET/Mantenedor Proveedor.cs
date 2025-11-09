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
    public partial class Mantenedor_Proveedor : Form
    {
        private string placeholderText = "Escriba RUC o Razón Social...";
        private int idProveedorSeleccionado;
        private bool estadoProveedor;
        public Mantenedor_Proveedor()
        {
            InitializeComponent();
            listarProveedores();

            // --- Configuración placeholder ---
            txtBuscar.Text = placeholderText;
            txtBuscar.ForeColor = Color.Gray;
            txtBuscar.Enter += TxtBuscar_Enter;
            txtBuscar.Leave += TxtBuscar_Leave;
            txtBuscar.TextChanged += TxtBuscar_TextChanged;

            // --- Configuración del DataGridView ---
            dgvProveedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProveedores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProveedores.MultiSelect = false;
        }
        // Listar todos los proveedores
        private void listarProveedores()
        {
            dgvProveedores.DataSource = logProveedor.Instancia.ListarProveedores();
        }
        // Placeholder Enter/Leave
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

        // Buscar mientras se escribe
        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (txtBuscar.Text == placeholderText) return;

            string filtro = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(filtro))
            {
                listarProveedores();
            }
            else
            {
                dgvProveedores.DataSource = logProveedor.Instancia.BuscarProveedor(filtro);
            }
        }
        // Limpiar campos
        private void LimpiarCampos()
        {
            txtRazonSocial.Clear();
            txtRUC.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtCiudad.Clear();
            dtPickerFecha.Value = DateTime.Now;
            idProveedorSeleccionado = 0;
        }
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            txtRazonSocial.Focus();
            grupBoxDatos.Enabled = true;
            btnModificar.Enabled = false;
        }
        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            try
            {
                entProveedor p = new entProveedor()
                {
                    RazonSocial = txtRazonSocial.Text.Trim(),
                    RUC = txtRUC.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Ciudad = txtCiudad.Text.Trim(),
                    FechaRegistro = DateTime.Now,
                    Estado = true
                };

                logProveedor.Instancia.InsertarProveedor(p);
                MessageBox.Show("Proveedor agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                listarProveedores();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idProveedorSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un proveedor para modificar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                entProveedor p = new entProveedor()
                {
                    IdProveedor = idProveedorSeleccionado,
                    RazonSocial = txtRazonSocial.Text.Trim(),
                    RUC = txtRUC.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Ciudad = txtCiudad.Text.Trim(),
                    FechaRegistro = dtPickerFecha.Value,
                    Estado = true
                };

                logProveedor.Instancia.EditarProveedor(p);
                MessageBox.Show("Proveedor modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                listarProveedores();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void btnDeshabilitar_Click(object sender, EventArgs e)
        {
            if (idProveedorSeleccionado <= 0)
            {
                MessageBox.Show("Seleccione un proveedor para deshabilitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                entProveedor p = new entProveedor()
                {
                    IdProveedor = idProveedorSeleccionado,
                    Estado = false
                };

                logProveedor.Instancia.DeshabilitarProveedor(p);
                MessageBox.Show("Proveedor deshabilitado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                listarProveedores();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void dgvProveedores_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvProveedores.Rows[e.RowIndex];
            idProveedorSeleccionado = Convert.ToInt32(fila.Cells["IdProveedor"].Value);
            estadoProveedor = Convert.ToBoolean(fila.Cells["Estado"].Value);

            txtRazonSocial.Text = fila.Cells["RazonSocial"].Value.ToString();
            txtRUC.Text = fila.Cells["RUC"].Value.ToString();
            txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
            txtCiudad.Text = fila.Cells["Ciudad"].Value.ToString();
            dtPickerFecha.Value = Convert.ToDateTime(fila.Cells["FechaRegistro"].Value);
        }
        private void btnEditar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            grupBoxDatos.Enabled = true;
            btnModificar.Enabled = true;
            btnAgregar.Enabled = false;
        }
    }
}
