using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace scacchi
{
    public partial class selezione_partita : Form
    {
        public selezione_partita()
        {
            InitializeComponent();
            gpb_help.Visible = false;
        }

        private void btn_rapid_Click(object sender, EventArgs e)
        {
            scacchiera partita = new scacchiera(10);
            partita.Show();
            this.Hide();
        }

        private void btn_bullet_Click(object sender, EventArgs e)
        {
            scacchiera partita = new scacchiera(3);
            partita.Show();
            this.Hide();
        }

        private void btn_blitz_Click(object sender, EventArgs e)
        {
            scacchiera partita = new scacchiera(1);
            partita.Show();
            this.Hide();
        }

        private void btn_help_Click(object sender, EventArgs e)
        {
            gpb_help.Visible = !gpb_help.Visible;
        }
    }
}

