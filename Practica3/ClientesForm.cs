using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Practica3
{
    public partial class ClientesForm : Form
    {
        private int _clienteIdActual = -1;

        public ClientesForm()
        {
            InitializeComponent();
        }

        private void ClientesForm_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            var dt = BaseDatos.EjecutarConsulta("SELECT ClienteID, NombreCompleto, CorreoElectronico, Telefono, Direccion FROM Clientes");
            dgvClientes.DataSource = dt;
            dgvClientes.Columns["ClienteID"].ReadOnly = true;
        }

        private void dgvClientes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count <= 0) return;
            var row = dgvClientes.SelectedRows[0];
            _clienteIdActual = Convert.ToInt32(row.Cells["ClienteID"].Value);
            txtNombre.Text = row.Cells["NombreCompleto"].Value?.ToString() ?? "";
            txtCorreo.Text = row.Cells["CorreoElectronico"].Value?.ToString() ?? "";
            txtTelefono.Text = row.Cells["Telefono"].Value?.ToString() ?? "";
            txtDireccion.Text = row.Cells["Direccion"].Value?.ToString() ?? "";
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            _clienteIdActual = -1;
            txtNombre.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre completo es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_clienteIdActual < 0)
                {
                    BaseDatos.EjecutarComando(
                        "INSERT INTO Clientes (NombreCompleto, CorreoElectronico, Telefono, Direccion) VALUES (@n, @c, @t, @d)",
                        new SqlParameter("@n", txtNombre.Text.Trim()),
                        new SqlParameter("@c", string.IsNullOrWhiteSpace(txtCorreo.Text) ? (object)DBNull.Value : txtCorreo.Text.Trim()),
                        new SqlParameter("@t", string.IsNullOrWhiteSpace(txtTelefono.Text) ? (object)DBNull.Value : txtTelefono.Text.Trim()),
                        new SqlParameter("@d", string.IsNullOrWhiteSpace(txtDireccion.Text) ? (object)DBNull.Value : txtDireccion.Text.Trim()));
                    MessageBox.Show("Cliente insertado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    BaseDatos.EjecutarComando(
                        "UPDATE Clientes SET NombreCompleto=@n, CorreoElectronico=@c, Telefono=@t, Direccion=@d WHERE ClienteID=@id",
                        new SqlParameter("@n", txtNombre.Text.Trim()),
                        new SqlParameter("@c", string.IsNullOrWhiteSpace(txtCorreo.Text) ? (object)DBNull.Value : txtCorreo.Text.Trim()),
                        new SqlParameter("@t", string.IsNullOrWhiteSpace(txtTelefono.Text) ? (object)DBNull.Value : txtTelefono.Text.Trim()),
                        new SqlParameter("@d", string.IsNullOrWhiteSpace(txtDireccion.Text) ? (object)DBNull.Value : txtDireccion.Text.Trim()),
                        new SqlParameter("@id", _clienteIdActual));
                    MessageBox.Show("Cliente actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (_clienteIdActual < 0)
            {
                MessageBox.Show("Seleccione un cliente para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("¿Está seguro de eliminar este cliente?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                BaseDatos.EjecutarComando("DELETE FROM Clientes WHERE ClienteID=@id", new SqlParameter("@id", _clienteIdActual));
                MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnNuevo_Click(sender, e);
                CargarDatos();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("No se puede eliminar este cliente porque tiene registros relacionados (facturas, etc.).\n\nElimine primero los datos vinculados.", "Registro en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
