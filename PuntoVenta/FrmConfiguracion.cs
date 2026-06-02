using Microsoft.Data.SqlClient;
using PuntoVenta.Datos;
using System;
using System.Windows.Forms;


namespace PuntoVenta
{
    public partial class FrmConfiguracion : Form
    {
        public FrmConfiguracion()
        {
            InitializeComponent();
            CargarConfiguracion();
        }

        private void CargarConfiguracion()
        {
            try
            {
                using (SqlConnection con = Conexion.GetConexion())
                {
                    con.Open();

                    string query = "SELECT TOP 1 * FROM Configuracion";

                    SqlCommand cmd = new SqlCommand(query, con);
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtNegocio.Text = dr["NombreNegocio"].ToString();
                        txtRFC.Text = dr["RFC"].ToString();
                        txtDireccion.Text = dr["Direccion"].ToString();
                        txtTelefono.Text = dr["Telefono"].ToString();
                        txtMensaje.Text = dr["MensajeTicket"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar configuración: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = Conexion.GetConexion())
                {
                    con.Open();

                    string query = @"UPDATE Configuracion 
                                     SET NombreNegocio=@negocio,
                                         RFC=@rfc,
                                         Direccion=@direccion,
                                         Telefono=@telefono,
                                         MensajeTicket=@mensaje";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@negocio", txtNegocio.Text);
                    cmd.Parameters.AddWithValue("@rfc", txtRFC.Text);
                    cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text);
                    cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text);
                    cmd.Parameters.AddWithValue("@mensaje", txtMensaje.Text);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Configuración guardada correctamente",
                                    "Configuración",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar configuración: " + ex.Message);
            }
        }
    }
}




