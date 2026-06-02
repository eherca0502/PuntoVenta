namespace PuntoVenta
{
    partial class FrmHVentas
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
        private System.Windows.Forms.DataGridView dgvVentas;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.ComboBox cmbFormaPago;
        private System.Windows.Forms.Button btnFiltrar;
        private System.Windows.Forms.Label lblTotal;

        private void InitializeComponent()
        {
            panelTop = new Panel();
            lblTitulo = new Label();
            dgvVentas = new DataGridView();
            panelFiltros = new Panel();
            dtpFecha = new DateTimePicker();
            cmbFormaPago = new ComboBox();
            btnFiltrar = new Button();
            lblTotal = new Label();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            panelFiltros.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(0, 173, 181);
            panelTop.Controls.Add(lblTitulo);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(900, 60);
            panelTop.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(272, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "HISTORIAL DE VENTAS";
            // 
            // dgvVentas
            // 
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.BackgroundColor = Color.White;
            dgvVentas.BorderStyle = BorderStyle.None;
            dgvVentas.Location = new Point(20, 170);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.Size = new Size(860, 260);
            dgvVentas.TabIndex = 2;
            // 
            // panelFiltros
            // 
            panelFiltros.BackColor = Color.FromArgb(57, 62, 70);
            panelFiltros.Controls.Add(dtpFecha);
            panelFiltros.Controls.Add(cmbFormaPago);
            panelFiltros.Controls.Add(btnFiltrar);
            panelFiltros.Location = new Point(20, 80);
            panelFiltros.Name = "panelFiltros";
            panelFiltros.Size = new Size(860, 70);
            panelFiltros.TabIndex = 1;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(20, 22);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(200, 23);
            dtpFecha.TabIndex = 0;
            // 
            // cmbFormaPago
            // 
            cmbFormaPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormaPago.Items.AddRange(new object[] { "Todos", "Efectivo", "Tarjeta" });
            cmbFormaPago.Location = new Point(250, 22);
            cmbFormaPago.Name = "cmbFormaPago";
            cmbFormaPago.Size = new Size(150, 23);
            cmbFormaPago.TabIndex = 1;
            // 
            // btnFiltrar
            // 
            btnFiltrar.BackColor = Color.FromArgb(0, 173, 181);
            btnFiltrar.FlatAppearance.BorderSize = 0;
            btnFiltrar.FlatStyle = FlatStyle.Flat;
            btnFiltrar.ForeColor = Color.White;
            btnFiltrar.Location = new Point(430, 20);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(120, 30);
            btnFiltrar.TabIndex = 2;
            btnFiltrar.Text = "FILTRAR";
            btnFiltrar.UseVisualStyleBackColor = false;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotal.ForeColor = Color.White;
            lblTotal.Location = new Point(20, 450);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(500, 30);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "Total vendido: $0.00";
            // 
            // FrmHVentas
            // 
            BackColor = Color.FromArgb(34, 40, 49);
            ClientSize = new Size(900, 520);
            Controls.Add(panelTop);
            Controls.Add(panelFiltros);
            Controls.Add(dgvVentas);
            Controls.Add(lblTotal);
            Name = "FrmHVentas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Historial de Ventas";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            panelFiltros.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}