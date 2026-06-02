using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;



namespace PuntoVenta.Datos
{
    public class Conexion
    {
        public static SqlConnection GetConexion()
        {
            return new SqlConnection(
                "Server=DESKTOP-CQ4EC7K\\SQLEXPRESS01;Database=PuntoVenta;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;"
);
        }
    }
}
