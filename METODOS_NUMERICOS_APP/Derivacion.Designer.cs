namespace Menu.meotodos_numericos
{
    partial class Derivacion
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Derivacion));
            this.BtnVolv3 = new System.Windows.Forms.Button();
            this.BtnOrden = new System.Windows.Forms.Button();
            this.BtnCentradas = new System.Windows.Forms.Button();
            this.Btnfórmulas = new System.Windows.Forms.Button();
            this.lbltitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // BtnVolv3
            // 
            this.BtnVolv3.BackColor = System.Drawing.Color.Black;
            this.BtnVolv3.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnVolv3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.BtnVolv3.Location = new System.Drawing.Point(442, 469);
            this.BtnVolv3.Name = "BtnVolv3";
            this.BtnVolv3.Size = new System.Drawing.Size(210, 60);
            this.BtnVolv3.TabIndex = 21;
            this.BtnVolv3.Text = "Volver al menu";
            this.BtnVolv3.UseVisualStyleBackColor = false;
            this.BtnVolv3.Click += new System.EventHandler(this.BtnVolv3_Click);
            // 
            // BtnOrden
            // 
            this.BtnOrden.BackColor = System.Drawing.Color.Black;
            this.BtnOrden.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnOrden.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.BtnOrden.Location = new System.Drawing.Point(382, 374);
            this.BtnOrden.Name = "BtnOrden";
            this.BtnOrden.Size = new System.Drawing.Size(333, 55);
            this.BtnOrden.TabIndex = 19;
            this.BtnOrden.Text = "Orden superior";
            this.BtnOrden.UseVisualStyleBackColor = false;
            this.BtnOrden.Click += new System.EventHandler(this.BtnOrden_Click);
            // 
            // BtnCentradas
            // 
            this.BtnCentradas.BackColor = System.Drawing.Color.Black;
            this.BtnCentradas.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCentradas.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.BtnCentradas.Location = new System.Drawing.Point(382, 275);
            this.BtnCentradas.Name = "BtnCentradas";
            this.BtnCentradas.Size = new System.Drawing.Size(333, 57);
            this.BtnCentradas.TabIndex = 18;
            this.BtnCentradas.Text = "Centradas";
            this.BtnCentradas.UseVisualStyleBackColor = false;
            this.BtnCentradas.Click += new System.EventHandler(this.BtnCentradas_Click);
            // 
            // Btnfórmulas
            // 
            this.Btnfórmulas.BackColor = System.Drawing.Color.Black;
            this.Btnfórmulas.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btnfórmulas.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.Btnfórmulas.Location = new System.Drawing.Point(382, 178);
            this.Btnfórmulas.Name = "Btnfórmulas";
            this.Btnfórmulas.Size = new System.Drawing.Size(333, 60);
            this.Btnfórmulas.TabIndex = 17;
            this.Btnfórmulas.Text = "fórmulas progresivas";
            this.Btnfórmulas.UseVisualStyleBackColor = false;
            this.Btnfórmulas.Click += new System.EventHandler(this.Btnfórmulas_Click);
            // 
            // lbltitle
            // 
            this.lbltitle.AutoSize = true;
            this.lbltitle.BackColor = System.Drawing.Color.Black;
            this.lbltitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitle.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbltitle.Location = new System.Drawing.Point(194, 49);
            this.lbltitle.Name = "lbltitle";
            this.lbltitle.Size = new System.Drawing.Size(711, 54);
            this.lbltitle.TabIndex = 16;
            this.lbltitle.Text = "SELECCIONE UNA OPCION PORFAVOR.";
            // 
            // Derivacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1098, 604);
            this.Controls.Add(this.BtnVolv3);
            this.Controls.Add(this.BtnOrden);
            this.Controls.Add(this.BtnCentradas);
            this.Controls.Add(this.Btnfórmulas);
            this.Controls.Add(this.lbltitle);
            this.Name = "Derivacion";
            this.Text = "Derivacion";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button BtnVolv3;
        private System.Windows.Forms.Button BtnOrden;
        private System.Windows.Forms.Button BtnCentradas;
        private System.Windows.Forms.Button Btnfórmulas;
        private System.Windows.Forms.Label lbltitle;
    }
}