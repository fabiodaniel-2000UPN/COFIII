namespace COFIII
{
    partial class Registrov
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label_registroventas = new System.Windows.Forms.Label();
            this.label_datosventas = new System.Windows.Forms.Label();
            this.label_producto1 = new System.Windows.Forms.Label();
            this.button_regresar = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Producto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Cantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Subtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label_fecha = new System.Windows.Forms.Label();
            this.label_vendedor = new System.Windows.Forms.Label();
            this.label_cliente = new System.Windows.Forms.Label();
            this.label_producto2 = new System.Windows.Forms.Label();
            this.label_cantidad = new System.Windows.Forms.Label();
            this.label_precio = new System.Windows.Forms.Label();
            this.textBox_1f = new System.Windows.Forms.TextBox();
            this.textBox_2v = new System.Windows.Forms.TextBox();
            this.textBox_3c = new System.Windows.Forms.TextBox();
            this.textBox_4p = new System.Windows.Forms.TextBox();
            this.textBox_5c = new System.Windows.Forms.TextBox();
            this.textBox_6p = new System.Windows.Forms.TextBox();
            this.button_registrar = new System.Windows.Forms.Button();
            this.button_cancelar = new System.Windows.Forms.Button();
            this.label_total = new System.Windows.Forms.Label();
            this.textBox_s000 = new System.Windows.Forms.TextBox();
            this.button_finalizarventa = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label_registroventas
            // 
            this.label_registroventas.AutoSize = true;
            this.label_registroventas.Location = new System.Drawing.Point(67, 9);
            this.label_registroventas.Name = "label_registroventas";
            this.label_registroventas.Size = new System.Drawing.Size(127, 13);
            this.label_registroventas.TabIndex = 0;
            this.label_registroventas.Text = "REGISTRO DE VENTAS";
            this.label_registroventas.Click += new System.EventHandler(this.label_registroventas_Click);
            // 
            // label_datosventas
            // 
            this.label_datosventas.AutoSize = true;
            this.label_datosventas.Location = new System.Drawing.Point(23, 41);
            this.label_datosventas.Name = "label_datosventas";
            this.label_datosventas.Size = new System.Drawing.Size(86, 13);
            this.label_datosventas.TabIndex = 1;
            this.label_datosventas.Text = "DATOS VENTA:";
            this.label_datosventas.Click += new System.EventHandler(this.label_datosventas_Click);
            // 
            // label_producto1
            // 
            this.label_producto1.AutoSize = true;
            this.label_producto1.Location = new System.Drawing.Point(278, 41);
            this.label_producto1.Name = "label_producto1";
            this.label_producto1.Size = new System.Drawing.Size(71, 13);
            this.label_producto1.TabIndex = 2;
            this.label_producto1.Text = "PRODUCTO:";
            this.label_producto1.Click += new System.EventHandler(this.label_producto1_Click);
            // 
            // button_regresar
            // 
            this.button_regresar.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.button_regresar.Location = new System.Drawing.Point(703, 406);
            this.button_regresar.Name = "button_regresar";
            this.button_regresar.Size = new System.Drawing.Size(85, 32);
            this.button_regresar.TabIndex = 3;
            this.button_regresar.Text = "Regresar";
            this.button_regresar.UseVisualStyleBackColor = false;
            this.button_regresar.Click += new System.EventHandler(this.button_regresar_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Producto,
            this.Cantidad,
            this.Precio,
            this.Subtotal});
            this.dataGridView1.Location = new System.Drawing.Point(38, 200);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(513, 158);
            this.dataGridView1.TabIndex = 4;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Producto
            // 
            this.Producto.HeaderText = "Producto";
            this.Producto.Name = "Producto";
            // 
            // Cantidad
            // 
            this.Cantidad.HeaderText = "Cantidad";
            this.Cantidad.Name = "Cantidad";
            // 
            // Precio
            // 
            this.Precio.HeaderText = "Precio";
            this.Precio.Name = "Precio";
            // 
            // Subtotal
            // 
            this.Subtotal.HeaderText = "Subtotal";
            this.Subtotal.Name = "Subtotal";
            // 
            // label_fecha
            // 
            this.label_fecha.AutoSize = true;
            this.label_fecha.Location = new System.Drawing.Point(69, 63);
            this.label_fecha.Name = "label_fecha";
            this.label_fecha.Size = new System.Drawing.Size(40, 13);
            this.label_fecha.TabIndex = 5;
            this.label_fecha.Text = "Fecha:";
            this.label_fecha.Click += new System.EventHandler(this.label_fecha_Click);
            // 
            // label_vendedor
            // 
            this.label_vendedor.AutoSize = true;
            this.label_vendedor.Location = new System.Drawing.Point(53, 87);
            this.label_vendedor.Name = "label_vendedor";
            this.label_vendedor.Size = new System.Drawing.Size(56, 13);
            this.label_vendedor.TabIndex = 6;
            this.label_vendedor.Text = "Vendedor:";
            this.label_vendedor.Click += new System.EventHandler(this.label_vendedor_Click);
            // 
            // label_cliente
            // 
            this.label_cliente.AutoSize = true;
            this.label_cliente.Location = new System.Drawing.Point(67, 111);
            this.label_cliente.Name = "label_cliente";
            this.label_cliente.Size = new System.Drawing.Size(42, 13);
            this.label_cliente.TabIndex = 7;
            this.label_cliente.Text = "Cliente:";
            this.label_cliente.Click += new System.EventHandler(this.label_cliente_Click);
            // 
            // label_producto2
            // 
            this.label_producto2.AutoSize = true;
            this.label_producto2.Location = new System.Drawing.Point(296, 63);
            this.label_producto2.Name = "label_producto2";
            this.label_producto2.Size = new System.Drawing.Size(53, 13);
            this.label_producto2.TabIndex = 8;
            this.label_producto2.Text = "Producto:";
            this.label_producto2.Click += new System.EventHandler(this.label_producto2_Click);
            // 
            // label_cantidad
            // 
            this.label_cantidad.AutoSize = true;
            this.label_cantidad.Location = new System.Drawing.Point(297, 87);
            this.label_cantidad.Name = "label_cantidad";
            this.label_cantidad.Size = new System.Drawing.Size(52, 13);
            this.label_cantidad.TabIndex = 9;
            this.label_cantidad.Text = "Cantidad:";
            this.label_cantidad.Click += new System.EventHandler(this.label_cantidad_Click);
            // 
            // label_precio
            // 
            this.label_precio.AutoSize = true;
            this.label_precio.Location = new System.Drawing.Point(308, 111);
            this.label_precio.Name = "label_precio";
            this.label_precio.Size = new System.Drawing.Size(40, 13);
            this.label_precio.TabIndex = 10;
            this.label_precio.Text = "Precio:";
            this.label_precio.Click += new System.EventHandler(this.label_precio_Click);
            // 
            // textBox_1f
            // 
            this.textBox_1f.Location = new System.Drawing.Point(115, 60);
            this.textBox_1f.Name = "textBox_1f";
            this.textBox_1f.Size = new System.Drawing.Size(121, 20);
            this.textBox_1f.TabIndex = 11;
            this.textBox_1f.TextChanged += new System.EventHandler(this.textBox_1f_TextChanged);
            // 
            // textBox_2v
            // 
            this.textBox_2v.Location = new System.Drawing.Point(115, 84);
            this.textBox_2v.Name = "textBox_2v";
            this.textBox_2v.Size = new System.Drawing.Size(121, 20);
            this.textBox_2v.TabIndex = 12;
            this.textBox_2v.TextChanged += new System.EventHandler(this.textBox_2v_TextChanged);
            // 
            // textBox_3c
            // 
            this.textBox_3c.Location = new System.Drawing.Point(115, 108);
            this.textBox_3c.Name = "textBox_3c";
            this.textBox_3c.Size = new System.Drawing.Size(121, 20);
            this.textBox_3c.TabIndex = 13;
            this.textBox_3c.TextChanged += new System.EventHandler(this.textBox_3c_TextChanged);
            // 
            // textBox_4p
            // 
            this.textBox_4p.Location = new System.Drawing.Point(355, 60);
            this.textBox_4p.Name = "textBox_4p";
            this.textBox_4p.Size = new System.Drawing.Size(121, 20);
            this.textBox_4p.TabIndex = 14;
            this.textBox_4p.TextChanged += new System.EventHandler(this.textBox_4p_TextChanged);
            // 
            // textBox_5c
            // 
            this.textBox_5c.Location = new System.Drawing.Point(355, 84);
            this.textBox_5c.Name = "textBox_5c";
            this.textBox_5c.Size = new System.Drawing.Size(121, 20);
            this.textBox_5c.TabIndex = 15;
            this.textBox_5c.TextChanged += new System.EventHandler(this.textBox_5c_TextChanged);
            // 
            // textBox_6p
            // 
            this.textBox_6p.Location = new System.Drawing.Point(355, 108);
            this.textBox_6p.Name = "textBox_6p";
            this.textBox_6p.Size = new System.Drawing.Size(121, 20);
            this.textBox_6p.TabIndex = 16;
            this.textBox_6p.TextChanged += new System.EventHandler(this.textBox_6p_TextChanged);
            // 
            // button_registrar
            // 
            this.button_registrar.Location = new System.Drawing.Point(593, 63);
            this.button_registrar.Name = "button_registrar";
            this.button_registrar.Size = new System.Drawing.Size(101, 29);
            this.button_registrar.TabIndex = 17;
            this.button_registrar.Text = "Registrar";
            this.button_registrar.UseVisualStyleBackColor = true;
            this.button_registrar.Click += new System.EventHandler(this.button_registrar_Click);
            // 
            // button_cancelar
            // 
            this.button_cancelar.Location = new System.Drawing.Point(593, 102);
            this.button_cancelar.Name = "button_cancelar";
            this.button_cancelar.Size = new System.Drawing.Size(101, 29);
            this.button_cancelar.TabIndex = 18;
            this.button_cancelar.Text = "Cancelar";
            this.button_cancelar.UseVisualStyleBackColor = true;
            this.button_cancelar.Click += new System.EventHandler(this.button_cancelar_Click);
            // 
            // label_total
            // 
            this.label_total.AutoSize = true;
            this.label_total.Location = new System.Drawing.Point(626, 210);
            this.label_total.Name = "label_total";
            this.label_total.Size = new System.Drawing.Size(34, 13);
            this.label_total.TabIndex = 19;
            this.label_total.Text = "Total:";
            this.label_total.Click += new System.EventHandler(this.label_total_Click);
            // 
            // textBox_s000
            // 
            this.textBox_s000.Location = new System.Drawing.Point(657, 207);
            this.textBox_s000.Name = "textBox_s000";
            this.textBox_s000.ReadOnly = true;
            this.textBox_s000.Size = new System.Drawing.Size(81, 20);
            this.textBox_s000.TabIndex = 20;
            this.textBox_s000.Text = "S/ 0.00";
            this.textBox_s000.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.textBox_s000.TextChanged += new System.EventHandler(this.textBox_s000_TextChanged);
            // 
            // button_finalizarventa
            // 
            this.button_finalizarventa.BackColor = System.Drawing.SystemColors.Highlight;
            this.button_finalizarventa.Location = new System.Drawing.Point(42, 392);
            this.button_finalizarventa.Name = "button_finalizarventa";
            this.button_finalizarventa.Size = new System.Drawing.Size(179, 31);
            this.button_finalizarventa.TabIndex = 21;
            this.button_finalizarventa.Text = "Finalizar venta";
            this.button_finalizarventa.UseVisualStyleBackColor = false;
            this.button_finalizarventa.Click += new System.EventHandler(this.button_finalizarventa_Click);
            // 
            // Registrov
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button_finalizarventa);
            this.Controls.Add(this.textBox_s000);
            this.Controls.Add(this.label_total);
            this.Controls.Add(this.button_cancelar);
            this.Controls.Add(this.button_registrar);
            this.Controls.Add(this.textBox_6p);
            this.Controls.Add(this.textBox_5c);
            this.Controls.Add(this.textBox_4p);
            this.Controls.Add(this.textBox_3c);
            this.Controls.Add(this.textBox_2v);
            this.Controls.Add(this.textBox_1f);
            this.Controls.Add(this.label_precio);
            this.Controls.Add(this.label_cantidad);
            this.Controls.Add(this.label_producto2);
            this.Controls.Add(this.label_cliente);
            this.Controls.Add(this.label_vendedor);
            this.Controls.Add(this.label_fecha);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.button_regresar);
            this.Controls.Add(this.label_producto1);
            this.Controls.Add(this.label_datosventas);
            this.Controls.Add(this.label_registroventas);
            this.Name = "Registrov";
            this.Text = "Registrov";
            this.Load += new System.EventHandler(this.Registrov_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_registroventas;
        private System.Windows.Forms.Label label_datosventas;
        private System.Windows.Forms.Label label_producto1;
        private System.Windows.Forms.Button button_regresar;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label_fecha;
        private System.Windows.Forms.Label label_vendedor;
        private System.Windows.Forms.Label label_cliente;
        private System.Windows.Forms.Label label_producto2;
        private System.Windows.Forms.Label label_cantidad;
        private System.Windows.Forms.Label label_precio;
        private System.Windows.Forms.TextBox textBox_1f;
        private System.Windows.Forms.TextBox textBox_2v;
        private System.Windows.Forms.TextBox textBox_3c;
        private System.Windows.Forms.TextBox textBox_4p;
        private System.Windows.Forms.TextBox textBox_5c;
        private System.Windows.Forms.TextBox textBox_6p;
        private System.Windows.Forms.DataGridViewTextBoxColumn Producto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Cantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Precio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Subtotal;
        private System.Windows.Forms.Button button_registrar;
        private System.Windows.Forms.Button button_cancelar;
        private System.Windows.Forms.Label label_total;
        private System.Windows.Forms.TextBox textBox_s000;
        private System.Windows.Forms.Button button_finalizarventa;
    }
}