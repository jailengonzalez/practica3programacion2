using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Practica3
{
    public partial class ProveedoresForm : Form
    {
        private int _proveedorIdActual = -1;

        public ProveedoresForm()
        {
            InitializeComponent();
        }

        private void ProveedoresForm_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            var dt = BaseDatos.EjecutarConsulta("SELECT ProveedorID, NombreProveedor, Telefono, CorreoElectronico FROM Proveedores");
            dgvProveedores.DataSource = dt;
            dgvProveedores.Columns["ProveedorID"].ReadOnly = true;
        }

        private void dgvProveedores_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProveedores.SelectedRows.Count <= 0) return;
            var row = dgvProveedores.SelectedRows[0];
            _proveedorIdActual = Convert.ToInt32(row.Cells["ProveedorID"].Value);
            txtNombre.Text = row.Cells["NombreProveedor"].Value?.ToString() ?? "";
            txtTelefono.Text = row.Cells["Telefono"].Value?.ToString() ?? "";
            txtCorreo.Text = row.Cells["CorreoElectronico"].Value?.ToString() ?? "";
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            _proveedorIdActual = -1;
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del proveedor es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_proveedorIdActual < 0)
                {
                    BaseDatos.EjecutarComando(
                        "INSERT INTO Proveedores (NombreProveedor, Telefono, CorreoElectronico) VALUES (@n, @t, @c)",
                        new SqlParameter("@n", txtNombre.Text.Trim()),
                        new SqlParameter("@t", string.IsNullOrWhiteSpace(txtTelefono.Text) ? (object)DBNull.Value : txtTelefono.Text.Trim()),
                        new SqlParameter("@c", string.IsNullOrWhiteSpace(txtCorreo.Text) ? (object)DBNull.Value : txtCorreo.Text.Trim()));
                    MessageBox.Show("Proveedor insertado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    BaseDatos.EjecutarComando(
                        "UPDATE Proveedores SET NombreProveedor=@n, Telefono=@t, CorreoElectronico=@c WHERE ProveedorID=@id",
                        new SqlParameter("@n", txtNombre.Text.Trim()),
                        new SqlParameter("@t", string.IsNullOrWhiteSpace(txtTelefono.Text) ? (object)DBNull.Value : txtTelefono.Text.Trim()),
                        new SqlParameter("@c", string.IsNullOrWhiteSpace(txtCorreo.Text) ? (object)DBNull.Value : txtCorreo.Text.Trim()),
                        new SqlParameter("@id", _proveedorIdActual));
                    MessageBox.Show("Proveedor actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_proveedorIdActual < 0)
            {
                MessageBox.Show("Seleccione un proveedor para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("¿Está seguro de eliminar este proveedor?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                BaseDatos.EjecutarComando("DELETE FROM Proveedores WHERE ProveedorID=@id", new SqlParameter("@id", _proveedorIdActual));
                MessageBox.Show("Proveedor eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnNuevo_Click(sender, e);
                CargarDatos();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("No se puede eliminar este proveedor porque tiene registros relacionados (compras, etc.).\n\nElimine primero los datos vinculados.", "Registro en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
