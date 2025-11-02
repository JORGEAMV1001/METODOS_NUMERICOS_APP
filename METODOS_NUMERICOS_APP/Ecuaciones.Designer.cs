namespace Menu.meotodos_numericos
{
    partial class Ecuaciones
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Ecuaciones));
            this.lbltitle = new System.Windows.Forms.Label();
            this.Btncofact = new System.Windows.Forms.Button();
            this.Btninvgaus = new System.Windows.Forms.Button();
            this.Btnelimgaus = new System.Windows.Forms.Button();
            this.Btncram = new System.Windows.Forms.Button();
            this.btnVolv1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbltitle
            // 
            this.lbltitle.AutoSize = true;
            this.lbltitle.BackColor = System.Drawing.Color.Black;
            this.lbltitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitle.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbltitle.Location = new System.Drawing.Point(216, 75);
            this.lbltitle.Name = "lbltitle";
            this.lbltitle.Size = new System.Drawing.Size(711, 54);
            this.lbltitle.TabIndex = 1;
            this.lbltitle.Text = "SELECCIONE UNA OPCION PORFAVOR.";
            // 
            // Btncofact
            // 
            this.Btncofact.BackColor = System.Drawing.Color.Black;
            this.Btncofact.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btncofact.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Btncofact.Location = new System.Drawing.Point(404, 428);
            this.Btncofact.Name = "Btncofact";
            this.Btncofact.Size = new System.Drawing.Size(333, 63);
            this.Btncofact.TabIndex = 8;
            this.Btncofact.Text = "Inversa por cofactores";
            this.Btncofact.UseVisualStyleBackColor = false;
            this.Btncofact.Click += new System.EventHandler(this.Btncofact_Click);
            // 
            // Btninvgaus
            // 
            this.Btninvgaus.BackColor = System.Drawing.Color.Black;
            this.Btninvgaus.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btninvgaus.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Btninvgaus.Location = new System.Drawing.Point(404, 343);
            this.Btninvgaus.Name = "Btninvgaus";
            this.Btninvgaus.Size = new System.Drawing.Size(333, 55);
            this.Btninvgaus.TabIndex = 7;
            this.Btninvgaus.Text = "Inversa por Gauss-Jordan\r\n";
            this.Btninvgaus.UseVisualStyleBackColor = false;
            this.Btninvgaus.Click += new System.EventHandler(this.Btninvgaus_Click);
            // 
            // Btnelimgaus
            // 
            this.Btnelimgaus.BackColor = System.Drawing.Color.Black;
            this.Btnelimgaus.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnelimgaus.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Btnelimgaus.Location = new System.Drawing.Point(404, 254);
            this.Btnelimgaus.Name = "Btnelimgaus";
            this.Btnelimgaus.Size = new System.Drawing.Size(333, 57);
            this.Btnelimgaus.TabIndex = 6;
            this.Btnelimgaus.Text = "Eliminación de Gauss";
            this.Btnelimgaus.UseVisualStyleBackColor = false;
            this.Btnelimgaus.Click += new System.EventHandler(this.Btnelimgaus_Click);
            // 
            // Btncram
            // 
            this.Btncram.BackColor = System.Drawing.Color.Black;
            this.Btncram.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btncram.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Btncram.Location = new System.Drawing.Point(404, 160);
            this.Btncram.Name = "Btncram";
            this.Btncram.Size = new System.Drawing.Size(333, 60);
            this.Btncram.TabIndex = 5;
            this.Btncram.Text = "Cramer\r\n";
            this.Btncram.UseVisualStyleBackColor = false;
            this.Btncram.Click += new System.EventHandler(this.Btncram_Click);
            // 
            // btnVolv1
            // 
            this.btnVolv1.BackColor = System.Drawing.Color.Black;
            this.btnVolv1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolv1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnVolv1.Location = new System.Drawing.Point(446, 512);
            this.btnVolv1.Name = "btnVolv1";
            this.btnVolv1.Size = new System.Drawing.Size(254, 60);
            this.btnVolv1.TabIndex = 9;
            this.btnVolv1.Text = "Volver al menu";
            this.btnVolv1.UseVisualStyleBackColor = false;
            this.btnVolv1.Click += new System.EventHandler(this.btnVolv1_Click);
            // 
            // Ecuaciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1131, 608);
            this.Controls.Add(this.btnVolv1);
            this.Controls.Add(this.Btncofact);
            this.Controls.Add(this.Btninvgaus);
            this.Controls.Add(this.Btnelimgaus);
            this.Controls.Add(this.Btncram);
            this.Controls.Add(this.lbltitle);
            this.Name = "Ecuaciones";
            this.Text = "Ecuaciones";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbltitle;
        private System.Windows.Forms.Button Btncofact;
        private System.Windows.Forms.Button Btninvgaus;
        private System.Windows.Forms.Button Btnelimgaus;
        private System.Windows.Forms.Button Btncram;
        private System.Windows.Forms.Button btnVolv1;
    }
}