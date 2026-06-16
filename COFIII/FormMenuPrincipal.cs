using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace COFIII
{
    public partial class FormMenuPrincipal : Form
    {
        public FormMenuPrincipal()
        {
            InitializeComponent();
        }

        private void FormMenuPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void label_welcome_Click(object sender, EventArgs e)
        {
         
        }

        private void button_registroventa_Click(object sender, EventArgs e)
        {
            Registrov registro = new Registrov();
            registro.Show();
            this.Hide();
        }

        private void button_ventashistorial_Click(object sender, EventArgs e)
        {

        }

        private void button_productos_Click(object sender, EventArgs e)
        {

        }

        private void button_inventario_Click(object sender, EventArgs e)
        {

        }

        private void button_reportes_Click(object sender, EventArgs e)
        {
            FormReportes reportes = new FormReportes();
            reportes.Show();
            this.Hide();
        }

        private void button_caja_Click(object sender, EventArgs e)
        {

        }

        private void button_clientes_Click(object sender, EventArgs e)
        {

        }

        private void button_proveedores_Click(object sender, EventArgs e)
        {

        }

        private void button_configuracion_Click(object sender, EventArgs e)
        {

        }

        private void button_salir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
