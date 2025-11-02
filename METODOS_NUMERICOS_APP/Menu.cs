using Menu.meotodos_numericos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace METODOS_NUMERICOSAPP1._0
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void Btnsistemas_Click(object sender, EventArgs e)
        {
            Ecuaciones ecuacionesForm = new Ecuaciones();
            ecuacionesForm.Show();
            this.Hide();
        }

        private void Btnraices_Click(object sender, EventArgs e)
        {
            Raices raicesForm = new Raices();
            raicesForm.Show();
            this.Hide();
        }

        private void Btnderivacion_Click(object sender, EventArgs e)
        {
            Derivacion derivacionForm = new Derivacion();
            derivacionForm.Show();
            this.Hide();
        }

        private void Btnintegracion_Click(object sender, EventArgs e)
        {
            Integracion integracionForm = new Integracion();
            integracionForm.Show();
            this.Hide();
        }
    }
}
