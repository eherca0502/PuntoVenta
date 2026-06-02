namespace PuntoVenta
{
    partial class FrmCobro
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblTotalTexto = new Label();
            lblTotal = new Label();
            lblEfectivo = new Label();
            txtEfectivo = new TextBox();
            lblCambioTexto = new Label();
            lblCambio = new Label();
            btnCobrar = new Button();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.Location = new Point(12, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(360, 35);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "COBRO";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotalTexto
            // 
            lblTotalTexto.Font = new Font("Segoe UI", 10F);
            lblTotalTexto.Location = new Point(12, 50);
            lblTotalTexto.Name = "lblTotalTexto";
            lblTotalTexto.Size = new Size(360, 20);
            lblTotalTexto.TabIndex = 1;
            lblTotalTexto.Text = "TOTAL A PAGAR";
            lblTotalTexto.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotal.ForeColor = Color.DarkGreen;
            lblTotal.Location = new Point(12, 75);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(360, 45);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "$0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEfectivo
            // 
            lblEfectivo.Font = new Font("Segoe UI", 10F);
            lblEfectivo.Location = new Point(12, 130);
            lblEfectivo.Name = "lblEfectivo";
            lblEfectivo.Size = new Size(360, 20);
            lblEfectivo.TabIndex = 3;
            lblEfectivo.Text = "EFECTIVO";
            lblEfectivo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtEfectivo
            // 
            txtEfectivo.Font = new Font("Segoe UI", 14F);
            txtEfectivo.Location = new Point(80, 155);
            txtEfectivo.Name = "txtEfectivo";
            txtEfectivo.Size = new Size(220, 32);
            txtEfectivo.TabIndex = 4;
            txtEfectivo.TextAlign = HorizontalAlignment.Center;
            txtEfectivo.TextChanged += txtEfectivo_TextChanged;
            // 
            // lblCambioTexto
            // 
            lblCambioTexto.Font = new Font("Segoe UI", 10F);
            lblCambioTexto.Location = new Point(12, 195);
            lblCambioTexto.Name = "lblCambioTexto";
            lblCambioTexto.Size = new Size(360, 20);
            lblCambioTexto.TabIndex = 5;
            lblCambioTexto.Text = "CAMBIO";
            lblCambioTexto.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCambio
            // 
            lblCambio.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblCambio.ForeColor = Color.DarkBlue;
            lblCambio.Location = new Point(12, 220);
            lblCambio.Name = "lblCambio";
            lblCambio.Size = new Size(360, 35);
            lblCambio.TabIndex = 6;
            lblCambio.Text = "$0.00";
            lblCambio.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCobrar
            // 
            btnCobrar.BackColor = Color.ForestGreen;
            btnCobrar.FlatStyle = FlatStyle.Flat;
            btnCobrar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCobrar.ForeColor = Color.White;
            btnCobrar.Location = new Point(40, 270);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(130, 45);
            btnCobrar.TabIndex = 7;
            btnCobrar.Text = "COBRAR";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.DarkRed;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(210, 270);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(130, 45);
            btnCancelar.TabIndex = 8;
            btnCancelar.Text = "CANCELAR";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmCobro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 330);
            Controls.Add(btnCancelar);
            Controls.Add(btnCobrar);
            Controls.Add(lblCambio);
            Controls.Add(lblCambioTexto);
            Controls.Add(txtEfectivo);
            Controls.Add(lblEfectivo);
            Controls.Add(lblTotal);
            Controls.Add(lblTotalTexto);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FrmCobro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cobro";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTotalTexto;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblEfectivo;
        private System.Windows.Forms.TextBox txtEfectivo;
        private System.Windows.Forms.Label lblCambioTexto;
        private System.Windows.Forms.Label lblCambio;
        private System.Windows.Forms.Button btnCobrar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
