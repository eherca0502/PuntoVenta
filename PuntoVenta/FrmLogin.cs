using Microsoft.Data.SqlClient;
using PuntoVenta.Datos;
namespace PuntoVenta
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Conexion.GetConexion())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT nombre, rol FROM usuarios WHERE usuario=@u AND contrasena=@c AND activo=1", con);

                cmd.Parameters.AddWithValue("@u", txtUsuario.Text);
                string passwordEncriptada = Seguridad.Encriptar(txtContrasena.Text);

                cmd.Parameters.AddWithValue("@c", passwordEncriptada);


                
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string nombre = dr["nombre"].ToString();
                    string rol = dr["rol"].ToString();

                    if (rol == "Admin")
                    {
                        FrmMenuAdmin admin = new FrmMenuAdmin(nombre);
                        admin.Show();
                    }
                    else
                    {
                        FrmPOS pos = new FrmPOS(nombre);
                        pos.Show();
                    }

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }
            }
        }
    }
}
