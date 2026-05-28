
using System;
using System.Data;
using System.Windows.Forms;

namespace Electronica
{
    public partial class FrmTicket : Form
    {
        public static FrmTicket? Instancia;
        float total = 0;

        VentasController ventas = new VentasController();
        int idCliente = 1;

        public FrmTicket()
        {
            InitializeComponent();
            Instancia = this;

            btnQuitar.Click += btnQuitar_Click;
            btnFinalizar.Click += btnFinalizar_Click;
            btnRegresar.Click += btnRegresar_Click;
        }

        public void AgregarProducto(string producto, int cantidad, float precio)
        {
            bool existe = false;

            foreach (DataGridViewRow fila in dgvFactura.Rows)
            {
                if (fila.Cells[0].Value?.ToString() == producto)
                {
                    int cantActual = Convert.ToInt32(fila.Cells[1].Value);
                    fila.Cells[1].Value = cantActual + cantidad;
                    existe = true;
                    break;
                }
            }

            if (!existe)
            {
                dgvFactura.Rows.Add(producto, cantidad, precio);
            }

            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            total = 0;

            foreach (DataGridViewRow fila in dgvFactura.Rows)
            {
                int cantidad = Convert.ToInt32(fila.Cells[1].Value);
                float precio = Convert.ToSingle(fila.Cells[2].Value);

                total += cantidad * precio;
            }

            lblTotal.Text = "TOTAL: $" + total;
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvFactura.SelectedRows.Count == 0)
                return;

            DataGridViewRow fila = dgvFactura.SelectedRows[0];

            int cantidad = Convert.ToInt32(fila.Cells[1].Value);

            if (cantidad > 1)
                fila.Cells[1].Value = cantidad - 1;
            else
                dgvFactura.Rows.Remove(fila);

            ActualizarTotal();
        }

        private void btnFinalizar_Click(object sender, EventArgs e)
        {
            if (!VentasController.sesionActiva)
            {
                MessageBox.Show("Inicia sesión o crea cuenta para comprar");
                return;
            }

            if (dgvFactura.Rows.Count == 0)
            {
                MessageBox.Show("El carrito está vacío");
                return;
            }

            try
            {
                ventas.FinalizarCompra(idCliente);

                MessageBox.Show("Compra realizada con éxito");

                dgvFactura.Rows.Clear();
                ActualizarTotal();

                Sesion frm = new Sesion();
                frm.Show();
                this.Hide();
            }
            catch
            {
                MessageBox.Show("Error al finalizar compra");
            }
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            Maqueta frm = new Maqueta();
            frm.Show();
            this.Hide();
        }

        public int ObtenerCantidadProducto(string producto)
        {
            foreach (DataGridViewRow fila in dgvFactura.Rows)
            {
                if (fila.Cells[0].Value?.ToString() == producto)
                {
                    return Convert.ToInt32(fila.Cells[1].Value);
                }
            }
            return 0;
        }
    }
}