namespace COFIII
{
    partial class FormMenuPrincipal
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
            this.label_welcome = new System.Windows.Forms.Label();
            this.button_registroventa = new System.Windows.Forms.Button();
            this.button_reportes = new System.Windows.Forms.Button();
            this.button_salir = new System.Windows.Forms.Button();
            this.button_inventario = new System.Windows.Forms.Button();
            this.button_ventashistorial = new System.Windows.Forms.Button();
            this.button_productos = new System.Windows.Forms.Button();
            this.button_clientes = new System.Windows.Forms.Button();
            this.button_caja = new System.Windows.Forms.Button();
            this.button_proveedores = new System.Windows.Forms.Button();
            this.button_configuracion = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label_welcome
            // 
            this.label_welcome.AutoSize = true;
            this.label_welcome.Location = new System.Drawing.Point(91, 37);
            this.label_welcome.Name = "label_welcome";
            this.label_welcome.Size = new System.Drawing.Size(62, 13);
            this.label_welcome.TabIndex = 0;
            this.label_welcome.Text = "WELCOME";
            this.label_welcome.Click += new System.EventHandler(this.label_welcome_Click);
            // 
            // button_registroventa
            // 
            this.button_registroventa.Location = new System.Drawing.Point(46, 112);
            this.button_registroventa.Name = "button_registroventa";
            this.button_registroventa.Size = new System.Drawing.Size(151, 38);
            this.button_registroventa.TabIndex = 1;
            this.button_registroventa.Text = "REGISTRO VENTA";
            this.button_registroventa.UseVisualStyleBackColor = true;
            this.button_registroventa.Click += new System.EventHandler(this.button_registroventa_Click);
            // 
            // button_reportes
            // 
            this.button_reportes.Location = new System.Drawing.Point(47, 342);
            this.button_reportes.Name = "button_reportes";
            this.button_reportes.Size = new System.Drawing.Size(150, 38);
            this.button_reportes.TabIndex = 2;
            this.button_reportes.Text = "REPORTES";
            this.button_reportes.UseVisualStyleBackColor = true;
            this.button_reportes.Click += new System.EventHandler(this.button_reportes_Click);
            // 
            // button_salir
            // 
            this.button_salir.BackColor = System.Drawing.SystemColors.ControlDark;
            this.button_salir.Location = new System.Drawing.Point(638, 400);
            this.button_salir.Name = "button_salir";
            this.button_salir.Size = new System.Drawing.Size(150, 38);
            this.button_salir.TabIndex = 3;
            this.button_salir.Text = "SALIR";
            this.button_salir.UseVisualStyleBackColor = false;
            this.button_salir.Click += new System.EventHandler(this.button_salir_Click);
            // 
            // button_inventario
            // 
            this.button_inventario.Location = new System.Drawing.Point(46, 280);
            this.button_inventario.Name = "button_inventario";
            this.button_inventario.Size = new System.Drawing.Size(151, 38);
            this.button_inventario.TabIndex = 4;
            this.button_inventario.Text = "INVENTARIO";
            this.button_inventario.UseVisualStyleBackColor = true;
            this.button_inventario.Click += new System.EventHandler(this.button_inventario_Click);
            // 
            // button_ventashistorial
            // 
            this.button_ventashistorial.Location = new System.Drawing.Point(46, 166);
            this.button_ventashistorial.Name = "button_ventashistorial";
            this.button_ventashistorial.Size = new System.Drawing.Size(151, 38);
            this.button_ventashistorial.TabIndex = 5;
            this.button_ventashistorial.Text = "VENTAS HISTORIAL";
            this.button_ventashistorial.UseVisualStyleBackColor = true;
            this.button_ventashistorial.Click += new System.EventHandler(this.button_ventashistorial_Click);
            // 
            // button_productos
            // 
            this.button_productos.Location = new System.Drawing.Point(46, 222);
            this.button_productos.Name = "button_productos";
            this.button_productos.Size = new System.Drawing.Size(151, 38);
            this.button_productos.TabIndex = 6;
            this.button_productos.Text = "PRODUCTOS";
            this.button_productos.UseVisualStyleBackColor = true;
            this.button_productos.Click += new System.EventHandler(this.button_productos_Click);
            // 
            // button_clientes
            // 
            this.button_clientes.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.button_clientes.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button_clientes.Location = new System.Drawing.Point(248, 342);
            this.button_clientes.Name = "button_clientes";
            this.button_clientes.Size = new System.Drawing.Size(151, 38);
            this.button_clientes.TabIndex = 7;
            this.button_clientes.Text = "CLIENTES";
            this.button_clientes.UseVisualStyleBackColor = false;
            this.button_clientes.Click += new System.EventHandler(this.button_clientes_Click);
            // 
            // button_caja
            // 
            this.button_caja.Location = new System.Drawing.Point(47, 400);
            this.button_caja.Name = "button_caja";
            this.button_caja.Size = new System.Drawing.Size(150, 38);
            this.button_caja.TabIndex = 8;
            this.button_caja.Text = "CAJA";
            this.button_caja.UseVisualStyleBackColor = true;
            this.button_caja.Click += new System.EventHandler(this.button_caja_Click);
            // 
            // button_proveedores
            // 
            this.button_proveedores.Location = new System.Drawing.Point(248, 400);
            this.button_proveedores.Name = "button_proveedores";
            this.button_proveedores.Size = new System.Drawing.Size(151, 38);
            this.button_proveedores.TabIndex = 9;
            this.button_proveedores.Text = "PROVEEDORES";
            this.button_proveedores.UseVisualStyleBackColor = true;
            this.button_proveedores.Click += new System.EventHandler(this.button_proveedores_Click);
            // 
            // button_configuracion
            // 
            this.button_configuracion.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.button_configuracion.Location = new System.Drawing.Point(675, 12);
            this.button_configuracion.Name = "button_configuracion";
            this.button_configuracion.Size = new System.Drawing.Size(113, 38);
            this.button_configuracion.TabIndex = 10;
            this.button_configuracion.Text = "CONFIGURACION";
            this.button_configuracion.UseVisualStyleBackColor = false;
            this.button_configuracion.Click += new System.EventHandler(this.button_configuracion_Click);
            // 
            // FormMenuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button_configuracion);
            this.Controls.Add(this.button_proveedores);
            this.Controls.Add(this.button_caja);
            this.Controls.Add(this.button_clientes);
            this.Controls.Add(this.button_productos);
            this.Controls.Add(this.button_ventashistorial);
            this.Controls.Add(this.button_inventario);
            this.Controls.Add(this.button_salir);
            this.Controls.Add(this.button_reportes);
            this.Controls.Add(this.button_registroventa);
            this.Controls.Add(this.label_welcome);
            this.Name = "FormMenuPrincipal";
            this.Text = "FormMenuPrincipal";
            this.Load += new System.EventHandler(this.FormMenuPrincipal_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_welcome;
        private System.Windows.Forms.Button button_registroventa;
        private System.Windows.Forms.Button button_reportes;
        private System.Windows.Forms.Button button_salir;
        private System.Windows.Forms.Button button_inventario;
        private System.Windows.Forms.Button button_ventashistorial;
        private System.Windows.Forms.Button button_productos;
        private System.Windows.Forms.Button button_clientes;
        private System.Windows.Forms.Button button_caja;
        private System.Windows.Forms.Button button_proveedores;
        private System.Windows.Forms.Button button_configuracion;
    }
}