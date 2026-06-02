using PuntoVenta.Clases;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

public static class PrintService
{
    public static void ImprimirTicket(
        List<DetalleVenta> detalles,
        decimal total,
        decimal efectivo,
        decimal cambio,
        string formaPago) 
    {
        try
        {
            PrintDocument pd = new PrintDocument();
            pd.PrinterSettings.PrinterName = "Samsung M2020 Series";

            pd.PrintPage += (sender, e) =>
            {
                float y = 10;
                Font font = new Font("Consolas", 10);

                e.Graphics.DrawString("Mi Tienda", font, Brushes.Black, 10, y);
                y += 20;
                e.Graphics.DrawString("Fecha: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), font, Brushes.Black, 10, y);
                y += 20;
                e.Graphics.DrawString("-------------------------------", font, Brushes.Black, 10, y);
                y += 20;

                foreach (var item in detalles)
                {
                    e.Graphics.DrawString($"{item.Cantidad} x {item.Producto}  {item.Precio:C}", font, Brushes.Black, 10, y);
                    y += 20;
                }

                e.Graphics.DrawString("-------------------------------", font, Brushes.Black, 10, y);
                y += 20;

                e.Graphics.DrawString($"TOTAL: {total:C}", font, Brushes.Black, 10, y);
                y += 20;

                
                e.Graphics.DrawString($"FORMA DE PAGO: {formaPago}", font, Brushes.Black, 10, y);
                y += 20;

                if (formaPago == "Efectivo")
                {
                    e.Graphics.DrawString($"EFECTIVO: {efectivo:C}", font, Brushes.Black, 10, y);
                    y += 20;
                    e.Graphics.DrawString($"CAMBIO: {cambio:C}", font, Brushes.Black, 10, y);
                    y += 20;
                }

                e.Graphics.DrawString("-------------------------------", font, Brushes.Black, 10, y);
                y += 20;
                e.Graphics.DrawString("¡Gracias por su compra!", font, Brushes.Black, 10, y);
            };

            pd.Print();
            MessageBox.Show("Ticket enviado a la impresora.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al imprimir: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
