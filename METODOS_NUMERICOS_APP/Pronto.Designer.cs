namespace Menu.meotodos_numericos
{
    partial class Pronto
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Pronto));
            this.lbltitle = new System.Windows.Forms.Label();
            this.btnVolv5 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbltitle
            // 
            this.lbltitle.AutoSize = true;
            this.lbltitle.BackColor = System.Drawing.Color.Black;
            this.lbltitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltitle.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.lbltitle.Location = new System.Drawing.Point(185, 131);
            this.lbltitle.Name = "lbltitle";
            this.lbltitle.Size = new System.Drawing.Size(434, 54);
            this.lbltitle.TabIndex = 23;
            this.lbltitle.Text = "AUN NO DISPONIBLE :(";
            // 
            // btnVolv5
            // 
            this.btnVolv5.BackColor = System.Drawing.Color.Black;
            this.btnVolv5.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolv5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.btnVolv5.Location = new System.Drawing.Point(315, 239);
            this.btnVolv5.Name = "btnVolv5";
            this.btnVolv5.Size = new System.Drawing.Size(198, 105);
            this.btnVolv5.TabIndex = 27;
            this.btnVolv5.Text = "Volver al menu";
            this.btnVolv5.UseVisualStyleBackColor = false;
            this.btnVolv5.Click += new System.EventHandler(this.btnVolv5_Click);
            // 
            // Pronto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnVolv5);
            this.Controls.Add(this.lbltitle);
            this.Name = "Pronto";
            this.Text = "Pronto";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbltitle;
        private System.Windows.Forms.Button btnVolv5;
    }
}