namespace PuntoVenta
{
    partial class FrmProductos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelTop = new Panel();
            lblTitulo = new Label();
            panelContenido = new Panel();
            chkActivo = new CheckBox();
            numStock = new NumericUpDown();
            label5 = new Label();
            txtPrecio = new TextBox();
            label4 = new Label();
            txtNombre = new TextBox();
            label3 = new Label();
            txtCodigo = new TextBox();
            label2 = new Label();
            panelBotones = new Panel();
            btnCancelar = new Button();
            btnGuardar = new Button();
            panelTop.SuspendLayout();
            panelContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
            panelBotones.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(33, 37, 41);
            panelTop.Controls.Add(lblTitulo);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(600, 60);
            panelTop.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(600, 60);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Registrar Producto";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelContenido
            // 
            panelContenido.Controls.Add(chkActivo);
            panelContenido.Controls.Add(numStock);
            panelContenido.Controls.Add(label5);
            panelContenido.Controls.Add(txtPrecio);
            panelContenido.Controls.Add(label4);
            panelContenido.Controls.Add(txtNombre);
            panelContenido.Controls.Add(label3);
            panelContenido.Controls.Add(txtCodigo);
            panelContenido.Controls.Add(label2);
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.Location = new Point(0, 60);
            panelContenido.Name = "panelContenido";
            panelContenido.Padding = new Padding(40, 30, 40, 30);
            panelContenido.Size = new Size(600, 280);
            panelContenido.TabIndex = 1;
            // 
            // chkActivo
            // 
            chkActivo.AutoSize = true;
            chkActivo.Checked = true;
            chkActivo.CheckState = CheckState.Checked;
            chkActivo.Font = new Font("Segoe UI", 10F);
            chkActivo.Location = new Point(43, 210);
            chkActivo.Name = "chkActivo";
            chkActivo.Size = new Size(66, 23);
            chkActivo.TabIndex = 8;
            chkActivo.Text = "Activo";
            chkActivo.UseVisualStyleBackColor = true;
            // 
            // numStock
            // 
            numStock.Font = new Font("Segoe UI", 10F);
            numStock.Location = new Point(340, 150);
            numStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numStock.Name = "numStock";
            numStock.Size = new Size(200, 25);
            numStock.TabIndex = 7;
            // 
            // label5
            // 
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(340, 120);
            label5.Name = "label5";
            label5.Size = new Size(200, 23);
            label5.TabIndex = 6;
            label5.Text = "Stock Inicial";
            // 
            // txtPrecio
            // 
            txtPrecio.Font = new Font("Segoe UI", 10F);
            txtPrecio.Location = new Point(43, 150);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(200, 25);
            txtPrecio.TabIndex = 5;
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(43, 120);
            label4.Name = "label4";
            label4.Size = new Size(200, 23);
            label4.TabIndex = 4;
            label4.Text = "Precio";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.Location = new Point(340, 60);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(200, 25);
            txtNombre.TabIndex = 3;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(340, 30);
            label3.Name = "label3";
            label3.Size = new Size(200, 23);
            label3.TabIndex = 2;
            label3.Text = "Nombre";
            // 
            // txtCodigo
            // 
            txtCodigo.Font = new Font("Segoe UI", 10F);
            txtCodigo.Location = new Point(43, 60);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(200, 25);
            txtCodigo.TabIndex = 1;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(43, 30);
            label2.Name = "label2";
            label2.Size = new Size(200, 23);
            label2.TabIndex = 0;
            label2.Text = "Código";
            // 
            // panelBotones
            // 
            panelBotones.Controls.Add(btnCancelar);
            panelBotones.Controls.Add(btnGuardar);
            panelBotones.Dock = DockStyle.Bottom;
            panelBotones.Location = new Point(0, 340);
            panelBotones.Name = "panelBotones";
            panelBotones.Padding = new Padding(0, 10, 0, 10);
            panelBotones.Size = new Size(600, 70);
            panelBotones.TabIndex = 2;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Gray;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 10F);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(310, 15);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(120, 40);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(25, 135, 84);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 10F);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(170, 15);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(120, 40);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // FrmProductos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 410);
            Controls.Add(panelContenido);
            Controls.Add(panelBotones);
            Controls.Add(panelTop);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmProductos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmProductos";
            panelTop.ResumeLayout(false);
            panelContenido.ResumeLayout(false);
            panelContenido.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
            panelBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelContenido;
        private System.Windows.Forms.TextBox txtCodigo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numStock;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Panel panelBotones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
    }
}

