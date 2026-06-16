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
    public partial class FormReportes : Form
    {
        SqlConnection conexion = new SqlConnection(
@"Server=.\SQLEXPRESS;Database=ConfiteriaDB;Trusted_Connection=True;");
        public FormReportes()
        {
            InitializeComponent();
        }

        private void FormReportes_Load(object sender, EventArgs e)
        {
            try
            {
                conexion.Open();

                string consulta = "SELECT * FROM Ventas";
                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexion);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                DATA_reportes.DataSource = tabla;
                conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void label_reportes_Click(object sender, EventArgs e)
        {

        }

        private void button_reporteventas_Click(object sender, EventArgs e)
        {

        }

        private void button_reporteclientes_Click(object sender, EventArgs e)
        {

        }

        private void button_reporteproductos_Click(object sender, EventArgs e)
        {

        }

        private void button_regresar_Click(object sender, EventArgs e)
        {
            FormMenuPrincipal menu = new FormMenuPrincipal();
            menu.Show();
            this.Close();
        }

        private void DATA_reportes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
