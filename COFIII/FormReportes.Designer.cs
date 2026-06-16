namespace COFIII
{
    partial class FormReportes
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
            this.label_reportes = new System.Windows.Forms.Label();
            this.button_reporteventas = new System.Windows.Forms.Button();
            this.button_reporteproductos = new System.Windows.Forms.Button();
            this.button_reporteclientes = new System.Windows.Forms.Button();
            this.button_regresar = new System.Windows.Forms.Button();
            this.DATA_reportes = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.DATA_reportes)).BeginInit();
            this.SuspendLayout();
            // 
            // label_reportes
            // 
            this.label_reportes.AutoSize = true;
            this.label_reportes.Location = new System.Drawing.Point(66, 40);
            this.label_reportes.Name = "label_reportes";
            this.label_reportes.Size = new System.Drawing.Size(66, 13);
            this.label_reportes.TabIndex = 0;
            this.label_reportes.Text = "REPORTES";
            this.label_reportes.Click += new System.EventHandler(this.label_reportes_Click);
            // 
            // button_reporteventas
            // 
            this.button_reporteventas.Location = new System.Drawing.Point(23, 91);
            this.button_reporteventas.Name = "button_reporteventas";
            this.button_reporteventas.Size = new System.Drawing.Size(156, 48);
            this.button_reporteventas.TabIndex = 1;
            this.button_reporteventas.Text = "REPORTE VENTAS";
            this.button_reporteventas.UseVisualStyleBackColor = true;
            this.button_reporteventas.Click += new System.EventHandler(this.button_reporteventas_Click);
            // 
            // button_reporteproductos
            // 
            this.button_reporteproductos.Location = new System.Drawing.Point(23, 240);
            this.button_reporteproductos.Name = "button_reporteproductos";
            this.button_reporteproductos.Size = new System.Drawing.Size(156, 48);
            this.button_reporteproductos.TabIndex = 2;
            this.button_reporteproductos.Text = "REPORTE PRODUCTOS";
            this.button_reporteproductos.UseVisualStyleBackColor = true;
            this.button_reporteproductos.Click += new System.EventHandler(this.button_reporteproductos_Click);
            // 
            // button_reporteclientes
            // 
            this.button_reporteclientes.Location = new System.Drawing.Point(23, 164);
            this.button_reporteclientes.Name = "button_reporteclientes";
            this.button_reporteclientes.Size = new System.Drawing.Size(156, 48);
            this.button_reporteclientes.TabIndex = 3;
            this.button_reporteclientes.Text = "REPORTE CLIENTES";
            this.button_reporteclientes.UseVisualStyleBackColor = true;
            this.button_reporteclientes.Click += new System.EventHandler(this.button_reporteclientes_Click);
            // 
            // button_regresar
            // 
            this.button_regresar.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.button_regresar.Location = new System.Drawing.Point(12, 396);
            this.button_regresar.Name = "button_regresar";
            this.button_regresar.Size = new System.Drawing.Size(72, 42);
            this.button_regresar.TabIndex = 4;
            this.button_regresar.Text = "Regresar";
            this.button_regresar.UseVisualStyleBackColor = false;
            this.button_regresar.Click += new System.EventHandler(this.button_regresar_Click);
            // 
            // DATA_reportes
            // 
            this.DATA_reportes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DATA_reportes.Location = new System.Drawing.Point(357, 16);
            this.DATA_reportes.Name = "DATA_reportes";
            this.DATA_reportes.Size = new System.Drawing.Size(422, 421);
            this.DATA_reportes.TabIndex = 5;
            this.DATA_reportes.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DATA_reportes_CellContentClick);
            // 
            // FormReportes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.DATA_reportes);
            this.Controls.Add(this.button_regresar);
            this.Controls.Add(this.button_reporteclientes);
            this.Controls.Add(this.button_reporteproductos);
            this.Controls.Add(this.button_reporteventas);
            this.Controls.Add(this.label_reportes);
            this.Name = "FormReportes";
            this.Text = "FormReportes";
            this.Load += new System.EventHandler(this.FormReportes_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DATA_reportes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_reportes;
        private System.Windows.Forms.Button button_reporteventas;
        private System.Windows.Forms.Button button_reporteproductos;
        private System.Windows.Forms.Button button_reporteclientes;
        private System.Windows.Forms.Button button_regresar;
        private System.Windows.Forms.DataGridView DATA_reportes;
    }
}