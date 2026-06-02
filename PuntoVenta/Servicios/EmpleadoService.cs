using PuntoVenta.Datos;
using System;
using Microsoft.Data.SqlClient;

namespace PuntoVenta
{
    public static class EmpleadoService
    {
        public static void GuardarEmpleado(
            string nombre,
            string usuario,
            string contrasena,
            string rol,
            bool activo)
        {
            using (SqlConnection con = Conexion.GetConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    @"INSERT INTO usuarios (nombre, usuario, contrasena, rol, activo)
                      VALUES (@n, @u, @p, @r, @a)", con);

                cmd.Parameters.AddWithValue("@n", nombre);
                cmd.Parameters.AddWithValue("@u", usuario);
                cmd.Parameters.AddWithValue("@p", contrasena);
                cmd.Parameters.AddWithValue("@r", rol);
                cmd.Parameters.AddWithValue("@a", activo);

                cmd.ExecuteNonQuery();
            }
        }
        public static void ModificarEmpleado(
       int id,
       string nombre,
       string usuario,
       string contrasena,
       string rol,
       bool activo)
        {
            using (SqlConnection con = Conexion.GetConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    @"UPDATE usuarios 
                  SET nombre = @n,
                      usuario = @u,
                      contrasena = @p,
                      rol = @r,
                      activo = @a
                  WHERE id = @id", con);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@n", nombre);
                cmd.Parameters.AddWithValue("@u", usuario);
                cmd.Parameters.AddWithValue("@p", contrasena);
                cmd.Parameters.AddWithValue("@r", rol);
                cmd.Parameters.AddWithValue("@a", activo);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
