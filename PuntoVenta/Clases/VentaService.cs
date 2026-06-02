using Microsoft.Data.SqlClient;
using PuntoVenta.Datos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PuntoVenta.Clases
{
    public static class VentaService
    {
        public static void Cobrar(List<DetalleVenta> detalles, string formaPago)
        {
            using (SqlConnection con = Conexion.GetConexion())
            {
                con.Open();
                SqlTransaction tran = con.BeginTransaction();

                try
                {
                    decimal total = detalles.Sum(d => d.Cantidad * d.Precio);

                    SqlCommand cmdVenta = new SqlCommand(
                        "INSERT INTO ventas(fecha, total, forma_pago) " +
                        "OUTPUT INSERTED.id " +
                        "VALUES(GETDATE(), @t, @fp)",
                        con, tran);

                    cmdVenta.Parameters.AddWithValue("@t", total);
                    cmdVenta.Parameters.AddWithValue("@fp", formaPago);

                    int ventaId = Convert.ToInt32(cmdVenta.ExecuteScalar());

                 
                    foreach (var d in detalles)
                    {
                        SqlCommand cmdDetalle = new SqlCommand(
                            "INSERT INTO detalle_venta (venta_id, producto_id, cantidad, precio, subtotal) " +
                            "SELECT @v, id, @c, @p, @s FROM productos WHERE nombre=@n",
                            con, tran);

                        cmdDetalle.Parameters.AddWithValue("@v", ventaId);
                        cmdDetalle.Parameters.AddWithValue("@n", d.Producto);
                        cmdDetalle.Parameters.AddWithValue("@c", d.Cantidad);
                        cmdDetalle.Parameters.AddWithValue("@p", d.Precio);
                        cmdDetalle.Parameters.AddWithValue("@s", d.Cantidad * d.Precio);

                        cmdDetalle.ExecuteNonQuery();

                        
                        SqlCommand cmdStock = new SqlCommand(
                            "UPDATE productos SET stock = stock - @c WHERE nombre=@n",
                            con, tran);

                        cmdStock.Parameters.AddWithValue("@c", d.Cantidad);
                        cmdStock.Parameters.AddWithValue("@n", d.Producto);

                        cmdStock.ExecuteNonQuery();
                    }

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
    }
}
