using iTextSharp.text;
using iTextSharp.text.pdf;
using PuntoVenta.Clases;
using PuntoVenta.Datos;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Drawing;
using Rectangle=iTextSharp.text.Rectangle;
using Font=iTextSharp.text.Font;
namespace PuntoVenta.Servicios
{
    public static class TicketService
    {
        public static void GenerarTicket(
            List<DetalleVenta> detalles,
            decimal total,
            decimal efectivo,
            decimal cambio,
            string formaPago)
        {
            try
            {
                
                string negocio = "";
                string rfc = "";
                string direccion = "";
                string telefono = "";
                string mensaje = "";

                using (SqlConnection con = Conexion.GetConexion())
                {
                    con.Open();

                    string query = "SELECT TOP 1 * FROM Configuracion";
                    SqlCommand cmd = new SqlCommand(query, con);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        negocio = dr["NombreNegocio"].ToString();
                        rfc = dr["RFC"].ToString();
                        direccion = dr["Direccion"].ToString();
                        telefono = dr["Telefono"].ToString();
                        mensaje = dr["MensajeTicket"].ToString();
                    }
                }

                
                string ruta = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string archivo = Path.Combine(ruta, $"Ticket_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

                Document doc = new Document(new Rectangle(220, 600), 10, 10, 10, 10);
                PdfWriter.GetInstance(doc, new FileStream(archivo, FileMode.Create));

                doc.Open();

                Font titulo = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10);
                Font normal = FontFactory.GetFont(FontFactory.HELVETICA, 8);

                
                doc.Add(new Paragraph(negocio, titulo) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("RFC: " + rfc, normal) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph(direccion, normal) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("Tel: " + telefono, normal) { Alignment = Element.ALIGN_CENTER });

                doc.Add(new Paragraph(" "));
                doc.Add(new Paragraph($"Fecha: {DateTime.Now}", normal));

                doc.Add(new Paragraph("--------------------------------", normal));

                
                foreach (var d in detalles)
                {
                    doc.Add(new Paragraph($"{d.Cantidad} x {d.Producto}", normal));
                    doc.Add(new Paragraph($"   ${d.Precio} = {(d.Cantidad * d.Precio):0.00}", normal));
                }

                doc.Add(new Paragraph("--------------------------------", normal));

                // TOTAL
                doc.Add(new Paragraph($"TOTAL: ${total:0.00}", titulo));
                doc.Add(new Paragraph($"FORMA DE PAGO: {formaPago}", normal));

                if (formaPago == "Efectivo")
                {
                    doc.Add(new Paragraph($"EFECTIVO: ${efectivo:0.00}", normal));
                    doc.Add(new Paragraph($"CAMBIO: ${cambio:0.00}", normal));
                }

                doc.Add(new Paragraph("--------------------------------", normal));

                // MENSAJE FINAL
                doc.Add(new Paragraph(mensaje, normal)
                {
                    Alignment = Element.ALIGN_CENTER
                });

                doc.Close();

                Process.Start(new ProcessStartInfo()
                {
                    FileName = archivo,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(
                    "Error al generar ticket: " + ex.Message,
                    "Error",
                    System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Error);
            }
        }
    }
}