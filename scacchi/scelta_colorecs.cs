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
        Random random = new Random();
        int turno = 0;
        int punti_g1 = 0, punti_g2 = 0;
        int tiri = 0;

        public scelta_colorecs()
        {
            InitializeComponent();

            int estrazione = random.Next(1, 3);

            if (estrazione == 1)
            {
                turno = 1;
                lbl_giocatore.Text = "Inizia il giocatore: " + giocatori.nome_giocatore1;
            }
            else
            {
                turno = 2;
                lbl_giocatore.Text = "Inizia il giocatore: " + giocatori.nome_giocatore2;
            }
        }

        private void btn_tira_Click(object sender, EventArgs e)
        {
            int estrazione1 = random.Next(1, 7), op1 = 0, op2 = 0, estrazione2 = random.Next(1, 7);
            switch (estrazione1)
            {
                case 1:
                    img_dado1.Image = Properties.Resources.dice1;
                    op1 = 1;
                    break;
                case 2:
                    img_dado1.Image = Properties.Resources.dice2;
                    op1 = 2;
                    break;
                case 3:
                    img_dado1.Image = Properties.Resources.dice3;
                    op1 = 3;
                    break;
                case 4:
                    img_dado1.Image = Properties.Resources.dice4;
                    op1 = 4;
                    break;
                case 5:
                    img_dado1.Image = Properties.Resources.dice5;
                    op1 = 5;
                    break;
                case 6:
                    img_dado1.Image = Properties.Resources.dice6;
                    op1 = 6;
                    break;
                default:
                    lbl_risulato.Text = "Errore";
                    break;
            }
            switch (estrazione2)
            {
                case 1:
                    img_dado2.Image = Properties.Resources.dice1;
                    op2 = 1;
                    break;
                case 2:
                    img_dado2.Image = Properties.Resources.dice2;
                    op2 = 2;
                    break;
                case 3:
                    img_dado2.Image = Properties.Resources.dice3;
                    op2 = 3;
                    break;
                case 4:
                    img_dado2.Image = Properties.Resources.dice4;
                    op2 = 4;
                    break;
                case 5:
                    img_dado2.Image = Properties.Resources.dice5;
                    op2 = 5;
                    break;
                case 6:
                    img_dado2.Image = Properties.Resources.dice6;
                    op2 = 6;
                    break;
                default:
                    lbl_risulato.Text = "Errore";
                    break;
            }
            op1 += op2;
            tiri++;

            if (turno == 1)
            {
                punti_g1 = op1;
                lbl_risulato.Text = giocatori.nome_giocatore1 + " ha estratto il numero: " + op1;
                turno = 2;
                lbl_giocatore.Text = "Tocca al giocatore: " + giocatori.nome_giocatore2;
            }
            else if (turno == 2)
            {
                punti_g2 = op1;
                lbl_risulato.Text = giocatori.nome_giocatore2 + " ha estratto il numero: " + op1;
                turno = 1;
                lbl_giocatore.Text = "Tocca al giocatore: " + giocatori.nome_giocatore1;
            }

            if (tiri == 2)
            {
                btn_tira.Enabled = false;
            
            }
        }
    }
}