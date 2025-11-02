namespace Menu.meotodos_numericos
{
    partial class Raices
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Raices));
            this.btnVolv2 = new System.Windows.Forms.Button();
            this.BtnSecante = new System.Windows.Forms.Button();
            this.BtnNewton = new System.Windows.Forms.Button();
            this.Btnregula = new System.Windows.Forms.Button();
            this.Btnbolzano = new System.Windows.Forms.Button();
            this.lbltitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnVolv2
            // 
            this.btnVolv2.BackColor = System.Drawing.Color.Black;
            this.btnVolv2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolv2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnVolv2.Location = new System.Drawing.Point(440, 511);
            this.btnVolv2.Name = "btnVolv2";
            this.btnVolv2.Size = new System.Drawing.Size(220, 60);
            this.btnVolv2.TabIndex = 15;
            this.btnVolv2.Text = "Volver al menu";
            this.btnVolv2.UseVisualStyleBackColor = false;
            this.btnVolv2.Click += new System.EventHandler(this.btnVolv2_Click);
            // 
            // BtnSecante
            // 
            this.BtnSecante.BackColor = System.Drawing.Color.Black;
            this.BtnSecante.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSecante.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.BtnSecante.Location = new System.Drawing.Point(383, 425);
            this.BtnSecante.Name = "BtnSecante";
            this.BtnSecante.Size = new System.Drawing.Size(333, 63);
            this.BtnSecante.TabIndex = 14;
            this.BtnSecante.Text = "Secante\r\n";
            this.BtnSecante.UseVisualStyleBackColor = false;
            this.BtnSecante.Click += new System.EventHandler(this.BtnSecante_Click);
            // 
            // BtnNewton
            // 
            this.BtnNewton.BackColor = System.Drawing.Color.Black;
            this.BtnNewton.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnNewton.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.BtnNewton.Location = new System.Drawing.Point(383, 340);
            this.BtnNewton.Name = "BtnNewton";
            this.BtnNewton.Size = new System.Drawing.Size(333, 55);
            this.BtnNewton.TabIndex = 13;
            this.BtnNewton.Text = "Newton-Raphson";
            this.BtnNewton.UseVisualStyleBackColor = false;
            this.BtnNewton.Click += new System.EventHandler(this.BtnNewton_Click);
            // 
            // Btnregula
            // 
            this.Btnregula.BackColor = System.Drawing.Color.Black;
            this.Btnregula.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnregula.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Btnregula.Location = new System.Drawing.Point(383, 251);
            this.Btnregula.Name = "Btnregula";
            this.Btnregula.Size = new System.Drawing.Size(333, 57);
            this.Btnregula.TabIndex = 12;
            this.Btnregula.Text = "Regula Falsi\r\n";
            this.Btnregula.UseVisualStyleBackColor = false;
            this.Btnregula.Click += new System.EventHandler(this.Btnregula_Click);
            // 
            // Btnbolzano
            // 
            this.Btnbolzano.BackColor = System.Drawing.Color.Black;
            this.Btnbolzano.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnbolzano.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Btnbolzano.Location = new System.Drawing.Point(383, 157);
            this.Btnbolzano.Name = "Btnbolzano";
            this.Btnbolzano.Size = new System.Drawing.Size(333, 60);
            this.Btnbolzano.TabIndex = 11;
            this.Btnbolzano.Text = "Bolzano";
            this.Btnbolzano.UseVisualStyleBackColor = false;
            this.Btnbolzano.Click += new System.EventHandler(this.Btnbolzano_Click);
            // 
            // lbltitle
            // 
            this.lbltitle.AutoSize = true;
            this.lbltitle.BackColor = System.Drawing.Color.Black;
            this.lbltitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitle.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbltitle.Location = new System.Drawing.Point(195, 72);
            this.lbltitle.Name = "lbltitle";
            this.lbltitle.Size = new System.Drawing.Size(711, 54);
            this.lbltitle.TabIndex = 10;
            this.lbltitle.Text = "SELECCIONE UNA OPCION PORFAVOR.";
            // 
            // Raices
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1100, 614);
            this.Controls.Add(this.btnVolv2);
            this.Controls.Add(this.BtnSecante);
            this.Controls.Add(this.BtnNewton);
            this.Controls.Add(this.Btnregula);
            this.Controls.Add(this.Btnbolzano);
            this.Controls.Add(this.lbltitle);
            this.Name = "Raices";
            this.Text = "Raíces";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnVolv2;
        private System.Windows.Forms.Button BtnSecante;
        private System.Windows.Forms.Button BtnNewton;
        private System.Windows.Forms.Button Btnregula;
        private System.Windows.Forms.Button Btnbolzano;
        private System.Windows.Forms.Label lbltitle;
    }
}