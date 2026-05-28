using MySql.Data.MySqlClient;
using System;
namespace Electronica
{
    internal class Conexion
    {
        private readonly string conexionString = "Server=localhost;Database=tienda;Uid=root;Pwd=;";
        public MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(conexionString);
        }
    }
}