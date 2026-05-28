using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using System.IO;
using System.Drawing;
using System.Linq;
namespace Electronica
{
    
    public partial class Maqueta : Form
    {
        Producto productos = new Producto();
        VentasController ventas = new VentasController();
        public Maqueta()
        {
            InitializeComponent();
            lblTicket!.Click += AbrirTicket;
            btnTicket.Click += btnFactura_Click;
            ConfigurarVentana();
            CargarProductos();
            comboBox1.SelectedIndexChanged += FiltrarCategoria;
            textBox1.TextChanged += BuscarProductos;
            btnSalir.Click += btnSalir_Click;
            CargarCategorias();

        }

        private void btnFactura_Click(object? sender,EventArgs e)
        {
            if (FrmTicket.Instancia == null)
            {
                FrmTicket.Instancia = new FrmTicket();
            }
            FrmTicket.Instancia.Show();
            this.Hide();
        }
        private void AbrirTicket(object? sender,EventArgs e)
        {
            if (FrmTicket.Instancia == null)
                {
                FrmTicket.Instancia = new FrmTicket();
                }
            FrmTicket.Instancia.Show();
            this.Hide();
        }

        private void ConfigurarVentana()
        {
            this.Text = "Tienda Electronica";
            this.Size = new Size(700, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            flowProductos!.AutoScroll = true;
            flowProductos.WrapContents = true;
        }
        private FlowLayoutPanel? flowProductos;
        private void CargarProductos()
        {
            flowProductos!.Controls.Clear();

            var tabla =  productos.ObtenerProductos();

            Random random = new Random();

            var filas =
                tabla.AsEnumerable()
                .OrderBy(x => random.Next());

            foreach (DataRow fila in filas)
            {
                string nombre =
                    fila["nombre"]?.ToString() ?? "";

                string categoria =
                    fila["categoria"]?.ToString() ?? "";

                if (!nombre.ToLower().Contains(textBox1!.Text.ToLower()))
                {
                    continue;
                }

                if (comboBox1!.Text != "" && categoria != comboBox1.Text)
                {
                    continue;
                }
                int id = Convert.ToInt32(fila["id_producto"]);
                float precio = Convert.ToSingle(fila["precio"]);
                int stock = Convert.ToInt32(fila["stock"]);
                Image imagen = ObtenerImagen(nombre);
                CrearProducto(id,nombre,precio,stock,imagen);
            }
        }
        private Image ObtenerImagen(string nombre)
        {
            string nombreArchivo =nombre.ToLower().Replace(" ", "_");
            string ruta = Path.Combine(Application.StartupPath,"imagenes", nombreArchivo + ".png");
            if (File.Exists(ruta))
            {
                return Image.FromFile(ruta);
            }

            return new Bitmap(120, 100);
        }
        private void CrearProducto(int id,string nombre,float precio,int stock,Image imagen)
        {
            Panel panel =new Panel();
            panel.Width = 140;
            panel.Height = 220;
            panel.BorderStyle = BorderStyle.FixedSingle;
            PictureBox foto = new PictureBox();
            foto.Image = imagen;
            foto.SizeMode =  PictureBoxSizeMode.Zoom;
            foto.Width = 120;
            foto.Height = 100;
            foto.Top = 10;
            foto.Left = 10;
            Label lblNombre = new Label();
            lblNombre.Text = nombre;
            lblNombre.Top = 120;
            lblNombre.Left = 10;
            Label lblPrecio = new Label();
            lblPrecio.Text = "$" + precio;
            lblPrecio.Top = 145;
            lblPrecio.Left = 10;
            Button btnAgregar = new Button();
            btnAgregar.Text = "Agregar";
            btnAgregar.Width = 100;
            btnAgregar.Top = 175;
            btnAgregar.Left = 20;
            btnAgregar.BackColor =Color.Blue;
            btnAgregar.ForeColor =Color.White;
            btnAgregar.Click +=(s, e) =>
{
    if (FrmTicket.Instancia == null)
    {
        FrmTicket.Instancia = new FrmTicket();
    }
    int cantidadActual = FrmTicket.Instancia!.ObtenerCantidadProducto(nombre);
    if (cantidadActual >= stock)
    {
        MessageBox.Show("Cantidad no disponible");
        return;
    }
        FrmTicket.Instancia!.AgregarProducto(nombre,1,precio);
    MessageBox.Show("Producto agregado");
};
            panel.Controls.Add(foto);
            panel.Controls.Add(lblNombre);
            panel.Controls.Add(lblPrecio);
            panel.Controls.Add(btnAgregar);
                flowProductos!.Controls.Add( panel);
        }
        private void FiltrarCategoria(
    object? sender,
    EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                return;
            }

            flowProductos.Controls.Clear();

            string categoria =comboBox1.SelectedItem.ToString()!;
            var tabla = productos.ObtenerProductosPorCategoria(categoria);
            foreach (DataRow fila in tabla.Rows)
            {
                int id =Convert.ToInt32(fila["id_producto"]);
                string nombre = fila["nombre"].ToString()!;
                float precio = Convert.ToSingle(fila["precio"]);
                int stock = Convert.ToInt32(fila["stock"]);
;                Image imagen = ObtenerImagen(nombre);

                CrearProducto(id, nombre,precio,stock,imagen);
            }
        }
        private void CargarCategorias()
        {
            comboBox1!.Items.Clear();

            comboBox1.Items.Add("");
            var tabla =
                productos.ObtenerProductos();

            foreach (DataRow fila in tabla.Rows)
            {
                string categoria =
                    fila["categoria"]?.ToString() ?? "";

                if (!comboBox1.Items
                    .Contains(categoria))
                {
                    comboBox1.Items
                        .Add(categoria);
                }
            }
        }
        private void BuscarProductos(
    object? sender,
    EventArgs e)
        {
            flowProductos.Controls.Clear();

            string buscar =
                textBox1.Text.ToLower();

            var tabla =
                productos.ObtenerProductos();

            foreach (DataRow fila in tabla.Rows)
            {
                string nombre =
                    fila["nombre"]
                    .ToString()!;

                if (nombre.Contains(buscar))
                {
                    int id =
                        Convert.ToInt32(
                            fila["id_producto"]);

                    float precio =
                        Convert.ToSingle(
                            fila["precio"]);

                    Image imagen =
                        ObtenerImagen(nombre);
                }
            }
        }
        private void btnSalir_Click(
    object? sender,
    EventArgs e)
        {
            Sesion ventana =
                new Sesion();

            ventana.Show();

            this.Hide();
        }
        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(Maqueta));
            flowProductos = new FlowLayoutPanel();
            label1 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            comboBox1 = new ComboBox();
            label4 = new Label();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            lblTicket = new Button();
            btnTicket = new Button();
            btnSalir = new Button();
            panel1.SuspendLayout();
            ((ISupportInitialize)pictureBox1).BeginInit();
            ((ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // flowProductos
            // 
            flowProductos.Location = new Point(165, 261);
            flowProductos.Name = "flowProductos";
            flowProductos.Size = new Size(329, 196);
            flowProductos.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Sans Serif Collection", 26.2499962F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(205, -1);
            label1.Name = "label1";
            label1.Size = new Size(273, 86);
            label1.TabIndex = 1;
            label1.Text = "TIENDA";
            label1.Click += label1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(102, 11);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(180, 23);
            textBox1.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 15);
            label2.Name = "label2";
            label2.Size = new Size(97, 15);
            label2.TabIndex = 3;
            label2.Text = "Buscar Producto:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Sans Serif Collection", 26.2499962F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(103, 65);
            label3.Name = "label3";
            label3.Size = new Size(494, 86);
            label3.TabIndex = 4;
            label3.Text = "ELECTRONICA";
            // 
            // comboBox1
            // 
            comboBox1.BackColor = SystemColors.ScrollBar;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Audio", "Celulares", "Laptops", "Accesorios" });
            comboBox1.Location = new Point(167, 221);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(329, 23);
            comboBox1.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(170, 198);
            label4.Name = "label4";
            label4.Size = new Size(77, 17);
            label4.TabIndex = 7;
            label4.Text = "Categorias:";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientInactiveCaption;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textBox1);
            panel1.ForeColor = SystemColors.ControlText;
            panel1.Location = new Point(167, 146);
            panel1.Name = "panel1";
            panel1.Size = new Size(329, 43);
            panel1.TabIndex = 8;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 39);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImageLayout = ImageLayout.Center;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(169, -6);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(53, 50);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // lblTicket
            // 
            lblTicket.AutoSize = true;
            lblTicket.ForeColor = SystemColors.HotTrack;
            lblTicket.Location = new Point(551, 421);
            lblTicket.Name = "lblTicket";
            lblTicket.Size = new Size(75, 25);
            lblTicket.TabIndex = 9;
            lblTicket.Text = "Ver Factura";
            lblTicket.UseVisualStyleBackColor = true;
            lblTicket.Click += btnFactura_Click;
            // 
            // btnTicket
            // 
            btnTicket.Location = new Point(551, 375);
            btnTicket.Name = "btnTicket";
            btnTicket.Size = new Size(75, 23);
            btnTicket.TabIndex = 10;
            btnTicket.Text = "VER TICKET";
            btnTicket.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(42, 375);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 11;
            btnSalir.Text = "CERRAR SESION";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // Maqueta
            // 
            ClientSize = new Size(700, 490);
            Controls.Add(btnSalir);
            Controls.Add(btnTicket);
            Controls.Add(lblTicket);
            Controls.Add(pictureBox2);
            Controls.Add(panel1);
            Controls.Add(label4);
            Controls.Add(comboBox1);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(flowProductos);
            Name = "Maqueta";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((ISupportInitialize)pictureBox1).EndInit();
            ((ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        private Label? label1;
        private TextBox? textBox1;
        private Label? label2;

        private void label1_Click(object? sender, EventArgs e)
        {

        }

        private Label? label3;
        private ComboBox? comboBox1;

        private Label? label4;
        private Panel? panel1;
        private PictureBox? pictureBox1;
        private PictureBox? pictureBox2;
        private Button? lblTicket;
        private Button btnTicket;
        private Button btnSalir;
    }
}