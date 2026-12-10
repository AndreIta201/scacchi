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
    public partial class scelta_colorecs : Form
    {
        public scelta_colorecs()
        {
            InitializeComponent();

            Random random = new Random();

            if (random.Next(1, 3) == 1)
            {
                lbl_giocatore.Text = "Inizia il giocatore: " + giocatori.nome_giocatore1;
            }
            else if (random.Next(1, 3) == 2)
            {
                lbl_giocatore.Text = "Inizia il giocatore: " + giocatori.nome_giocatore2;
            }
            else
            {
                lbl_giocatore.Text = "errore";
            }
        }

        private void btn_tira_Click(object sender, EventArgs e)
        {

        }
    }
}
