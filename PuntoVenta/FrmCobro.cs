using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace PuntoVenta
{
    public partial class FrmCobro : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal TotalVenta { get; set; }
        public bool VentaConfirmada { get; private set; }
        public decimal Efectivo { get; private set; }
        public decimal Cambio { get; private set; }

        public FrmCobro(decimal total)
        {
            InitializeComponent();
            TotalVenta = total;
            lblTotal.Text = TotalVenta.ToString("C2");
            txtEfectivo.Focus();
            this.AcceptButton = btnCobrar;
            this.CancelButton = btnCancelar;
        }

        private void txtEfectivo_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtEfectivo.Text, out decimal efectivo))
            {
                decimal cambioCalculado = efectivo - TotalVenta;

                if (cambioCalculado >= 0)
                    lblCambio.Text = cambioCalculado.ToString("C2");
                else
                    lblCambio.Text = "$0.00";
            }
            else
            {
                lblCambio.Text = "$0.00";
            }
        }

        private void btnCobrar_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtEfectivo.Text, out decimal efectivo))
            {
                MessageBox.Show("Ingresa un monto válido", "Cobro",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEfectivo.Focus();
                return;
            }

            if (efectivo < TotalVenta)
            {
                MessageBox.Show("El efectivo no es suficiente", "Cobro",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEfectivo.Focus();
                return;
            }

            Efectivo = efectivo;
            Cambio = efectivo - TotalVenta;
            VentaConfirmada = true;

            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            VentaConfirmada = false;
            this.Close();
        }
    }
}
