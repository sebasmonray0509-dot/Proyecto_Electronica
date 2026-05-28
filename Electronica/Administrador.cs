using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace Electronica
{
    public partial class Administrador : Form
    {
        Conexion cn= new Conexion();
        private int idEliminar = 0;
        int idProducto = 0;
        public Administrador()
        {
            InitializeComponent();

            dgvFactura.CellClick +=
                dgvFactura_CellClick;

            button1.Click +=
                button1_Click;

            button2.Click +=
                button2_Click;

            btnQuitar.Click += btnEliminar_Click;
            button4.Click += button4_Click;

            btnSi.Click += btnSi_Click;
            btnNo.Click += btnNo_Click;
            CargarProductos();
            
        }
        private void CargarProductos()
        {
            dgvFactura.Rows.Clear();

            using (MySqlConnection con = cn.ObtenerConexion()) 
            {
                con.Open();

                string sql =
    "SELECT producto.id_producto, " +
    "producto.nombre, " +
    "producto.stock, " +
    "producto.precio, " +
    "producto.tienda, " +
    "categoria.nombre AS categoria " +
    "FROM producto " +
    "INNER JOIN categoria " +
    "ON producto.id_categoria = categoria.id_categoria";

                MySqlCommand cmd =
                    new MySqlCommand(
                        sql,
                        con);

                MySqlDataReader rd =
                    cmd.ExecuteReader();

                while (rd.Read())
                {
                    dgvFactura.Rows.Add(
    rd["nombre"],
    rd["stock"],
    rd["precio"],
    rd["categoria"],
    rd["tienda"]);


                    dgvFactura.Rows[
                        dgvFactura.Rows.Count - 1]
                        .Tag = rd["id_producto"];
                }
            }
        }
        private void button1_Click(
    object? sender,
    EventArgs e)
        {
            using (MySqlConnection con = cn.ObtenerConexion()) 
            {
                con.Open();

                if (idProducto == 0)
                {
                    string verificar =
                        "SELECT stock " +
                        "FROM producto " +
                        "WHERE nombre=@nombre";


                    MySqlCommand verificarCmd =
                        new MySqlCommand(
                            verificar,
                            con);


                    verificarCmd.Parameters.AddWithValue(
                        "@nombre",
                        textBox1.Text);


                    object resultado =
                        verificarCmd.ExecuteScalar();


                    if (resultado != null)
                    {
                        int stockActual =
                            Convert.ToInt32(
                                resultado);

                        int nuevoStock =
                            stockActual +
                            Convert.ToInt32(
                                textBox5.Text);


                        string update =
                            "UPDATE producto SET " +
                            "stock=@stock " +
                            "WHERE nombre=@nombre";


                        MySqlCommand cmdUpdate =
                            new MySqlCommand(
                                update,
                                con);


                        cmdUpdate.Parameters.AddWithValue(
                            "@stock",
                            nuevoStock);

                        cmdUpdate.Parameters.AddWithValue(
                            "@nombre",
                            textBox1.Text);


                        cmdUpdate.ExecuteNonQuery();
                    }

                    else
                    {
                        string sql =
        "INSERT INTO producto " +
        "(nombre,id_categoria,precio,stock,tienda) " +
        "VALUES " +
        "(@nombre,@id_categoria,@precio,@stock,@tienda)";
                        MySqlCommand cmd = new MySqlCommand(sql, con);

                        cmd.Parameters.AddWithValue(
                            "@nombre",
                            textBox1.Text);

                        int idCategoria = 0;

                        string consultaCategoria =
                            "SELECT id_categoria " +
                            "FROM categoria " +
                            "WHERE nombre=@nombre";

                        MySqlCommand cmdCategoria =
                            new MySqlCommand(
                                consultaCategoria,
                                con);

                        cmdCategoria.Parameters.AddWithValue(
                            "@nombre",
                            textBox2.Text);

                        object resultadoCategoria =
                            cmdCategoria.ExecuteScalar();

                        if (resultadoCategoria != null)
                        {
                            idCategoria =
                                Convert.ToInt32(
                                    resultadoCategoria);
                        }

                        cmd.Parameters.AddWithValue(
                            "@id_categoria",
                            idCategoria);

                        cmd.Parameters.AddWithValue(
                            "@precio",
                            textBox3.Text);

                        cmd.Parameters.AddWithValue(
                            "@stock",
                            textBox5.Text);

                        cmd.Parameters.AddWithValue(
                            "@tienda",
                            textBox4.Text);

                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    int idCategoria = 0;

                    string consultaCategoria =
                        "SELECT id_categoria " +
                        "FROM categoria " +
                        "WHERE nombre=@nombre";

                    MySqlCommand cmdCategoria =
                        new MySqlCommand(
                            consultaCategoria,
                            con);

                    cmdCategoria.Parameters.AddWithValue(
                        "@nombre",
                        textBox2.Text);

                    object resultadoCategoria =
                        cmdCategoria.ExecuteScalar();

                    if (resultadoCategoria != null)
                    {
                        idCategoria =
                            Convert.ToInt32(
                                resultadoCategoria);
                    }

                    string update =
                        "UPDATE producto SET " +
                        "nombre=@nombre, " +
                        "id_categoria=@id_categoria, " +
                        "precio=@precio, " +
                        "stock=@stock, " +
                        "tienda=@tienda " +
                        "WHERE id_producto=@id";

                    MySqlCommand cmdUpdate =
                        new MySqlCommand(
                            update,
                            con);

                    cmdUpdate.Parameters.AddWithValue(
                        "@nombre",
                        textBox1.Text);

                    cmdUpdate.Parameters.AddWithValue(
                        "@id_categoria",
                        idCategoria);

                    cmdUpdate.Parameters.AddWithValue(
                        "@precio",
                        textBox3.Text);

                    cmdUpdate.Parameters.AddWithValue(
                        "@stock",
                        textBox5.Text);

                    cmdUpdate.Parameters.AddWithValue(
                        "@tienda",
                        textBox4.Text);

                    cmdUpdate.Parameters.AddWithValue(
                        "@id",
                        idProducto);

                    cmdUpdate.ExecuteNonQuery();
                }

            }
            Limpiar();
            CargarProductos();
            idProducto = 0;
        }
        private void dgvFactura_CellClick(
object? sender,
DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            if (e.RowIndex >= dgvFactura.Rows.Count)
            {
                return;
            }

            DataGridViewRow fila =
                dgvFactura.Rows[e.RowIndex];

            textBox1.Text =
                fila.Cells[0].Value?.ToString() ?? "";

            textBox5.Text =
                fila.Cells[1].Value?.ToString() ?? "";

            textBox3.Text =
                fila.Cells[2].Value?.ToString() ?? "";

            textBox2.Text =
                fila.Cells[3].Value?.ToString() ?? "";

            textBox4.Text =
                fila.Cells[4].Value?.ToString() ?? "";

            if (fila.Tag != null)
            {
                idProducto =
                    Convert.ToInt32(
                        fila.Tag);
            }

            button1.Text =
                "ACTUALIZAR";

            button4.Visible = true;
        }
        private void EliminarProducto(
    int id)
        {
            using (MySqlConnection con = cn.ObtenerConexion())
            {
                con.Open();

                string sql =
                    "DELETE FROM producto " +
                    "WHERE id_producto=@id";


                MySqlCommand cmd =
                    new MySqlCommand(
                        sql,
                        con);

                cmd.Parameters.AddWithValue(
                    "@id",
                    id);

                cmd.ExecuteNonQuery();
            }

            CargarProductos();
        }
        private void btnEliminar_Click(
    object sender,
    EventArgs e)
        {
            if (idProducto == 0)
            {
                return;
            }

            idEliminar = idProducto;

            lblMensaje.Text =
                "¿Seguro que deseas eliminar este producto?";

            lblMensaje.Visible = true;

            btnSi.Visible = true;
            btnNo.Visible = true;
        }
        private void btnSi_Click(
    object sender,
    EventArgs e)
        {
            EliminarProducto(idEliminar);

            lblMensaje.Visible = false;

            btnSi.Visible = false;
            btnNo.Visible = false;

            CargarProductos();

            Limpiar();
        }
        private void btnNo_Click(
    object sender,
    EventArgs e)
        {
            lblMensaje.Visible = false;

            btnSi.Visible = false;
            btnNo.Visible = false;
        }
        private void Limpiar()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();

            idProducto = 0;

            button1.Text =
                "AGREGAR";

            button4.Visible = false;
        }
        private void button2_Click(
    object? sender,
    EventArgs e)
        {
            Sesion frm =
                new Sesion();

            frm.Show();

            this.Hide();
        }
        private void button4_Click(
object? sender,
EventArgs e)
        {
            Limpiar();
        }
        private void Administrador_Load(
    object? sender,
    EventArgs e)
        {

        }

        private void label6_Click(object? sender, EventArgs e)
        {

        }
    }
}
