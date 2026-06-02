using Microsoft.Data.SqlClient;
using PuntoVenta.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace PuntoVenta
{
    public partial class FrmVEmpleados : Form

    {
        int idEmpleadoSeleccionado = 0;
        public FrmVEmpleados()
        {
            InitializeComponent();
        }

        private void FrmVEmpleados_Load(object sender, EventArgs e)
        {
            CargarEmpleados();
        }
        private void CargarEmpleados()
        {
            try
            {
                using (SqlConnection cn = Conexion.GetConexion())
                {
                    string sql = "SELECT id, nombre, usuario, activo FROM usuarios";
                    SqlDataAdapter da = new SqlDataAdapter(sql, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvEmpleados.DataSource = dt;
                }

                dgvEmpleados.Columns["id"].Visible = false;
                dgvEmpleados.Columns["activo"].HeaderText = "Activo";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar empleados: " + ex.Message);
            }
        }

        private void dgvEmpleados_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idEmpleadoSeleccionado = Convert.ToInt32(dgvEmpleados.Rows[e.RowIndex].Cells["id"].Value);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idEmpleadoSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un empleado");
                return;
            }

            DialogResult r = MessageBox.Show(
                "¿Eliminar este empleado?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (r == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection cn = Conexion.GetConexion())
                    {
                        cn.Open();
                        string sql = "DELETE FROM usuarios WHERE id = @id";
                        SqlCommand cmd = new SqlCommand(sql, cn);
                        cmd.Parameters.AddWithValue("@id", idEmpleadoSeleccionado);
                        
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Empleado eliminado correctamente");
                    CargarEmpleados();
                    idEmpleadoSeleccionado = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idEmpleadoSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un empleado");
                return;
            }

            FrmEmpleados frm = new FrmEmpleados(idEmpleadoSeleccionado);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarEmpleados();
            }
        }
    }
}

