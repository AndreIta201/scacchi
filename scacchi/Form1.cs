using System;
using System.Drawing;
using System.Drawing.Drawing2D;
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

            lbl_n1.Visible = false;
            lbl_n2.Visible = false;
            lbl_pronto.Visible = false;

            DoubleBuffered = true;
            Paint += Form1_Paint;
        }
        // contorno dei label fatto con Ai (inizio)
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            DisegnaTesto(e.Graphics, lbl_n1);
            DisegnaTesto(e.Graphics, lbl_n2);
            DisegnaTesto(e.Graphics, lbl_pronto);
        }

        private void DisegnaTesto(Graphics grafica, Label etichetta)
        {
            GraphicsPath percorso = new GraphicsPath();
            StringFormat formato = new StringFormat();
            formato.Alignment = StringAlignment.Center;
            formato.LineAlignment = StringAlignment.Center;

            float dimensione = grafica.DpiY * etichetta.Font.SizeInPoints / 72;
            Point centro = new Point(etichetta.Left + etichetta.Width / 2, etichetta.Top + etichetta.Height / 2);

            percorso.AddString(etichetta.Text, etichetta.Font.FontFamily, (int)etichetta.Font.Style, dimensione, centro, formato);

            Pen penna = new Pen(Color.White, 4);
            penna.LineJoin = LineJoin.Round;

            grafica.DrawPath(penna, percorso);
            grafica.FillPath(Brushes.Black, percorso);

            penna.Dispose();
            formato.Dispose();
            percorso.Dispose();
        }
        // contorno dei label fatto con Ai (fine)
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
            Invalidate();

            if (pronto == 2)
            {
                scelta_colorecs secondForm = new scelta_colorecs();
                secondForm.Show();
                this.Hide();
            }
        }
    }
}