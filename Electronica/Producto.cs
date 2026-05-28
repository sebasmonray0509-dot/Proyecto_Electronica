

using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Electronica
{
    public class Producto
    {
        Conexion conexion = new Conexion();

        public DataTable ObtenerProductos()
        {
            DataTable tabla = new DataTable();

            try
            {
                var con = conexion.ObtenerConexion();

                string sql =
                    "SELECT " +
                    "producto.id_producto, " +
                    "producto.nombre, " +
                    "producto.precio, " +
                    "producto.stock, " +
                    "producto.tienda, " +
                    "categoria.nombre AS categoria " +
                    "FROM producto " +
                    "INNER JOIN categoria " +
                    "ON producto.id_categoria = categoria.id_categoria";

                MySqlDataAdapter da = new MySqlDataAdapter(sql, con);
                da.Fill(tabla);
            }
            catch
            {
                MessageBox.Show("Error al cargar productos");
            }

            return tabla;
        }

        public DataTable ObtenerProductosPorCategoria(string categoria)
        {
            DataTable tabla = new DataTable();

            try
            {
                var con = conexion.ObtenerConexion();

                string sql =
                    "SELECT " +
                    "producto.id_producto, " +
                    "producto.nombre, " +
                    "producto.precio, " +
                    "producto.stock, " +
                    "producto.tienda, " +
                    "categoria.nombre AS categoria " +
                    "FROM producto " +
                    "INNER JOIN categoria " +
                    "ON producto.id_categoria = categoria.id_categoria " +
                    "WHERE categoria.nombre=@categoria";

                MySqlCommand cmd = new MySqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@categoria", categoria);

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                da.Fill(tabla);
            }
            catch
            {
                MessageBox.Show("Error al filtrar productos");
            }

            return tabla;
        }
        public bool TieneStock(int idProducto, int cantidad)
        {
            var con = conexion.ObtenerConexion();
            con.Open();

            string sql =
                "SELECT stock FROM producto WHERE id_producto=@id";

            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@id", idProducto);

            int stock = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();

            return stock >= cantidad;
        }
    }
}
