namespace METODOS_NUMERICOSAPP1._0
{
    partial class Menu
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            this.Btnintegracion = new System.Windows.Forms.Button();
            this.Btnderivacion = new System.Windows.Forms.Button();
            this.Btnraices = new System.Windows.Forms.Button();
            this.Btnsistemas = new System.Windows.Forms.Button();
            this.lbltitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Btnintegracion
            // 
            this.Btnintegracion.BackColor = System.Drawing.Color.Black;
            this.Btnintegracion.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnintegracion.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Btnintegracion.Location = new System.Drawing.Point(481, 482);
            this.Btnintegracion.Name = "Btnintegracion";
            this.Btnintegracion.Size = new System.Drawing.Size(333, 71);
            this.Btnintegracion.TabIndex = 9;
            this.Btnintegracion.Text = "Integración numérica";
            this.Btnintegracion.UseVisualStyleBackColor = false;
            this.Btnintegracion.Click += new System.EventHandler(this.Btnintegracion_Click);
            // 
            // Btnderivacion
            // 
            this.Btnderivacion.BackColor = System.Drawing.Color.Black;
            this.Btnderivacion.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnderivacion.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Btnderivacion.Location = new System.Drawing.Point(481, 376);
            this.Btnderivacion.Name = "Btnderivacion";
            this.Btnderivacion.Size = new System.Drawing.Size(333, 67);
            this.Btnderivacion.TabIndex = 8;
            this.Btnderivacion.Text = "Derivación numérica";
            this.Btnderivacion.UseVisualStyleBackColor = false;
            this.Btnderivacion.Click += new System.EventHandler(this.Btnderivacion_Click);
            // 
            // Btnraices
            // 
            this.Btnraices.BackColor = System.Drawing.Color.Black;
            this.Btnraices.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnraices.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Btnraices.Location = new System.Drawing.Point(481, 268);
            this.Btnraices.Name = "Btnraices";
            this.Btnraices.Size = new System.Drawing.Size(333, 71);
            this.Btnraices.TabIndex = 7;
            this.Btnraices.Text = "Raíces de polinomios";
            this.Btnraices.UseVisualStyleBackColor = false;
            this.Btnraices.Click += new System.EventHandler(this.Btnraices_Click);
            // 
            // Btnsistemas
            // 
            this.Btnsistemas.BackColor = System.Drawing.Color.Black;
            this.Btnsistemas.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnsistemas.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Btnsistemas.Location = new System.Drawing.Point(481, 159);
            this.Btnsistemas.Name = "Btnsistemas";
            this.Btnsistemas.Size = new System.Drawing.Size(333, 71);
            this.Btnsistemas.TabIndex = 6;
            this.Btnsistemas.Text = " Sistemas de ecuaciones lineales\r\n";
            this.Btnsistemas.UseVisualStyleBackColor = false;
            this.Btnsistemas.Click += new System.EventHandler(this.Btnsistemas_Click);
            // 
            // lbltitle
            // 
            this.lbltitle.AutoSize = true;
            this.lbltitle.BackColor = System.Drawing.Color.Black;
            this.lbltitle.Font = new System.Drawing.Font("Algerian", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitle.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbltitle.Location = new System.Drawing.Point(287, 75);
            this.lbltitle.Name = "lbltitle";
            this.lbltitle.Size = new System.Drawing.Size(694, 45);
            this.lbltitle.TabIndex = 5;
            this.lbltitle.Text = "BIENVENIDO A METODOS NUMERICOS \r\n";
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1276, 598);
            this.Controls.Add(this.Btnintegracion);
            this.Controls.Add(this.Btnderivacion);
            this.Controls.Add(this.Btnraices);
            this.Controls.Add(this.Btnsistemas);
            this.Controls.Add(this.lbltitle);
            this.Name = "Menu";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Btnintegracion;
        private System.Windows.Forms.Button Btnderivacion;
        private System.Windows.Forms.Button Btnraices;
        private System.Windows.Forms.Button Btnsistemas;
        private System.Windows.Forms.Label lbltitle;
    }
}

