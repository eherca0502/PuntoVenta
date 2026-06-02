namespace PuntoVenta
{
    partial class FrmConfiguracion
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitulo;

        private System.Windows.Forms.Label lblNegocio;
        private System.Windows.Forms.Label lblRFC;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblMensaje;

        private System.Windows.Forms.TextBox txtNegocio;
        private System.Windows.Forms.TextBox txtRFC;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtMensaje;

        private System.Windows.Forms.Button btnGuardar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelTop = new Panel();
            lblTitulo = new Label();
            lblNegocio = new Label();
            lblRFC = new Label();
            lblDireccion = new Label();
            lblTelefono = new Label();
            lblMensaje = new Label();
            txtNegocio = new TextBox();
            txtRFC = new TextBox();
            txtDireccion = new TextBox();
            txtTelefono = new TextBox();
            txtMensaje = new TextBox();
            btnGuardar = new Button();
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
            panelTop.Size = new Size(520, 60);
            panelTop.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 15);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(213, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "CONFIGURACIÓN";
            // 
            // lblNegocio
            // 
            lblNegocio.ForeColor = Color.White;
            lblNegocio.Location = new Point(30, 90);
            lblNegocio.Name = "lblNegocio";
            lblNegocio.Size = new Size(100, 23);
            lblNegocio.TabIndex = 1;
            lblNegocio.Text = "Nombre del negocio";
            // 
            // lblRFC
            // 
            lblRFC.ForeColor = Color.White;
            lblRFC.Location = new Point(30, 145);
            lblRFC.Name = "lblRFC";
            lblRFC.Size = new Size(100, 23);
            lblRFC.TabIndex = 3;
            lblRFC.Text = "RFC";
            // 
            // lblDireccion
            // 
            lblDireccion.ForeColor = Color.White;
            lblDireccion.Location = new Point(30, 200);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(100, 23);
            lblDireccion.TabIndex = 5;
            lblDireccion.Text = "Dirección";
            // 
            // lblTelefono
            // 
            lblTelefono.ForeColor = Color.White;
            lblTelefono.Location = new Point(30, 255);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(100, 23);
            lblTelefono.TabIndex = 7;
            lblTelefono.Text = "Teléfono";
            // 
            // lblMensaje
            // 
            lblMensaje.ForeColor = Color.White;
            lblMensaje.Location = new Point(30, 310);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(100, 23);
            lblMensaje.TabIndex = 9;
            lblMensaje.Text = "Mensaje del ticket";
            // 
            // txtNegocio
            // 
            txtNegocio.Location = new Point(30, 110);
            txtNegocio.Name = "txtNegocio";
            txtNegocio.Size = new Size(440, 23);
            txtNegocio.TabIndex = 2;
            // 
            // txtRFC
            // 
            txtRFC.Location = new Point(30, 165);
            txtRFC.Name = "txtRFC";
            txtRFC.Size = new Size(230, 23);
            txtRFC.TabIndex = 4;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(30, 220);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(440, 23);
            txtDireccion.TabIndex = 6;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(30, 275);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(200, 23);
            txtTelefono.TabIndex = 8;
            // 
            // txtMensaje
            // 
            txtMensaje.Location = new Point(30, 330);
            txtMensaje.Name = "txtMensaje";
            txtMensaje.Size = new Size(440, 23);
            txtMensaje.TabIndex = 10;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(0, 173, 181);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(160, 370);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(200, 35);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar configuración";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // FrmConfiguracion
            // 
            BackColor = Color.FromArgb(34, 40, 49);
            ClientSize = new Size(520, 420);
            Controls.Add(panelTop);
            Controls.Add(lblNegocio);
            Controls.Add(txtNegocio);
            Controls.Add(lblRFC);
            Controls.Add(txtRFC);
            Controls.Add(lblDireccion);
            Controls.Add(txtDireccion);
            Controls.Add(lblTelefono);
            Controls.Add(txtTelefono);
            Controls.Add(lblMensaje);
            Controls.Add(txtMensaje);
            Controls.Add(btnGuardar);
            Name = "FrmConfiguracion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Configuración";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}