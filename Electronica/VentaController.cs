
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Electronica
{
    public class VentasController
    {
        Conexion conexion = new Conexion();
        private DataTable carrito = new DataTable();

        public static bool sesionActiva = false;

        public VentasController()
        {
            carrito.Columns.Add("id");
            carrito.Columns.Add("nombre");
            carrito.Columns.Add("precio");
            carrito.Columns.Add("cantidad");
            carrito.Columns.Add("subtotal");
        }

        public DataTable ObtenerCarrito()
        {
            return carrito;
        }

        public void AgregarProducto(int id, string nombre, float precio)
        {
            DataRow fila = carrito.NewRow();
            fila["id"] = id;
            fila["nombre"] = nombre;
            fila["precio"] = precio;
            fila["cantidad"] = 1;
            fila["subtotal"] = precio;
            carrito.Rows.Add(fila);
        }

        public float CalcularTotal()
        {
            float total = 0;
            foreach (DataRow fila in carrito.Rows)
            {
                total += Convert.ToSingle(fila["subtotal"]);
            }
            return total;
        }

        public void FinalizarCompra(int idCliente)
        {
            if (!sesionActiva)
            {
                MessageBox.Show("Inicia sesión o crea cuenta para comprar");
                return;
            }

            if (carrito.Rows.Count == 0)
            {
                MessageBox.Show("El carrito está vacío");
                return;
            }

            var con = conexion.ObtenerConexion();
            con.Open();
            MySqlTransaction trans = con.BeginTransaction();

            try
            {
                float total = CalcularTotal();

                string sqlTicket =
                    "INSERT INTO ticket (fecha,total,id_cliente) " +
                    "VALUES (CURDATE(),@total,@cliente)";

                MySqlCommand cmdTicket = new MySqlCommand(sqlTicket, con, trans);
                cmdTicket.Parameters.AddWithValue("@total", total);
                cmdTicket.Parameters.AddWithValue("@cliente", idCliente);
                cmdTicket.ExecuteNonQuery();

                int idTicket = Convert.ToInt32(cmdTicket.LastInsertedId);

                foreach (DataRow fila in carrito.Rows)
                {
                    string sqlDetalle =
                        "INSERT INTO detalle_compra " +
                        "(id_ticket,id_producto,cantidad,precio_unitario) " +
                        "VALUES (@ticket,@producto,@cantidad,@precio)";

                    MySqlCommand cmdDetalle = new MySqlCommand(sqlDetalle, con, trans);
                    cmdDetalle.Parameters.AddWithValue("@ticket", idTicket);
                    cmdDetalle.Parameters.AddWithValue("@producto", fila["id"]);
                    cmdDetalle.Parameters.AddWithValue("@cantidad", fila["cantidad"]);
                    cmdDetalle.Parameters.AddWithValue("@precio", fila["precio"]);
                    cmdDetalle.ExecuteNonQuery();

                    string sqlStock =
                        "UPDATE producto SET stock = stock - @cant " +
                        "WHERE id_producto=@id";

                    MySqlCommand cmdStock = new MySqlCommand(sqlStock, con, trans);
                    cmdStock.Parameters.AddWithValue("@id", fila["id"]);
                    cmdStock.Parameters.AddWithValue("@cant", fila["cantidad"]);
                    cmdStock.ExecuteNonQuery();
                }
                trans.Commit();
                carrito.Rows.Clear();
                sesionActiva = false;

                MessageBox.Show("Compra realizada con éxito");
            }
            catch
            {
                trans.Rollback();
                MessageBox.Show("Error en la compra");
            }

            con.Close();
        }
    }
}