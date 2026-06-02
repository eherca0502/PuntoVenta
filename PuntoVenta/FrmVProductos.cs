using Microsoft.Data.SqlClient;
using PuntoVenta.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PuntoVenta
{
    public partial class FrmVProductos : Form
    {
        int idProductoSeleccionado = 0;
        public FrmVProductos()
        {
            InitializeComponent();
            CargarProductos();
        }
        private void CargarProductos()
        {
            try
            {
                using (SqlConnection cn = Conexion.GetConexion())
                {
                    cn.Open();

                    string sql = @"SELECT 
                                    id,
                                    codigo,
                                    nombre,
                                    precio,
                                    stock,
                                    activo
                                   FROM productos";

                    SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvProductos.DataSource = dt;
                    dgvProductos.Columns["id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idProductoSeleccionado =
                    Convert.ToInt32(dgvProductos.Rows[e.RowIndex].Cells["id"].Value);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un producto");
                return;
            }

            DialogResult r = MessageBox.Show(
                "¿Eliminar este producto?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (r == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection cn = Conexion.GetConexion())
                    {
                        cn.Open();

                        string sql = "DELETE FROM productos WHERE id = @id";
                        SqlCommand cmd = new SqlCommand(sql, cn);
                        cmd.Parameters.AddWithValue("@id", idProductoSeleccionado);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Producto eliminado correctamente");
                    CargarProductos();
                    idProductoSeleccionado = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un producto");
                return;
            }

            FrmProductos frm = new FrmProductos(idProductoSeleccionado);
            frm.ShowDialog();
            CargarProductos();
        }
    }
}
