using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using PuntoVenta.Datos;

namespace PuntoVenta
{
    public partial class FrmProductos : Form
    {
        int idProducto = 0;
        bool esEdicion = false;

        public FrmProductos()
        {
            InitializeComponent();
            chkActivo.Checked = true;
            esEdicion = false;
            numStock.Minimum = 0;
            numStock.Maximum = 100000;
        }
        public FrmProductos(int id)
        {
            InitializeComponent();
            chkActivo.Checked = true;
            idProducto = id;
            numStock.Minimum = 0;
            numStock.Maximum = 100000;
            esEdicion = true;
            CargarProducto();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text.Trim() == "" ||
               txtNombre.Text.Trim() == "" ||
               txtPrecio.Text.Trim() == "")
            {
                MessageBox.Show("Completa todos los campos");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                MessageBox.Show("Precio inválido");
                return;
            }

            try
            {
                using (SqlConnection cn = Conexion.GetConexion())
                {
                    cn.Open();

                    SqlCommand cmd = new SqlCommand(
                        @"INSERT INTO productos 
                          (codigo, nombre, precio, stock, activo)
                          VALUES (@c, @n, @p, @s, @a)", cn);

                    cmd.Parameters.AddWithValue("@c", txtCodigo.Text.Trim());
                    cmd.Parameters.AddWithValue("@n", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", precio);
                    cmd.Parameters.AddWithValue("@s", (int)numStock.Value);
                    cmd.Parameters.AddWithValue("@a", chkActivo.Checked);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Producto agregado correctamente");
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        private void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            numStock.Value = 0;
            chkActivo.Checked = true;
            txtCodigo.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void CargarProducto()
        {
            try
            {
                using (SqlConnection cn = Conexion.GetConexion())
                {
                    cn.Open();
                    string sql = @"SELECT codigo, nombre, precio, stock, activo 
                           FROM productos WHERE id = @id";

                    SqlCommand cmd = new SqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@id", idProducto);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtCodigo.Text = dr["codigo"].ToString();
                        txtNombre.Text = dr["nombre"].ToString();
                        txtPrecio.Text = dr["precio"].ToString();
                        numStock.Value = Convert.ToDecimal(dr["stock"]);
                        chkActivo.Checked = Convert.ToBoolean(dr["activo"]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar producto: " + ex.Message);
            }
        }

    }
}
