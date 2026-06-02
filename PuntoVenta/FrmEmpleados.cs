using Microsoft.Data.SqlClient;
using PuntoVenta.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PuntoVenta
{
    public partial class FrmEmpleados : Form
    {
        int idEmpleado = 0;
        bool esEdicion = false;
        public FrmEmpleados()
        {
            InitializeComponent();
            esEdicion = false;
            CargarRol();
        }
        public FrmEmpleados(int id)
        {
            InitializeComponent();
            idEmpleado = id;
            esEdicion = true;
            CargarRol();
            CargarEmpleado();
        }
        private void CargarRol()
        {
            cmbRol.Items.Clear();
            cmbRol.Items.Add("Admin");
            cmbRol.Items.Add("Empleado");
            cmbRol.SelectedIndex = 0;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "" ||
               txtUsuario.Text.Trim() == "" ||
               txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Completa todos los campos");
                return;
            }
            if (cmbRol.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona un rol");
                return;
            }

            try
            {
                string nombre = txtNombre.Text.Trim();
                string usuario = txtUsuario.Text.Trim();
                string passwordEncriptada = Seguridad.Encriptar(txtPassword.Text.Trim());
                string rol = cmbRol.SelectedItem.ToString();
                bool activo = chkActivo.Checked;
                if (idEmpleado == 0)
                {

                    EmpleadoService.GuardarEmpleado(
                        nombre,
                        usuario,
                        passwordEncriptada,
                        rol,
                        activo
                    );

                    MessageBox.Show("Empleado registrado correctamente");

                }
                else
                {
                    EmpleadoService.ModificarEmpleado(
                        idEmpleado,
                        nombre,
                        usuario,
                        passwordEncriptada,
                        rol,
                        activo
                    );
                    MessageBox.Show("Empleado actualizado correctamente");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
              private void Limpiar()
        {
            txtNombre.Clear();
            txtUsuario.Clear();
            txtPassword.Clear();
            cmbRol.SelectedIndex = 0;
            txtNombre.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void CargarEmpleado()
        {
            try
            {
                using (SqlConnection cn = Conexion.GetConexion())
                {
                    cn.Open();

                    string sql = "SELECT id, nombre, usuario,rol, activo FROM usuarios WHERE id = @id";
                    SqlCommand cmd = new SqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@id", idEmpleado);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtUsuario.Text = dr["usuario"].ToString();
                        txtNombre.Text = dr["nombre"].ToString();
                        
                        cmbRol.SelectedItem = dr["rol"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleado: " + ex.Message);
            }
        }

    }
}

