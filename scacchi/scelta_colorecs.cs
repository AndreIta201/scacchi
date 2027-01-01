using System;
using System.Drawing;
using System.Windows.Forms;

namespace scacchi
{
    public partial class scelta_colorecs : Form
    {
        private Random random = new Random();
        private int turno = 0;
        private int punti_g1 = 0;
        private int punti_g2 = 0;
        private int tiri = 0;

        private Timer _timerScacchiera = new Timer();
        private Timer _timerDadi = new Timer();
        private DateTime _fineAttesa;
        private int _fotogrammi = 0;
        private int _dado1 = 1;
        private int _dado2 = 1;

        public scelta_colorecs()
        {
            InitializeComponent();

            lbl_countdown.Visible = false;

            _timerScacchiera.Interval = 100;
            _timerScacchiera.Tick += TimerScacchiera_Tick;

            _timerDadi.Interval = 80;
            _timerDadi.Tick += TimerDadi_Tick;

            turno = random.Next(1, 3);
            lbl_giocatore.Text = "Inizia il giocatore: " + NomeDiTurno();
        }

        private void btn_tira_Click(object sender, EventArgs e)
        {
            if (tiri >= 2)
            {
                return;
            }

            btn_tira.Enabled = false;
            lbl_risulato.Text = "I dadi stanno girando...";
            _fotogrammi = 0;
            _timerDadi.Start();
        }

        private void TimerDadi_Tick(object sender, EventArgs e)
        {
            _fotogrammi++;

            _dado1 = random.Next(1, 7);
            _dado2 = random.Next(1, 7);
            img_dado1.Image = Faccia(_dado1);
            img_dado2.Image = Faccia(_dado2);

            if (_fotogrammi % 2 == 1)
            {
                img_dado1.Top = img_dado1.Top - 10;
                img_dado2.Top = img_dado2.Top + 10;
            }
            else
            {
                img_dado1.Top = img_dado1.Top + 10;
                img_dado2.Top = img_dado2.Top - 10;
            }

            if (_fotogrammi == 12)
            {
                _timerDadi.Stop();
                ConcludiTiro();
            }
        }

        private Image Faccia(int numero)
        {
            switch (numero)
            {
                case 1:
                    return Properties.Resources.dice1;
                case 2:
                    return Properties.Resources.dice2;
                case 3:
                    return Properties.Resources.dice3;
                case 4:
                    return Properties.Resources.dice4;
                case 5:
                    return Properties.Resources.dice5;
                default:
                    return Properties.Resources.dice6;
            }
        }

        private string NomeDiTurno()
        {
            if (turno == 1)
            {
                return giocatori.nome_giocatore1;
            }
            else
            {
                return giocatori.nome_giocatore2;
            }
        }

        private void ConcludiTiro()
        {
            int totale = _dado1 + _dado2;
            tiri++;
            lbl_risulato.Text = NomeDiTurno() + " ha estratto il numero: " + totale;

            if (turno == 1)
            {
                punti_g1 = totale;
                turno = 2;
            }
            else
            {
                punti_g2 = totale;
                turno = 1;
            }

            if (tiri < 2)
            {
                lbl_giocatore.Text = "Tocca al giocatore: " + NomeDiTurno();
                btn_tira.Enabled = true;
                return;
            }

            if (punti_g1 == punti_g2)
            {
                lbl_risulato.Text = "Pareggio! Si ripete il lancio dei dadi.";
                lbl_giocatore.Text = "Tocca al giocatore: " + NomeDiTurno();
                tiri = 0;
                btn_tira.Enabled = true;
                return;
            }

            if (punti_g1 > punti_g2)
            {
                giocatori.giocatore_vincente = giocatori.nome_giocatore1;
                giocatori.giocatore_perdente = giocatori.nome_giocatore2;
            }
            else
            {
                giocatori.giocatore_vincente = giocatori.nome_giocatore2;
                giocatori.giocatore_perdente = giocatori.nome_giocatore1;
            }

            lbl_giocatore.Text = "Caricamento scacchiera in corso...";
            _fineAttesa = DateTime.UtcNow.AddSeconds(2.5);
            lbl_countdown.Text = "Avvio tra 2,5 s";
            lbl_countdown.Visible = true;
            _timerScacchiera.Start();
        }

        private void TimerScacchiera_Tick(object sender, EventArgs e)
        {
            double residui = (_fineAttesa - DateTime.UtcNow).TotalSeconds;

            if (residui > 0)
            {
                lbl_countdown.Text = "Avvio tra " + residui.ToString("0.0") + " s";
                return;
            }

            _timerScacchiera.Stop();

            selezione_partita thirdForm = new selezione_partita();
            thirdForm.Show();
            Hide();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _timerScacchiera.Stop();
            _timerDadi.Stop();
            base.OnFormClosed(e);
        }
    }
}