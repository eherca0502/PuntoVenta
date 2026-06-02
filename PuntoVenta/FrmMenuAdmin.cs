using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PuntoVenta
{
    public partial class FrmMenuAdmin : Form
    {
        string nombreEmpleado;


        public FrmMenuAdmin(string nombre)
        {
            InitializeComponent();
            nombreEmpleado = nombre;
            TCerrar.Interval = 1000;
            TCerrar.Tick += TCerrar_Tick;
            btnEmpleados.MouseEnter += btnEmpleados_MouseEnter;
            pSubMenuE.MouseEnter += pSubMenuE_MouseEnter;
            pSubMenuE.MouseLeave += pSubMenuE_MouseLeave;
        }


        private void AbrirFormulario(Form form)
        {
            panelContenedor.Controls.Clear();
            lblTitulo.Visible = false;

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            panelContenedor.Controls.Add(form);
            panelContenedor.Tag = form;

            form.Show();

            panelContenedor.Visible = true;
        }


        private void btnPOS_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmPOS(nombreEmpleado));
        }

        private void btnEmpleado_Click(object sender, EventArgs e)
        {
            pSubMenuE.Visible = false;
            AbrirFormulario(new FrmEmpleados());
        }

        private void btnVEmpleados_Click(object sender, EventArgs e)
        {
            pSubMenuE.Visible = false;
            AbrirFormulario(new FrmVEmpleados());
        }

        private void btnEmpleados_MouseEnter(object sender, EventArgs e)
        {
            TCerrar.Stop();
            pSubMenuE.Visible = true;
            pSubMenuE.BringToFront();
        }

        private void pSubMenuE_MouseEnter(object sender, EventArgs e)
        {
            TCerrar.Stop();

        }

        private void pSubMenuE_MouseLeave(object sender, EventArgs e)
        {
            TCerrar.Start();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("¿Desea cerrar sesión?", "Cerrar Sesión", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                FrmLogin login = new FrmLogin();
                login.Show();
                this.Hide();
            }
        }

        private void FrmMenuAdmin_Load(object sender, EventArgs e)
        {
            pSubMenuE.Visible = false;
            pSubMenuE.Left = panelMenu.Width;
            pSubMenuE.Top = btnEmpleados.Top;
            SubMenuP.Visible = false;
            SubMenuP.Left = panelMenu.Width;
            SubMenuP.Top = btnInventario.Top;

            panelContenedor.Visible = false;

        }

        private void TCerrar_Tick(object sender, EventArgs e)
        {
            SubMenuP.Visible = false;
            pSubMenuE.Visible = false;
            TCerrar.Stop();

        }

        private void btnEmpleados_Click_1(object sender, EventArgs e)
        {
            pSubMenuE.Visible = true;
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            SubMenuP.Visible = true;
        }

        private void SubMenuP_MouseEnter(object sender, EventArgs e)
        {
            TCerrar.Stop();
        }

        private void SubMenuP_MouseLeave(object sender, EventArgs e)
        {
            TCerrar.Start();
        }

        private void btnInventario_MouseEnter(object sender, EventArgs e)
        {
            TCerrar.Stop();
            SubMenuP.Visible = true;
            SubMenuP.BringToFront();
        }

        private void btnInventario_MouseLeave(object sender, EventArgs e)
        {
            TCerrar.Start();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmProductos());
        }

        private void btnVProductos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmVProductos());
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmHVentas());
        }

        private void btnCorteCaja_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmCCaja());
        }

        private void btnConfiguracion_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new FrmConfiguracion());
        }
    }
}
