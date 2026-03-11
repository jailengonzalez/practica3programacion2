using System;
using System.Windows.Forms;

namespace Practica3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            using (var frm = new ClientesForm())
                frm.ShowDialog();
        }

        private void btnCategorias_Click(object sender, EventArgs e)
        {
            using (var frm = new CategoriasForm())
                frm.ShowDialog();
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            using (var frm = new ProveedoresForm())
                frm.ShowDialog();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            using (var frm = new ProductosForm())
                frm.ShowDialog();
        }
    }
}
