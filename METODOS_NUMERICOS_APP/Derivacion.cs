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
    public partial class Derivacion : Form
    {
        public Derivacion()
        {
            InitializeComponent();
        }

        private void Btnfórmulas_Click(object sender, EventArgs e)
        {
            Pronto pronto = new Pronto();
            pronto.Show();
            this.Hide();
        }

        private void BtnCentradas_Click(object sender, EventArgs e)
        {
            Pronto pronto = new Pronto();
            pronto.Show();
            this.Hide();
        }

        private void BtnOrden_Click(object sender, EventArgs e)
        {
            Pronto pronto = new Pronto();
            pronto.Show();
            this.Hide();
        }

        private void BtnVolv3_Click(object sender, EventArgs e)
        {
            Application.OpenForms["Menu"].Show(); 
            this.Close();
        }
    }
}
