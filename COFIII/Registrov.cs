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
    public partial class Registrov : Form
    {
        SqlConnection conexion = new SqlConnection(
@"Server=.\SQLEXPRESS;Database=ConfiteriaDB;Trusted_Connection=True;");
        public Registrov()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Registrov_Load(object sender, EventArgs e)
        {

        }

        private void label_registroventas_Click(object sender, EventArgs e)
        {

        }

        private void label_datosventas_Click(object sender, EventArgs e)
        {

        }

        private void label_fecha_Click(object sender, EventArgs e)
        {

        }

        private void label_vendedor_Click(object sender, EventArgs e)
        {

        }

        private void label_cliente_Click(object sender, EventArgs e)
        {

        }

        private void textBox_1f_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_2v_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_3c_TextChanged(object sender, EventArgs e)
        {

        }

        private void label_producto1_Click(object sender, EventArgs e)
        {

        }

        private void label_producto2_Click(object sender, EventArgs e)
        {

        }

        private void label_cantidad_Click(object sender, EventArgs e)
        {

        }

        private void label_precio_Click(object sender, EventArgs e)
        {

        }

        private void textBox_4p_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_5c_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox_6p_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_registrar_Click(object sender, EventArgs e)
        {
            double cantidad = Convert.ToDouble(textBox_5c.Text);
            double precio = Convert.ToDouble(textBox_6p.Text);

            double subtotal = cantidad * precio;

            dataGridView1.Rows.Add(
                textBox_4p.Text,
                cantidad,
                precio,
                subtotal
            );

            double total = 0;

            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                if (fila.Cells[3].Value != null)
                {
                    total += Convert.ToDouble(fila.Cells[3].Value);
                }
            }

            textBox_s000.Text = "S/ " + total.ToString("0.00");

            textBox_4p.Clear();
            textBox_5c.Clear();
            textBox_6p.Clear();
            textBox_4p.Focus();

        }

        private void button_cancelar_Click(object sender, EventArgs e)
        {
            textBox_1f.Clear();
            textBox_2v.Clear();
            textBox_3c.Clear();
            textBox_4p.Clear();
            textBox_5c.Clear();
            textBox_6p.Clear();

        }

        private void label_total_Click(object sender, EventArgs e)
        {

        }

        private void textBox_s000_TextChanged(object sender, EventArgs e)
        {

        }

        private void button_regresar_Click(object sender, EventArgs e)
        {
            FormMenuPrincipal menu = new FormMenuPrincipal();
            menu.Show();
            this.Close();
        }

        private void button_finalizarventa_Click(object sender, EventArgs e)
        {
            try
            {
                conexion.Open();

                string consulta = @"INSERT INTO Ventas
                           (Fecha, Vendedor, Cliente, Total)
                           VALUES
                           (@fecha, @vendedor, @cliente, @total)";

                SqlCommand comando = new SqlCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@fecha", textBox_1f.Text);
                comando.Parameters.AddWithValue("@vendedor", textBox_2v.Text);
                comando.Parameters.AddWithValue("@cliente", textBox_3c.Text);

                double total = Convert.ToDouble(
                    textBox_s000.Text.Replace("S/ ", "")
                );

                comando.Parameters.AddWithValue("@total", total);

                comando.ExecuteNonQuery();

                MessageBox.Show("Venta guardada correctamente");

                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
