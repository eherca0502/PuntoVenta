namespace PuntoVenta
{
    partial class FrmCCaja
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblEfectivo;
        private System.Windows.Forms.Label lblTarjeta;
        private System.Windows.Forms.Label lblTotalGeneral;

        private void InitializeComponent()
        {
            panelTop = new Panel();
            lblTitulo = new Label();
            lblEfectivo = new Label();
            lblTarjeta = new Label();
            lblTotalGeneral = new Label();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(0, 173, 181);
            panelTop.Controls.Add(lblTitulo);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(563, 60);
            panelTop.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(195, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "CORTE DE CAJA";
            // 
            // lblEfectivo
            // 
            lblEfectivo.Font = new Font("Segoe UI", 14F);
            lblEfectivo.ForeColor = Color.White;
            lblEfectivo.Location = new Point(50, 90);
            lblEfectivo.Name = "lblEfectivo";
            lblEfectivo.Size = new Size(400, 30);
            lblEfectivo.TabIndex = 1;
            lblEfectivo.Text = "Efectivo: $0.00";
            // 
            // lblTarjeta
            // 
            lblTarjeta.Font = new Font("Segoe UI", 14F);
            lblTarjeta.ForeColor = Color.White;
            lblTarjeta.Location = new Point(50, 130);
            lblTarjeta.Name = "lblTarjeta";
            lblTarjeta.Size = new Size(400, 30);
            lblTarjeta.TabIndex = 2;
            lblTarjeta.Text = "Tarjeta: $0.00";
            // 
            // lblTotalGeneral
            // 
            lblTotalGeneral.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTotalGeneral.ForeColor = Color.FromArgb(0, 173, 181);
            lblTotalGeneral.Location = new Point(50, 180);
            lblTotalGeneral.Name = "lblTotalGeneral";
            lblTotalGeneral.Size = new Size(400, 40);
            lblTotalGeneral.TabIndex = 3;
            lblTotalGeneral.Text = "Total General: $0.00";
            // 
            // FrmCCaja
            // 
            BackColor = Color.FromArgb(34, 40, 49);
            ClientSize = new Size(563, 300);
            Controls.Add(panelTop);
            Controls.Add(lblEfectivo);
            Controls.Add(lblTarjeta);
            Controls.Add(lblTotalGeneral);
            Name = "FrmCCaja";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Corte de Caja";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
    }
}