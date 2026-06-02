using Microsoft.Data.SqlClient;
using PuntoVenta.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace PuntoVenta
{
    public partial class FrmCCaja : Form
    {
       
        public FrmCCaja()
        {
            InitializeComponent();
            CalcularCorte();
        }
        private void CalcularCorte()
        {
            using (SqlConnection con = Conexion.GetConexion())
            {
                con.Open();

                string query = @"
                    SELECT 
                        ISNULL(SUM(CASE WHEN forma_pago = 'Efectivo' THEN Total END),0) AS TotalEfectivo,
                        ISNULL(SUM(CASE WHEN forma_pago = 'Tarjeta' THEN Total END),0) AS TotalTarjeta,
                        ISNULL(SUM(Total),0) AS TotalGeneral
                    FROM Venta
                    WHERE CAST(Fecha AS DATE) = CAST(GETDATE() AS DATE)";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    decimal efectivo = Convert.ToDecimal(dr["TotalEfectivo"]);
                    decimal tarjeta = Convert.ToDecimal(dr["TotalTarjeta"]);
                    decimal total = Convert.ToDecimal(dr["TotalGeneral"]);

                    lblEfectivo.Text = "Efectivo: " + efectivo.ToString("C2");
                    lblTarjeta.Text = "Tarjeta: " + tarjeta.ToString("C2");
                    lblTotalGeneral.Text = "Total General: " + total.ToString("C2");
                }
            }
        }
    }
}
