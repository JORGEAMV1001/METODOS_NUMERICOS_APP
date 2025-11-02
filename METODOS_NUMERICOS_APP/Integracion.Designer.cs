namespace Menu.meotodos_numericos
{
    partial class Integracion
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Integracion));
            this.BtnVolv4 = new System.Windows.Forms.Button();
            this.Btnsimpson = new System.Windows.Forms.Button();
            this.Btntrapecio = new System.Windows.Forms.Button();
            this.Btnrectangulos = new System.Windows.Forms.Button();
            this.lbltitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // BtnVolv4
            // 
            this.BtnVolv4.BackColor = System.Drawing.Color.Black;
            this.BtnVolv4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnVolv4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.BtnVolv4.Location = new System.Drawing.Point(446, 481);
            this.BtnVolv4.Name = "BtnVolv4";
            this.BtnVolv4.Size = new System.Drawing.Size(203, 60);
            this.BtnVolv4.TabIndex = 26;
            this.BtnVolv4.Text = "Volver al menu";
            this.BtnVolv4.UseVisualStyleBackColor = false;
            this.BtnVolv4.Click += new System.EventHandler(this.BtnVolv4_Click);
            // 
            // Btnsimpson
            // 
            this.Btnsimpson.BackColor = System.Drawing.Color.Black;
            this.Btnsimpson.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnsimpson.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Btnsimpson.Location = new System.Drawing.Point(386, 386);
            this.Btnsimpson.Name = "Btnsimpson";
            this.Btnsimpson.Size = new System.Drawing.Size(333, 55);
            this.Btnsimpson.TabIndex = 25;
            this.Btnsimpson.Text = " Simpson 1/3 y 3/8";
            this.Btnsimpson.UseVisualStyleBackColor = false;
            this.Btnsimpson.Click += new System.EventHandler(this.Btnsimpson_Click);
            // 
            // Btntrapecio
            // 
            this.Btntrapecio.BackColor = System.Drawing.Color.Black;
            this.Btntrapecio.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btntrapecio.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Btntrapecio.Location = new System.Drawing.Point(386, 287);
            this.Btntrapecio.Name = "Btntrapecio";
            this.Btntrapecio.Size = new System.Drawing.Size(333, 57);
            this.Btntrapecio.TabIndex = 24;
            this.Btntrapecio.Text = "trapecio";
            this.Btntrapecio.UseVisualStyleBackColor = false;
            this.Btntrapecio.Click += new System.EventHandler(this.Btntrapecio_Click);
            // 
            // Btnrectangulos
            // 
            this.Btnrectangulos.BackColor = System.Drawing.Color.Black;
            this.Btnrectangulos.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnrectangulos.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Btnrectangulos.Location = new System.Drawing.Point(386, 190);
            this.Btnrectangulos.Name = "Btnrectangulos";
            this.Btnrectangulos.Size = new System.Drawing.Size(333, 60);
            this.Btnrectangulos.TabIndex = 23;
            this.Btnrectangulos.Text = "Rectángulos";
            this.Btnrectangulos.UseVisualStyleBackColor = false;
            this.Btnrectangulos.Click += new System.EventHandler(this.Btnrectangulos_Click);
            // 
            // lbltitle
            // 
            this.lbltitle.AutoSize = true;
            this.lbltitle.BackColor = System.Drawing.Color.Black;
            this.lbltitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitle.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbltitle.Location = new System.Drawing.Point(198, 61);
            this.lbltitle.Name = "lbltitle";
            this.lbltitle.Size = new System.Drawing.Size(711, 54);
            this.lbltitle.TabIndex = 22;
            this.lbltitle.Text = "SELECCIONE UNA OPCION PORFAVOR.";
            // 
            // Integracion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1107, 626);
            this.Controls.Add(this.BtnVolv4);
            this.Controls.Add(this.Btnsimpson);
            this.Controls.Add(this.Btntrapecio);
            this.Controls.Add(this.Btnrectangulos);
            this.Controls.Add(this.lbltitle);
            this.Name = "Integracion";
            this.Text = "Integración";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnVolv4;
        private System.Windows.Forms.Button Btnsimpson;
        private System.Windows.Forms.Button Btntrapecio;
        private System.Windows.Forms.Button Btnrectangulos;
        private System.Windows.Forms.Label lbltitle;
    }
}