using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace scacchi
{
    public partial class Form1 : Form
    {
        int pronto = 0, pronto1 = 0, pronto2 = 0;

        public Form1()
        {
            InitializeComponent();

            btn_conferma1.Enabled = false;
            btn_conferma2.Enabled = false;
        }

        private void btn_conferma1_Click(object sender, EventArgs e)
        {
            giocatori.nome_giocatore1 = txt_nome1.Text;
            pronto1 = 1;
            conta_pronti();
           
        }

        private void txt_nome1_TextChanged(object sender, EventArgs e)
        {
            btn_conferma1.Enabled = !string.IsNullOrWhiteSpace(txt_nome1.Text);
        }

        private void txt_nome2_TextChanged(object sender, EventArgs e)
        {
            btn_conferma2.Enabled = !string.IsNullOrWhiteSpace(txt_nome2.Text);
        }

        private void btn_conferma2_Click(object sender, EventArgs e)
        {
            giocatori.nome_giocatore2 = txt_nome2.Text;
            pronto2 = 1;
            conta_pronti();
            
        }

        private void conta_pronti()
        {
            pronto = pronto1 + pronto2;
            lbl_pronto.Text = "Giocatori pronti: " + pronto;
            if (pronto == 2)
            {
                scelta_colorecs secondForm = new scelta_colorecs();
                secondForm.Show();
                this.Hide();
            }
        }

    }
}