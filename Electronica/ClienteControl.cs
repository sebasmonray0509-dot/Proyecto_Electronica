using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Electronica
{
    internal class ClienteControl
    {
        Conexion conexion = new Conexion();

        public string ValidarLogin(string usuario, string password)
        {
            var con = conexion.ObtenerConexion();
            try
            {
                con.Open();

                string sql = "SELECT rol FROM cliente WHERE nombre = @nombre AND password = @pass";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nombre", usuario);
                cmd.Parameters.AddWithValue("@pass", password);

                var resultado = cmd.ExecuteScalar();

                if (resultado != null)
                {
                    return resultado.ToString();
                }

                return "";
            }
            catch (Exception)
            {
                // En producción puedes registrar el error en un log si lo necesitas
                return "";
            }
            finally
            {
                // Garantiza que la conexión se cierre aunque ocurra un error
                if (con.State == System.Data.ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }
        public void RegistrarCliente(
            string nombre,
            string password,
            string correo,
            string direccion)
        {
            var con = conexion.ObtenerConexion();

            try
            {
                if (string.IsNullOrWhiteSpace(nombre) ||
                    string.IsNullOrWhiteSpace(password) ||
                    string.IsNullOrWhiteSpace(correo) ||
                    string.IsNullOrWhiteSpace(direccion))
                {
                    return;
                }
                if (!Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    return;
                }

                if (password.Length < 6 ||
                    !Regex.IsMatch(password, @"[!@#$%^&*(),.?\"":{}|<>]"))

                    {
                    return;
                }

                con.Open();
                string checkSql = "SELECT COUNT(*) FROM cliente WHERE nombre=@nombre";
                MySqlCommand checkCmd = new MySqlCommand(checkSql, con);
                checkCmd.Parameters.AddWithValue("@nombre", nombre);

                int existe = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (existe > 0)
                {
                    con.Close();
                    return;
                }
                string sql =
                    "INSERT INTO cliente " +
                    "(nombre,password,correo,direccion) " +
                    "VALUES " +
                    "(@nombre,@password,@correo,@direccion)";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.Parameters.AddWithValue("@correo", correo);
                cmd.Parameters.AddWithValue("@direccion", direccion);

                cmd.ExecuteNonQuery();

                con.Close();
            }
            catch
            {
                con.Close();
            }
        }


    }
}