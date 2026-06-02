namespace PuntoVenta
{
    partial class FrmPOS
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelTop = new Panel();
            lblEmpleado = new Label();
            lblTitulo = new Label();
            panelMain = new Panel();
            dgvVenta = new DataGridView();
            Producto = new DataGridViewTextBoxColumn();
            Precio = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            Subtotal = new DataGridViewTextBoxColumn();
            txtEntradaRapida = new TextBox();
            panelBottom = new Panel();
            btnCobrar = new Button();
            lblTotal = new Label();
            lblTotalTexto = new Label();
            btnEfectivo = new Button();
            btnTarjeta = new Button();
            panelTop.SuspendLayout();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVenta).BeginInit();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(33, 150, 243);
            panelTop.Controls.Add(lblEmpleado);
            panelTop.Controls.Add(lblTitulo);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(900, 60);
            panelTop.TabIndex = 0;
            // 
            // lblEmpleado
            // 
            lblEmpleado.Anchor = AnchorStyles.Right;
            lblEmpleado.AutoSize = true;
            lblEmpleado.Font = new Font("Segoe UI", 10F);
            lblEmpleado.ForeColor = Color.White;
            lblEmpleado.Location = new Point(650, 20);
            lblEmpleado.Name = "lblEmpleado";
            lblEmpleado.Size = new Size(123, 19);
            lblEmpleado.TabIndex = 1;
            lblEmpleado.Text = "Atiende: Empleado";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(199, 30);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "PUNTO DE VENTA";
            // 
            // panelMain
            // 
            panelMain.Controls.Add(dgvVenta);
            panelMain.Controls.Add(txtEntradaRapida);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 60);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(20);
            panelMain.Size = new Size(900, 440);
            panelMain.TabIndex = 1;
            // 
            // dgvVenta
            // 
            dgvVenta.AllowUserToAddRows = false;
            dgvVenta.AllowUserToDeleteRows = false;
            dgvVenta.BackgroundColor = Color.White;
            dgvVenta.BorderStyle = BorderStyle.None;
            dgvVenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVenta.Columns.AddRange(new DataGridViewColumn[] { Producto, Precio, Cantidad, Subtotal });
            dgvVenta.Location = new Point(23, 70);
            dgvVenta.MultiSelect = false;
            dgvVenta.Name = "dgvVenta";
            dgvVenta.ReadOnly = true;
            dgvVenta.RowTemplate.Height = 30;
            dgvVenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVenta.Size = new Size(840, 330);
            dgvVenta.TabIndex = 1;
            dgvVenta.CellDoubleClick += dgvVenta_CellDoubleClick;
            // 
            // Producto
            // 
            Producto.HeaderText = "Producto";
            Producto.Name = "Producto";
            Producto.ReadOnly = true;
            Producto.Width = 360;
            // 
            // Precio
            // 
            Precio.HeaderText = "Precio";
            Precio.Name = "Precio";
            Precio.ReadOnly = true;
            // 
            // Cantidad
            // 
            Cantidad.HeaderText = "Cantidad";
            Cantidad.Name = "Cantidad";
            Cantidad.ReadOnly = true;
            // 
            // Subtotal
            // 
            Subtotal.HeaderText = "Subtotal";
            Subtotal.Name = "Subtotal";
            Subtotal.ReadOnly = true;
            // 
            // txtEntradaRapida
            // 
            txtEntradaRapida.Font = new Font("Segoe UI", 14F);
            txtEntradaRapida.Location = new Point(23, 20);
            txtEntradaRapida.Name = "txtEntradaRapida";
            txtEntradaRapida.Size = new Size(840, 32);
            txtEntradaRapida.TabIndex = 0;
            txtEntradaRapida.KeyDown += txtEntradaRapida_KeyDown;
            // 
            // panelBottom
            // 
            panelBottom.BackColor = Color.WhiteSmoke;
            panelBottom.Controls.Add(btnCobrar);
            panelBottom.Controls.Add(lblTotal);
            panelBottom.Controls.Add(lblTotalTexto);
            panelBottom.Controls.Add(btnEfectivo);
            panelBottom.Controls.Add(btnTarjeta);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 500);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(900, 100);
            panelBottom.TabIndex = 2;
            // 
            // btnCobrar
            // 
            btnCobrar.BackColor = Color.FromArgb(76, 175, 80);
            btnCobrar.FlatAppearance.BorderSize = 0;
            btnCobrar.FlatStyle = FlatStyle.Flat;
            btnCobrar.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            btnCobrar.ForeColor = Color.White;
            btnCobrar.Location = new Point(650, 20);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(200, 60);
            btnCobrar.TabIndex = 2;
            btnCobrar.Text = "COBRAR";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(33, 150, 243);
            lblTotal.Location = new Point(80, 25);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(101, 45);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "$0.00";
            // 
            // lblTotalTexto
            // 
            lblTotalTexto.AutoSize = true;
            lblTotalTexto.Font = new Font("Segoe UI", 14F);
            lblTotalTexto.Location = new Point(20, 35);
            lblTotalTexto.Name = "lblTotalTexto";
            lblTotalTexto.Size = new Size(56, 25);
            lblTotalTexto.TabIndex = 0;
            lblTotalTexto.Text = "Total:";
            // 
            // btnEfectivo
            // 
            btnEfectivo.BackColor = Color.FromArgb(200, 230, 201);
            btnEfectivo.FlatAppearance.BorderSize = 0;
            btnEfectivo.FlatStyle = FlatStyle.Flat;
            btnEfectivo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnEfectivo.ForeColor = Color.Black;
            btnEfectivo.Location = new Point(300, 25);
            btnEfectivo.Name = "btnEfectivo";
            btnEfectivo.Size = new Size(150, 50);
            btnEfectivo.TabIndex = 3;
            btnEfectivo.Text = "💵 EFECTIVO";
            btnEfectivo.UseVisualStyleBackColor = false;
            btnEfectivo.Click += btnEfectivo_Click;
            // 
            // btnTarjeta
            // 
            btnTarjeta.BackColor = Color.LightGray;
            btnTarjeta.FlatAppearance.BorderSize = 0;
            btnTarjeta.FlatStyle = FlatStyle.Flat;
            btnTarjeta.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnTarjeta.ForeColor = Color.Black;
            btnTarjeta.Location = new Point(470, 25);
            btnTarjeta.Name = "btnTarjeta";
            btnTarjeta.Size = new Size(150, 50);
            btnTarjeta.TabIndex = 4;
            btnTarjeta.Text = "💳 TARJETA";
            btnTarjeta.UseVisualStyleBackColor = false;
            btnTarjeta.Click += btnTarjeta_Click;
            // 
            // FrmPOS
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(panelMain);
            Controls.Add(panelBottom);
            Controls.Add(panelTop);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmPOS";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Punto de Venta";
            FormClosing += FrmPOS_FormClosing;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVenta).EndInit();
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblEmpleado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.TextBox txtEntradaRapida;
        private System.Windows.Forms.DataGridView dgvVenta;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblTotalTexto;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnCobrar;
        private System.Windows.Forms.Button btnEfectivo;
        private System.Windows.Forms.Button btnTarjeta;
        private DataGridViewTextBoxColumn Producto;
        private DataGridViewTextBoxColumn Precio;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn Subtotal;
    }
}
