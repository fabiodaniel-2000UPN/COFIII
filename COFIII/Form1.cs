using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace COFIII
{
    public partial class Form1 : Form

    {
        SqlConnection conexion = new SqlConnection(
    @"Server=.\SQLEXPRESS;Database=ConfiteriaDB;Trusted_Connection=True;");
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label_usu_Click(object sender, EventArgs e)
        {

        }

        private void label_contra_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Ingrese un usuario");
                textBox1.Focus();
                return;
            }

            if (textBox2.Text == "")
            {
                MessageBox.Show("Ingrese una contraseña");
                textBox2.Focus();
                return;
            }

            try
            {
                conexion.Open();

                string consulta = "SELECT COUNT(*) FROM Usuarios WHERE Usuario=@usuario AND Contrasena=@contrasena";

                SqlCommand comando = new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@usuario", textBox1.Text);
                comando.Parameters.AddWithValue("@contrasena", textBox2.Text);

                int resultado = (int)comando.ExecuteScalar();

                if (resultado > 0)
                {
                    FormMenuPrincipal menu = new FormMenuPrincipal();
                    menu.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }

                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
