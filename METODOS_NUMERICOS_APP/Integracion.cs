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
    public partial class Integracion : Form
    {
        public Integracion()
        {
            InitializeComponent();
        }

        private void Btnrectangulos_Click(object sender, EventArgs e)
        {
            Pronto pronto = new Pronto();
            pronto.Show();
            this.Hide();
        }

        private void Btntrapecio_Click(object sender, EventArgs e)
        {
            Pronto pronto = new Pronto();
            pronto.Show();
            this.Hide();
        }

        private void Btnsimpson_Click(object sender, EventArgs e)
        {
            Pronto pronto = new Pronto();
            pronto.Show();
            this.Hide();
        }

        private void BtnVolv4_Click(object sender, EventArgs e)
        {
            Application.OpenForms["Menu"].Show();
            this.Close();
        }
    }
}
