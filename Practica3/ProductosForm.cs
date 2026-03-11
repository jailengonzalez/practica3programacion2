using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Practica3
{
    public partial class ProductosForm : Form
    {
        private int _productoIdActual = -1;

        public ProductosForm()
        {
            InitializeComponent();
        }

        private void ProductosForm_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            CargarDatos();
        }

        private void CargarCategorias()
        {
            var dt = BaseDatos.EjecutarConsulta("SELECT CategoriaID, NombreCategoria FROM Categorias");
            cmbCategoria.DataSource = dt;
            cmbCategoria.DisplayMember = "NombreCategoria";
            cmbCategoria.ValueMember = "CategoriaID";
        }

        private void CargarDatos()
        {
            var dt = BaseDatos.EjecutarConsulta(
                @"SELECT p.ProductoID, p.NombreProducto, p.Descripcion, p.Precio, p.Stock, p.CategoriaID, c.NombreCategoria
                  FROM Productos p
                  LEFT JOIN Categorias c ON p.CategoriaID = c.CategoriaID");
            dgvProductos.DataSource = dt;
            if (dgvProductos.Columns.Contains("ProductoID"))
                dgvProductos.Columns["ProductoID"].ReadOnly = true;
        }

        private void dgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProductos.SelectedRows.Count <= 0) return;
            var row = dgvProductos.SelectedRows[0];
            _productoIdActual = Convert.ToInt32(row.Cells["ProductoID"].Value);
            txtNombre.Text = row.Cells["NombreProducto"].Value?.ToString() ?? "";
            txtDescripcion.Text = row.Cells["Descripcion"].Value?.ToString() ?? "";
            txtPrecio.Text = row.Cells["Precio"].Value?.ToString() ?? "";
            txtStock.Text = row.Cells["Stock"].Value?.ToString() ?? "0";
            var catId = row.Cells["CategoriaID"].Value;
            if (catId != null && catId != DBNull.Value && cmbCategoria.Items.Count > 0)
            {
                try { cmbCategoria.SelectedValue = catId; }
                catch { /* valor no encontrado en combo */ }
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            _productoIdActual = -1;
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecio.Clear();
            txtStock.Text = "0";
            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;
            else
                cmbCategoria.SelectedIndex = -1;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del producto es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio < 0)
            {
                MessageBox.Show("Ingrese un precio válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Ingrese un stock válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            object categoriaId = DBNull.Value;
            if (cmbCategoria.SelectedValue != null && cmbCategoria.SelectedValue != DBNull.Value)
                categoriaId = cmbCategoria.SelectedValue;

            try
            {
                if (_productoIdActual < 0)
                {
                    BaseDatos.EjecutarComando(
                        "INSERT INTO Productos (NombreProducto, Descripcion, Precio, Stock, CategoriaID) VALUES (@n, @d, @p, @s, @c)",
                        new SqlParameter("@n", txtNombre.Text.Trim()),
                        new SqlParameter("@d", string.IsNullOrWhiteSpace(txtDescripcion.Text) ? (object)DBNull.Value : txtDescripcion.Text.Trim()),
                        new SqlParameter("@p", precio),
                        new SqlParameter("@s", stock),
                        new SqlParameter("@c", categoriaId));
                    MessageBox.Show("Producto insertado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    BaseDatos.EjecutarComando(
                        "UPDATE Productos SET NombreProducto=@n, Descripcion=@d, Precio=@p, Stock=@s, CategoriaID=@c WHERE ProductoID=@id",
                        new SqlParameter("@n", txtNombre.Text.Trim()),
                        new SqlParameter("@d", string.IsNullOrWhiteSpace(txtDescripcion.Text) ? (object)DBNull.Value : txtDescripcion.Text.Trim()),
                        new SqlParameter("@p", precio),
                        new SqlParameter("@s", stock),
                        new SqlParameter("@c", categoriaId),
                        new SqlParameter("@id", _productoIdActual));
                    MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                CargarDatos();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("No se puede guardar: verifique que la categoría sea válida o que no existan datos relacionados que lo impidan.", "Restricción", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (_productoIdActual < 0)
            {
                MessageBox.Show("Seleccione un producto para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("¿Está seguro de eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                BaseDatos.EjecutarComando("DELETE FROM Productos WHERE ProductoID=@id", new SqlParameter("@id", _productoIdActual));
                MessageBox.Show("Producto eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnNuevo_Click(sender, e);
                CargarDatos();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("No se puede eliminar este producto porque está en facturas o compras.\n\nElimine primero los registros que lo usan.", "Registro en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
