
using System;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace Electronica
{
    public partial class Sesion : Form
    {
        ClienteControl cliente = new ClienteControl();

        bool modoRegistro = false;
        bool sesionActiva = false;

        public Sesion()
        {
            InitializeComponent();

            button1.Click += button1_Click;
            button2.Click += button2_Click;

            textBox2.PasswordChar = '*';

            // BOTÓN OMITIR (puede ser button3 si lo agregas en diseño)
            // Si ya tienes botón, cámbialo al nombre correcto
            button3.Click += button3_Click;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (modoRegistro)
            {
                // VALIDACIONES REGISTRO
                if (textBox1.Text == "" || textBox2.Text == "" ||
                    textBox3.Text == "" || textBox4.Text == "")
                {
                    label7.Visible = true;
                    label7.Text = "Completa todos los campos";
                    return;
                }

                // EMAIL válido
                if (!Regex.IsMatch(textBox3.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    label7.Visible = true;
                    label7.Text = "Email no válido";
                    return;
                }

                // CONTRASEÑA segura
                if (textBox2.Text.Length < 6 ||
                    !Regex.IsMatch(textBox2.Text, @"[!@#$%^&*(),.?\":{ }|<>]"))
                {
                    label7.Visible = true;
                    label7.Text = "Contraseña débil";
                    return;
                }

                cliente.RegistrarCliente(textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text);

                modoRegistro = false;
                button1.Text = "INGRESAR";

                label5.Visible = false;
                label6.Visible = false;
                textBox3.Visible = false;
                textBox4.Visible = false;

                label7.Visible = true;
                label7.Text = "Cuenta creada";
                return;
            }

            // LOGIN
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                label7.Visible = true;
                label7.Text = "Completa los campos";
                return;
            }

            string rol = cliente.ValidarLogin(textBox1.Text, textBox2.Text);

            if (rol == "admin")
            {
                sesionActiva = true;
                Administrador frm = new Administrador();
                frm.Show();
                this.Hide();
            }
            else if (rol == "cliente")
            {
                sesionActiva = true;
                Maqueta frm = new Maqueta();
                frm.Show();
                this.Hide();
            }
            else
            {
                label7.Visible = true;
                label7.Text = "Datos incorrectos";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!modoRegistro)
            {
                modoRegistro = true;

                label5.Visible = true;
                label6.Visible = true;
                textBox3.Visible = true;
                textBox4.Visible = true;

                button1.Text = "CREAR CUENTA";
                button2.Text = "INICIAR SESION";

                label7.Visible = false;
            }
            else
            {
                modoRegistro = false;

                label5.Visible = false;
                label6.Visible = false;
                textBox3.Visible = false;
                textBox4.Visible = false;

                button1.Text = "INGRESAR";
                button2.Text = "CREAR CUENTA";

                label7.Visible = false;

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Maqueta frm = new Maqueta();
            frm.Show();
            this.Hide();
        }
    }
}
