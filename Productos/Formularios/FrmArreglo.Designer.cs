namespace Productos.Formularios
{
    partial class FrmArreglo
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
            this.gbEdades = new System.Windows.Forms.GroupBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.lblPromedio = new System.Windows.Forms.Label();
            this.lbEdades = new System.Windows.Forms.ListBox();
            this.tbEdad = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.pbCapacidad = new System.Windows.Forms.ProgressBar();
            this.lblMayoresEdad = new System.Windows.Forms.Label();
            this.lblCantidadMenores = new System.Windows.Forms.Label();
            this.gbEdades.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbEdades
            // 
            this.gbEdades.Controls.Add(this.btnAgregar);
            this.gbEdades.Controls.Add(this.lblPromedio);
            this.gbEdades.Controls.Add(this.lbEdades);
            this.gbEdades.Controls.Add(this.tbEdad);
            this.gbEdades.Controls.Add(this.label1);
            this.gbEdades.Location = new System.Drawing.Point(12, 12);
            this.gbEdades.Name = "gbEdades";
            this.gbEdades.Size = new System.Drawing.Size(152, 327);
            this.gbEdades.TabIndex = 0;
            this.gbEdades.TabStop = false;
            this.gbEdades.Text = "Edades";
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(61, 54);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 23);
            this.btnAgregar.TabIndex = 1;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // lblPromedio
            // 
            this.lblPromedio.Location = new System.Drawing.Point(16, 276);
            this.lblPromedio.Name = "lblPromedio";
            this.lblPromedio.Size = new System.Drawing.Size(120, 23);
            this.lblPromedio.TabIndex = 3;
            this.lblPromedio.Text = "Promedio: 0";
            this.lblPromedio.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lbEdades
            // 
            this.lbEdades.FormattingEnabled = true;
            this.lbEdades.ItemHeight = 16;
            this.lbEdades.Location = new System.Drawing.Point(13, 96);
            this.lbEdades.Name = "lbEdades";
            this.lbEdades.Size = new System.Drawing.Size(120, 164);
            this.lbEdades.TabIndex = 2;
            // 
            // tbEdad
            // 
            this.tbEdad.Location = new System.Drawing.Point(64, 26);
            this.tbEdad.Name = "tbEdad";
            this.tbEdad.Size = new System.Drawing.Size(72, 22);
            this.tbEdad.TabIndex = 1;
            this.tbEdad.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.tbEdad.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tbEdad_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Edad:";
            // 
            // pbCapacidad
            // 
            this.pbCapacidad.Location = new System.Drawing.Point(181, 12);
            this.pbCapacidad.Name = "pbCapacidad";
            this.pbCapacidad.Size = new System.Drawing.Size(301, 43);
            this.pbCapacidad.TabIndex = 1;
            // 
            // lblMayoresEdad
            // 
            this.lblMayoresEdad.AutoSize = true;
            this.lblMayoresEdad.Location = new System.Drawing.Point(178, 83);
            this.lblMayoresEdad.Name = "lblMayoresEdad";
            this.lblMayoresEdad.Size = new System.Drawing.Size(203, 16);
            this.lblMayoresEdad.TabIndex = 2;
            this.lblMayoresEdad.Text = "Cantidad de Mayores de edad: 0";
            // 
            // lblCantidadMenores
            // 
            this.lblCantidadMenores.AutoSize = true;
            this.lblCantidadMenores.Location = new System.Drawing.Point(178, 156);
            this.lblCantidadMenores.Name = "lblCantidadMenores";
            this.lblCantidadMenores.Size = new System.Drawing.Size(203, 16);
            this.lblCantidadMenores.TabIndex = 3;
            this.lblCantidadMenores.Text = "Cantidad de Menores de edad: 0";
            // 
            // FrmArreglo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(503, 351);
            this.Controls.Add(this.lblCantidadMenores);
            this.Controls.Add(this.lblMayoresEdad);
            this.Controls.Add(this.pbCapacidad);
            this.Controls.Add(this.gbEdades);
            this.Name = "FrmArreglo";
            this.Text = "Arreglo";
            this.Load += new System.EventHandler(this.FrmArreglo_Load);
            this.gbEdades.ResumeLayout(false);
            this.gbEdades.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbEdades;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lbEdades;
        private System.Windows.Forms.TextBox tbEdad;
        private System.Windows.Forms.Label lblPromedio;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.ProgressBar pbCapacidad;
        private System.Windows.Forms.Label lblMayoresEdad;
        private System.Windows.Forms.Label lblCantidadMenores;
    }
}