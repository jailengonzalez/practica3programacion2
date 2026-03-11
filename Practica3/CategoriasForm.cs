using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Practica3
{
    public partial class CategoriasForm : Form
    {
        private int _categoriaIdActual = -1;

        public CategoriasForm()
        {
            InitializeComponent();
        }

        private void CategoriasForm_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            var dt = BaseDatos.EjecutarConsulta("SELECT CategoriaID, NombreCategoria FROM Categorias");
            dgvCategorias.DataSource = dt;
            dgvCategorias.Columns["CategoriaID"].ReadOnly = true;
        }

        private void dgvCategorias_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCategorias.SelectedRows.Count <= 0) return;
            var row = dgvCategorias.SelectedRows[0];
            _categoriaIdActual = Convert.ToInt32(row.Cells["CategoriaID"].Value);
            txtNombre.Text = row.Cells["NombreCategoria"].Value?.ToString() ?? "";
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            _categoriaIdActual = -1;
            txtNombre.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre de categoría es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_categoriaIdActual < 0)
                {
                    BaseDatos.EjecutarComando(
                        "INSERT INTO Categorias (NombreCategoria) VALUES (@n)",
                        new SqlParameter("@n", txtNombre.Text.Trim()));
                    MessageBox.Show("Categoría insertada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    BaseDatos.EjecutarComando(
                        "UPDATE Categorias SET NombreCategoria=@n WHERE CategoriaID=@id",
                        new SqlParameter("@n", txtNombre.Text.Trim()),
                        new SqlParameter("@id", _categoriaIdActual));
                    MessageBox.Show("Categoría actualizada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (_categoriaIdActual < 0)
            {
                MessageBox.Show("Seleccione una categoría para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("¿Está seguro de eliminar esta categoría?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            try
            {
                BaseDatos.EjecutarComando("DELETE FROM Categorias WHERE CategoriaID=@id", new SqlParameter("@id", _categoriaIdActual));
                MessageBox.Show("Categoría eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnNuevo_Click(sender, e);
                CargarDatos();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("No se puede eliminar esta categoría porque tiene productos asociados.\n\nAsigne otra categoría a esos productos o elimínelos primero.", "Registro en uso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
