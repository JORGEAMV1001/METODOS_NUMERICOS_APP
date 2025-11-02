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
    public partial class Raices : Form
    {
        public Raices()
        {
            InitializeComponent();
        }

        private void Btnbolzano_Click(object sender, EventArgs e)
        {
            MetodoBiseccion.Biseccion1 Bolzano= new MetodoBiseccion.Biseccion1();
            Bolzano.ShowDialog();
        }

        private void Btnregula_Click(object sender, EventArgs e)
        {
            METODO_REGULA_FALSI.Regula1 Regula= new METODO_REGULA_FALSI.Regula1();
            Regula.ShowDialog();
        }

        private void BtnNewton_Click(object sender, EventArgs e)
        {
            Newton2.Newton2 newtonp= new Newton2.Newton2();
            newtonp.ShowDialog(); 
        }

        private void BtnSecante_Click(object sender, EventArgs e)
        {
            metodo_de_la_secante.Sec2 SECANTE= new metodo_de_la_secante.Sec2();
            SECANTE.ShowDialog();
        }

        private void btnVolv2_Click(object sender, EventArgs e)
        {

            Application.OpenForms["Menu"].Show(); 
            this.Close();
        }
    }
}
