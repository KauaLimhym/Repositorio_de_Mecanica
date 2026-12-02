using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MecanicaSistema_KIO
{
    public partial class Sobre : Form
    {
        public Sobre()
        {
            InitializeComponent();
        }

        private void btn_retornar_Click(object sender, EventArgs e)
        {
            telainicial menu = new telainicial();
            this.Hide();
            menu.ShowDialog();
        }
    }
}
