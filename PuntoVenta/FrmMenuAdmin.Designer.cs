namespace PuntoVenta
{
    partial class FrmMenuAdmin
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
            components = new System.ComponentModel.Container();
            panelMenu = new Panel();
            btnEmpleados = new Button();
            btnCerrarSesion = new Button();
            btnConfiguracion = new Button();
            btnCorteCaja = new Button();
            btnVentas = new Button();
            btnInventario = new Button();
            btnPOS = new Button();
            SubMenuP = new Panel();
            btnVProductos = new Button();
            btnProductos = new Button();
            pSubMenuE = new Panel();
            btnEmpleado = new Button();
            btnVEmpleados = new Button();
            panelContenedor = new Panel();
            lblTitulo = new Label();
            btnVerE = new Button();
            TCerrar = new System.Windows.Forms.Timer(components);
            panelMenu.SuspendLayout();
            SubMenuP.SuspendLayout();
            pSubMenuE.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(33, 37, 41);
            panelMenu.Controls.Add(btnEmpleados);
            panelMenu.Controls.Add(btnCerrarSesion);
            panelMenu.Controls.Add(btnConfiguracion);
            panelMenu.Controls.Add(btnCorteCaja);
            panelMenu.Controls.Add(btnVentas);
            panelMenu.Controls.Add(btnInventario);
            panelMenu.Controls.Add(btnPOS);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(220, 520);
            panelMenu.TabIndex = 0;
            // 
            // btnEmpleados
            // 
            btnEmpleados.FlatStyle = FlatStyle.Flat;
            btnEmpleados.Font = new Font("Segoe UI", 10F);
            btnEmpleados.ForeColor = Color.White;
            btnEmpleados.Location = new Point(20, 84);
            btnEmpleados.Name = "btnEmpleados";
            btnEmpleados.Size = new Size(180, 40);
            btnEmpleados.TabIndex = 7;
            btnEmpleados.Text = "Empleados";
            btnEmpleados.UseVisualStyleBackColor = true;
            btnEmpleados.Click += btnEmpleados_Click_1;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 10F);
            btnCerrarSesion.ForeColor = Color.IndianRed;
            btnCerrarSesion.Location = new Point(20, 350);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(180, 40);
            btnCerrarSesion.TabIndex = 6;
            btnCerrarSesion.Text = "Cerrar Sesión";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // btnConfiguracion
            // 
            btnConfiguracion.FlatStyle = FlatStyle.Flat;
            btnConfiguracion.Font = new Font("Segoe UI", 10F);
            btnConfiguracion.ForeColor = Color.White;
            btnConfiguracion.Location = new Point(20, 280);
            btnConfiguracion.Name = "btnConfiguracion";
            btnConfiguracion.Size = new Size(180, 40);
            btnConfiguracion.TabIndex = 5;
            btnConfiguracion.Text = "Configuración";
            btnConfiguracion.UseVisualStyleBackColor = true;
            btnConfiguracion.Click += btnConfiguracion_Click;
            // 
            // btnCorteCaja
            // 
            btnCorteCaja.FlatStyle = FlatStyle.Flat;
            btnCorteCaja.Font = new Font("Segoe UI", 10F);
            btnCorteCaja.ForeColor = Color.White;
            btnCorteCaja.Location = new Point(20, 230);
            btnCorteCaja.Name = "btnCorteCaja";
            btnCorteCaja.Size = new Size(180, 40);
            btnCorteCaja.TabIndex = 4;
            btnCorteCaja.Text = "Corte de Caja";
            btnCorteCaja.UseVisualStyleBackColor = true;
            btnCorteCaja.Click += btnCorteCaja_Click;
            // 
            // btnVentas
            // 
            btnVentas.FlatStyle = FlatStyle.Flat;
            btnVentas.Font = new Font("Segoe UI", 10F);
            btnVentas.ForeColor = Color.White;
            btnVentas.Location = new Point(20, 180);
            btnVentas.Name = "btnVentas";
            btnVentas.Size = new Size(180, 40);
            btnVentas.TabIndex = 3;
            btnVentas.Text = "Historial de Ventas";
            btnVentas.UseVisualStyleBackColor = true;
            btnVentas.Click += btnVentas_Click;
            // 
            // btnInventario
            // 
            btnInventario.FlatStyle = FlatStyle.Flat;
            btnInventario.Font = new Font("Segoe UI", 10F);
            btnInventario.ForeColor = Color.White;
            btnInventario.Location = new Point(20, 130);
            btnInventario.Name = "btnInventario";
            btnInventario.Size = new Size(180, 40);
            btnInventario.TabIndex = 2;
            btnInventario.Text = "Productos";
            btnInventario.UseVisualStyleBackColor = true;
            btnInventario.Click += btnInventario_Click;
            btnInventario.MouseEnter += btnInventario_MouseEnter;
            btnInventario.MouseLeave += btnInventario_MouseLeave;
            // 
            // btnPOS
            // 
            btnPOS.FlatStyle = FlatStyle.Flat;
            btnPOS.Font = new Font("Segoe UI", 10F);
            btnPOS.ForeColor = Color.White;
            btnPOS.Location = new Point(20, 30);
            btnPOS.Name = "btnPOS";
            btnPOS.Size = new Size(180, 40);
            btnPOS.TabIndex = 0;
            btnPOS.Text = "Punto de Venta";
            btnPOS.UseVisualStyleBackColor = true;
            btnPOS.Click += btnPOS_Click;
            // 
            // SubMenuP
            // 
            SubMenuP.BackColor = Color.FromArgb(33, 37, 41);
            SubMenuP.BorderStyle = BorderStyle.FixedSingle;
            SubMenuP.Controls.Add(btnVProductos);
            SubMenuP.Controls.Add(btnProductos);
            SubMenuP.Location = new Point(34, 371);
            SubMenuP.Name = "SubMenuP";
            SubMenuP.Padding = new Padding(2);
            SubMenuP.Size = new Size(180, 80);
            SubMenuP.TabIndex = 8;
            SubMenuP.Visible = false;
            SubMenuP.MouseEnter += SubMenuP_MouseEnter;
            SubMenuP.MouseLeave += SubMenuP_MouseLeave;
            // 
            // btnVProductos
            // 
            btnVProductos.BackColor = Color.FromArgb(33, 37, 41);
            btnVProductos.Dock = DockStyle.Top;
            btnVProductos.FlatAppearance.BorderSize = 0;
            btnVProductos.FlatStyle = FlatStyle.Flat;
            btnVProductos.Font = new Font("Segoe UI", 10F);
            btnVProductos.ForeColor = Color.White;
            btnVProductos.Location = new Point(2, 42);
            btnVProductos.Name = "btnVProductos";
            btnVProductos.Size = new Size(174, 38);
            btnVProductos.TabIndex = 7;
            btnVProductos.Text = "Ver Productos";
            btnVProductos.TextAlign = ContentAlignment.MiddleLeft;
            btnVProductos.UseVisualStyleBackColor = true;
            btnVProductos.Click += btnVProductos_Click;
            // 
            // btnProductos
            // 
            btnProductos.BackColor = Color.FromArgb(33, 37, 41);
            btnProductos.Dock = DockStyle.Top;
            btnProductos.FlatAppearance.BorderSize = 0;
            btnProductos.FlatStyle = FlatStyle.Flat;
            btnProductos.Font = new Font("Segoe UI", 10F);
            btnProductos.ForeColor = Color.White;
            btnProductos.Location = new Point(2, 2);
            btnProductos.Name = "btnProductos";
            btnProductos.Padding = new Padding(15, 0, 0, 0);
            btnProductos.Size = new Size(174, 40);
            btnProductos.TabIndex = 7;
            btnProductos.Text = "Productos";
            btnProductos.TextAlign = ContentAlignment.MiddleLeft;
            btnProductos.UseVisualStyleBackColor = false;
            btnProductos.Click += btnProductos_Click;
            // 
            // pSubMenuE
            // 
            pSubMenuE.BackColor = Color.FromArgb(33, 37, 41);
            pSubMenuE.BorderStyle = BorderStyle.FixedSingle;
            pSubMenuE.Controls.Add(btnEmpleado);
            pSubMenuE.Controls.Add(btnVEmpleados);
            pSubMenuE.Location = new Point(15, 408);
            pSubMenuE.Name = "pSubMenuE";
            pSubMenuE.Padding = new Padding(2);
            pSubMenuE.Size = new Size(180, 80);
            pSubMenuE.TabIndex = 3;
            pSubMenuE.Visible = false;
            pSubMenuE.MouseEnter += pSubMenuE_MouseEnter;
            pSubMenuE.MouseLeave += pSubMenuE_MouseLeave;
            // 
            // btnEmpleado
            // 
            btnEmpleado.BackColor = Color.FromArgb(33, 37, 41);
            btnEmpleado.Dock = DockStyle.Top;
            btnEmpleado.FlatAppearance.BorderSize = 0;
            btnEmpleado.FlatStyle = FlatStyle.Flat;
            btnEmpleado.Font = new Font("Segoe UI", 10F);
            btnEmpleado.ForeColor = Color.White;
            btnEmpleado.Location = new Point(2, 42);
            btnEmpleado.Name = "btnEmpleado";
            btnEmpleado.Size = new Size(174, 38);
            btnEmpleado.TabIndex = 7;
            btnEmpleado.Text = "Empleados";
            btnEmpleado.TextAlign = ContentAlignment.MiddleLeft;
            btnEmpleado.UseVisualStyleBackColor = true;
            btnEmpleado.Click += btnEmpleado_Click;
            // 
            // btnVEmpleados
            // 
            btnVEmpleados.BackColor = Color.FromArgb(33, 37, 41);
            btnVEmpleados.Dock = DockStyle.Top;
            btnVEmpleados.FlatAppearance.BorderSize = 0;
            btnVEmpleados.FlatStyle = FlatStyle.Flat;
            btnVEmpleados.Font = new Font("Segoe UI", 10F);
            btnVEmpleados.ForeColor = Color.White;
            btnVEmpleados.Location = new Point(2, 2);
            btnVEmpleados.Name = "btnVEmpleados";
            btnVEmpleados.Padding = new Padding(15, 0, 0, 0);
            btnVEmpleados.Size = new Size(174, 40);
            btnVEmpleados.TabIndex = 7;
            btnVEmpleados.Text = "Ver Empleados";
            btnVEmpleados.TextAlign = ContentAlignment.MiddleLeft;
            btnVEmpleados.UseVisualStyleBackColor = false;
            btnVEmpleados.Click += btnVEmpleados_Click;
            // 
            // panelContenedor
            // 
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(220, 0);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(780, 520);
            panelContenedor.TabIndex = 1;
            panelContenedor.Visible = false;
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.Location = new Point(240, 21);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(400, 40);
            lblTitulo.TabIndex = 2;
            lblTitulo.Text = "Panel Administrador";
            // 
            // btnVerE
            // 
            btnVerE.FlatStyle = FlatStyle.Flat;
            btnVerE.Font = new Font("Segoe UI", 10F);
            btnVerE.ForeColor = Color.White;
            btnVerE.Location = new Point(3, 3);
            btnVerE.Name = "btnVerE";
            btnVerE.Size = new Size(139, 36);
            btnVerE.TabIndex = 7;
            btnVerE.Text = "Ver Empleados";
            btnVerE.UseVisualStyleBackColor = true;
            // 
            // TCerrar
            // 
            TCerrar.Interval = 400;
            TCerrar.Tick += TCerrar_Tick;
            // 
            // FrmMenuAdmin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 520);
            Controls.Add(SubMenuP);
            Controls.Add(pSubMenuE);
            Controls.Add(lblTitulo);
            Controls.Add(panelContenedor);
            Controls.Add(panelMenu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmMenuAdmin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Menú Administrador";
            Load += FrmMenuAdmin_Load;
            panelMenu.ResumeLayout(false);
            SubMenuP.ResumeLayout(false);
            pSubMenuE.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelContenedor;
        private System.Windows.Forms.Button btnPOS;
        private System.Windows.Forms.Button btnInventario;
        private System.Windows.Forms.Button btnVentas;
        private System.Windows.Forms.Button btnCorteCaja;
        private System.Windows.Forms.Button btnConfiguracion;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Label lblTitulo;
        private Panel panel1;
        private Button btnVerE;
        private System.Windows.Forms.Timer TCerrar;
        private Panel pSubMenuE;
        private Button btnEmpleado;
        private Button btnVEmpleados;
        private Button btnEmpleados;
        private Panel SubMenuP;
        private Button btnVProductos;
        private Button btnProductos;
    }
}

