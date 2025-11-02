using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Menu.meotodos_numericos
{
    public partial class Ecuaciones : Form
    {
        public Ecuaciones()
        {
            InitializeComponent();
        }

        private void Btncram_Click(object sender, EventArgs e)
        {
           MenuEcuaciones.Ecua1 cram = new MenuEcuaciones.Ecua1();
            cram.ShowDialog();
        }

        private void Btnelimgaus_Click(object sender, EventArgs e)
        {
           GaussJordanApp.Form1 gaus = new GaussJordanApp.Form1();
             gaus.ShowDialog();
        }

        private void Btninvgaus_Click(object sender, EventArgs e)
        {
            matriz_inversa.Inversa1 Inversagauss= new matriz_inversa.Inversa1();
            Inversagauss.ShowDialog();
        }

        private void Btncofact_Click(object sender, EventArgs e)
        {
            Solucion_de_SEMIC.Cof cof = new Solucion_de_SEMIC.Cof();
            cof.ShowDialog();
        }

        private void btnVolv1_Click(object sender, EventArgs e)
        {
            Application.OpenForms["Menu"].Show(); // o el nombre de tu formulario principal
            this.Close();
        }
    }
}