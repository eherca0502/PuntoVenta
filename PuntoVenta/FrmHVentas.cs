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
    public partial class FrmHVentas : Form
    {

        public FrmHVentas()
        {
            InitializeComponent();
            CargarVentas();
            EstilizarGrid();
        }
        private void EstilizarGrid()
        {
            dgvVentas.EnableHeadersVisualStyles = false;
            dgvVentas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(0, 173, 181);
            dgvVentas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvVentas.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);

            dgvVentas.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10);
            dgvVentas.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(57, 62, 70);
            dgvVentas.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
        }
        private void CargarVentas()
        {
            using (SqlConnection con = Conexion.GetConexion())
            {
                string query = "SELECT id, fecha, total, forma_pago FROM ventas ORDER BY Fecha DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvVentas.DataSource = dt;
                CalcularTotal(dt);
            }
        }
        private void CalcularTotal(DataTable dt)
        {
            decimal total = 0;
            foreach (DataRow row in dt.Rows)
            {
                total += Convert.ToDecimal(row["Total"]);
            }
            lblTotal.Text = "Total vendido:" + total.ToString("C2");
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Conexion.GetConexion())
            {
                string query = "SELECT  fecha, total, forma_pago FROM ventas WHERE CAST(Fecha AS DATE) = @fecha";

                if (cmbFormaPago.Text != "Todos")
                    query += " AND forma_pago = @formaPago";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@fecha", dtpFecha.Value.Date);

                if (cmbFormaPago.Text != "Todos")
                    cmd.Parameters.AddWithValue("@formaPago", cmbFormaPago.Text);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvVentas.DataSource = dt;
                CalcularTotal(dt);
            }
        }
    }
}

