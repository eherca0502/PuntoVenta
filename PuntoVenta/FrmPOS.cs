using Microsoft.Data.SqlClient;
using PuntoVenta.Clases;
using PuntoVenta.Datos;
using PuntoVenta.Servicios;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;


namespace PuntoVenta
{
    public partial class FrmPOS : Form
    {
        string nombreEmpleado;
        decimal total = 0;
        string formaPago = "Efectivo";
        public FrmPOS(string nombre)
        {
            InitializeComponent();
            nombreEmpleado = nombre;
            lblEmpleado.Text = "Atiende: " + nombreEmpleado;
            lblTotal.Text = "$0.00";
            this.KeyPreview = true;
            this.KeyDown += FrmPOS_KeyDown;
            dgvVenta.AllowUserToAddRows = false;

        }

        private void txtEntradaRapida_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AgregarProducto();
                txtEntradaRapida.Clear();
                e.SuppressKeyPress = true;
            }
        }
        void AgregarProducto()
        {
            string entrada = txtEntradaRapida.Text.Trim();
            if (entrada == "") return;

            int cantidad = 1;
            string productoBuscado;

            string[] partes = entrada.Split(' ');

            if (int.TryParse(partes[0], out int cant))
            {
                cantidad = cant;
                productoBuscado = string.Join(" ", partes.Skip(1));
            }
            else
            {
                productoBuscado = entrada;
            }

            using (SqlConnection con = Conexion.GetConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT TOP 1 id, nombre, precio, stock FROM productos " +
                    "WHERE activo=1 AND (codigo=@p OR nombre LIKE '%' + @p + '%')", con);

                cmd.Parameters.AddWithValue("@p", productoBuscado);

                SqlDataReader dr = cmd.ExecuteReader();

                if (!dr.Read())
                {
                    MessageBox.Show("Producto no encontrado");
                    return;
                }

                int productoId = Convert.ToInt32(dr["id"]);
                string nombre = dr["nombre"].ToString();
                decimal precio = Convert.ToDecimal(dr["precio"]);
                int stock = Convert.ToInt32(dr["stock"]);

                if (cantidad > stock)
                {
                    MessageBox.Show("Stock insuficiente");
                    return;
                }


                foreach (DataGridViewRow row in dgvVenta.Rows)
                {
                    if (row.Cells["Producto"].Value.ToString() == nombre)
                    {
                        int cantActual = Convert.ToInt32(row.Cells["Cantidad"].Value);
                        int nuevaCantidad = cantActual + cantidad;

                        if (nuevaCantidad > stock)
                        {
                            MessageBox.Show("Stock insuficiente");
                            return;
                        }

                        row.Cells["Cantidad"].Value = nuevaCantidad;
                        row.Cells["Subtotal"].Value = nuevaCantidad * precio;
                        CalcularTotal();
                        return;
                    }
                }


                dgvVenta.Rows.Add(nombre, precio, cantidad, precio * cantidad);
                CalcularTotal();
            }
        }
        void CalcularTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvVenta.Rows)
            {
                total += Convert.ToDecimal(row.Cells["Subtotal"].Value);
            }

            lblTotal.Text = "$" + total.ToString("0.00");
        }



        private void FrmPOS_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F4)
            {
                EliminarProductoSeleccionado();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.F8)
            {
                btnCobrar.PerformClick();
                e.Handled = true;
            }
        }
        private void EliminarProductoSeleccionado()
        {
            if (dgvVenta.SelectedRows.Count == 0)
                return;

            DataGridViewRow fila = dgvVenta.SelectedRows[0];

            if (fila.IsNewRow) return;

            if (fila.Cells.Count < 5) return;

            decimal subtotal = Convert.ToDecimal(fila.Cells[4].Value);

            total -= subtotal;
            if (total < 0) total = 0;

            lblTotal.Text = total.ToString("C");

            dgvVenta.Rows.Remove(fila);
        }



        private void FrmPOS_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult r = MessageBox.Show(
                "¿Cerrar sesión y salir del punto de venta?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (r == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }


            FrmLogin login = new FrmLogin();
            login.Show();


            this.Hide();
        }


        private void dgvVenta_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dgvVenta.Rows[e.RowIndex];

            decimal subtotal = Convert.ToDecimal(fila.Cells["Subtotal"].Value);

            total -= subtotal;
            if (total < 0) total = 0;

            lblTotal.Text = total.ToString("C");

            dgvVenta.Rows.RemoveAt(e.RowIndex);
            RecalcularTotal();
        }
        private void RecalcularTotal()
        {
            decimal nuevoTotal = 0;

            foreach (DataGridViewRow row in dgvVenta.Rows)
            {
                if (row.Cells["Subtotal"].Value != null)
                    nuevoTotal += Convert.ToDecimal(row.Cells["Subtotal"].Value);
            }

            total = nuevoTotal;
            lblTotal.Text = total.ToString("C");
        }

        private void btnCobrar_Click(object sender, EventArgs e)
        {

            if (dgvVenta.Rows.Count == 0)
            {
                MessageBox.Show("No hay productos en la venta");
                return;
            }

            decimal totalVenta = dgvVenta.Rows
                .Cast<DataGridViewRow>()
                .Sum(r => Convert.ToDecimal(r.Cells["Subtotal"].Value));

            decimal efectivo = 0;
            decimal cambio = 0;
            bool ventaConfirmada = false;

            if (formaPago == "Efectivo")
            {
                FrmCobro frm= new FrmCobro(totalVenta);
                frm.ShowDialog();

                if(!frm.VentaConfirmada)
                    return;
                efectivo=frm.Efectivo;
                cambio=frm.Cambio;
                ventaConfirmada = true;
            }
            else
            {
                DialogResult r=MessageBox.Show("Confirmar pago con TARJETA por " + totalVenta.ToString("C"), "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(r == DialogResult.No)
                    return;
                efectivo = totalVenta; 
                cambio = 0;
                ventaConfirmada = true;

            }
            if(!ventaConfirmada)
                return;

            List<DetalleVenta>detalles= new List<DetalleVenta>();
            foreach (DataGridViewRow row in dgvVenta.Rows)
            {
                detalles.Add(new DetalleVenta
                {
                    Producto = row.Cells["Producto"].Value.ToString(),
                    Cantidad = Convert.ToInt32(row.Cells["Cantidad"].Value),
                    Precio = Convert.ToDecimal(row.Cells["Precio"].Value)
                });
            }
            VentaService.Cobrar(detalles, formaPago);
            try
            {
                TicketService.GenerarTicket( detalles, totalVenta, efectivo, cambio, formaPago);
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error al generar ticket: " + ex.Message);
            }
            try
            {
                PrintService.ImprimirTicket(detalles, totalVenta, efectivo, cambio, formaPago);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al imprimir ticket: " + ex.Message);
            }
            MessageBox.Show("Venta realizada correctamente","Exito");
            dgvVenta.Rows.Clear();
            CalcularTotal();
        }

        private void btnEfectivo_Click(object sender, EventArgs e)
        {
            formaPago = "Efectivo";
            btnEfectivo.BackColor = Color.FromArgb(76, 175, 80);
            btnEfectivo.ForeColor = Color.White;

            btnTarjeta.BackColor = Color.LightGray;
            btnTarjeta.ForeColor = Color.Black;
        }

        private void btnTarjeta_Click(object sender, EventArgs e)
        {
            formaPago=("Tarjeta");
            btnTarjeta.BackColor = Color.FromArgb(33, 150, 243);
            btnTarjeta.ForeColor = Color.White;

            btnEfectivo.BackColor = Color.LightGray;
            btnEfectivo.ForeColor = Color.Black;
        }
    }
}


