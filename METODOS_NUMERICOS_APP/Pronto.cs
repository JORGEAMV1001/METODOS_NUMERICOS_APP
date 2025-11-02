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
    public partial class Pronto : Form
    {
        public Pronto()
        {
            InitializeComponent();
        }

        private void btnVolv5_Click(object sender, EventArgs e)
        { 
            Application.OpenForms["Menu"].Show(); 
            this.Close();
        }
    }
}
