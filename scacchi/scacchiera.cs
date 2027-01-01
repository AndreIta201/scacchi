using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace scacchi
{
    public partial class scacchiera : Form
    {
        private class PedoneInfo
        {
            public PictureBox Controllo { get; set; }
            public string Colore { get; set; }
            public int Colonna { get; set; }
            public int Riga { get; set; }
            public string nome_pedina { get; set; }
            public bool HaMosso { get; set; }
        }

        private List<PedoneInfo> _pedoni = new List<PedoneInfo>();
        private PedoneInfo _selezionato = null;
        private PedoneInfo _enPassant = null;
        private string _turno = "Light";
        private bool _partitaFinita = false;
        private Random _random = new Random();
        private List<Point> _caselle = new List<Point>();
        private Stopwatch _cronoBianco = new Stopwatch();
        private Stopwatch _cronoNero = new Stopwatch();
        private System.Windows.Forms.Timer _orologio = new System.Windows.Forms.Timer();
        private int _tempoInizialeSecondi;

        public scacchiera() : this(10)
        {
        }

        public scacchiera(int minutiPerGiocatore)
        {
            InitializeComponent();

            _tempoInizialeSecondi = minutiPerGiocatore * 60;

            ClientSize = new Size(640, 760);
            BackColor = Color.Black;
            BackgroundImage = null;
            DoubleBuffered = true;
            pictureBox1.Visible = false;

            RegistraPedoni();
            RegistraAltriPezzi();

            Paint += Scacchiera_Paint;
            MouseClick += Scacchiera_MouseClick;
            Shown += Scacchiera_Shown;

            Text = "Turno: Bianco";
            lbl_light_player.Text = giocatori.giocatore_vincente;
            lbl_dark_player.Text = giocatori.giocatore_perdente;

            _orologio.Interval = 100;
            _orologio.Tick += Orologio_Tick;

            AggiornaPulsanti();
        }

        private void Scacchiera_Shown(object sender, EventArgs e)
        {
            PosizionaTutti();
            AggiornaTempi();
            AvviaOrologio();
            _orologio.Start();
        }

        private void RegistraPedoni()
        {
            PictureBox[] bianchi =
            {
                img_light_pawn1, img_light_pawn2, img_light_pawn3, img_light_pawn4,
                img_light_pawn5, img_light_pawn6, img_light_pawn7, img_light_pawn8
            };
            PictureBox[] neri =
            {
                img_dark_pawn1, img_dark_pawn2, img_dark_pawn3, img_dark_pawn4,
                img_dark_pawn5, img_dark_pawn6, img_dark_pawn7, img_dark_pawn8
            };

            for (int i = 0; i < 8; i++)
            {
                RegistraPezzo(bianchi[i], "Light", i, 6, "Pedone");
                RegistraPezzo(neri[i], "Dark", i, 1, "Pedone");
            }
        }

        private void RegistraAltriPezzi()
        {
            string[] ordine = { "Torre", "Cavallo", "Alfiere", "Regina", "Re", "Alfiere", "Cavallo", "Torre" };

            foreach (Control c in Controls)
            {
                if (c is PictureBox && c != pictureBox1 && c.Tag is PedoneInfo == false)
                {
                    PictureBox pb = c as PictureBox;
                    int colonna = (pb.Left + pb.Width / 2) / 80;

                    if (colonna < 0)
                    {
                        colonna = 0;
                    }
                    if (colonna > 7)
                    {
                        colonna = 7;
                    }

                    if (pb.Top + pb.Height / 2 > 320)
                    {
                        RegistraPezzo(pb, "Light", colonna, 7, ordine[colonna]);
                    }
                    else
                    {
                        RegistraPezzo(pb, "Dark", colonna, 0, ordine[colonna]);
                    }
                }
            }
        }

        private void RegistraPezzo(PictureBox pb, string colore, int colonna, int riga, string nome)
        {
            PedoneInfo info = new PedoneInfo();
            info.Controllo = pb;
            info.Colore = colore;
            info.Colonna = colonna;
            info.Riga = riga;
            info.nome_pedina = nome;

            pb.Tag = info;
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.Size = new Size(70, 70);
            pb.BackColor = Color.Transparent;
            pb.Click += Pedone_Click;
            pb.Paint += Pezzo_Paint;

            _pedoni.Add(info);
        }

        private int Vista(int numero)
        {
            if (_turno == "Light")
            {
                return numero;
            }
            else
            {
                return 7 - numero;
            }
        }

        private void Scacchiera_Paint(object sender, PaintEventArgs e)
        {
            for (int c = 0; c < 8; c++)
            {
                for (int r = 0; r < 8; r++)
                {
                    if ((c + r) % 2 == 0)
                    {
                        e.Graphics.FillRectangle(Brushes.Beige, c * 80, r * 80 + 60, 80, 80);
                    }
                    else
                    {
                        e.Graphics.FillRectangle(Brushes.OliveDrab, c * 80, r * 80 + 60, 80, 80);
                    }
                }
            }

            for (int i = 0; i < 8; i++)
            {
                int numero = 8 - Vista(i);
                char lettera = (char)('a' + Vista(i));

                e.Graphics.DrawString(numero.ToString(), Font, Brushes.Black, 2, i * 80 + 62);
                e.Graphics.DrawString(lettera.ToString(), Font, Brushes.Black, i * 80 + 66, 684);
            }

            using (SolidBrush pennello = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
            {
                foreach (Point casella in _caselle)
                {
                    if (PedoneIn(casella.X, casella.Y) == null)
                    {
                        e.Graphics.FillEllipse(pennello, Vista(casella.X) * 80 + 28, Vista(casella.Y) * 80 + 88, 24, 24);
                    }
                }
            }
        }

        private void Pezzo_Paint(object sender, PaintEventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            PedoneInfo pezzo = pb.Tag as PedoneInfo;

            if (_caselle.Contains(new Point(pezzo.Colonna, pezzo.Riga)))
            {
                using (SolidBrush pennello = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
                {
                    e.Graphics.FillEllipse(pennello, 23, 23, 24, 24);
                }
            }
        }

        private void MostraCerchi()
        {
            _caselle.Clear();

            if (_selezionato != null)
            {
                for (int colonna = 0; colonna < 8; colonna++)
                {
                    for (int riga = 0; riga < 8; riga++)
                    {
                        PedoneInfo catturato;

                        if (MossaLegale(_selezionato, colonna, riga, out catturato))
                        {
                            _caselle.Add(new Point(colonna, riga));
                        }

                        PedoneInfo torre = PedoneIn(colonna, riga);

                        if (_selezionato.nome_pedina == "Re" && torre != null && torre.nome_pedina == "Torre" && torre.Colore == _selezionato.Colore)
                        {
                            if (Arrocco(_selezionato, torre, false))
                            {
                                _caselle.Add(new Point(colonna, riga));
                            }
                        }
                    }
                }
            }

            Invalidate(true);
        }

        private void Animazione(PedoneInfo pezzo, int colonna, int riga)
        {
            _caselle.Clear();
            Invalidate(true);

            Point partenza = pezzo.Controllo.Location;
            int arrivoX = Vista(colonna) * 80 + 5;
            int arrivoY = Vista(riga) * 80 + 65;

            pezzo.Controllo.BringToFront();

            for (int i = 1; i <= 12; i++)
            {
                int x = partenza.X + (arrivoX - partenza.X) * i / 12;
                int y = partenza.Y + (arrivoY - partenza.Y) * i / 12;
                pezzo.Controllo.Location = new Point(x, y);

                Update();
                foreach (Control c in Controls)
                {
                    c.Update();
                }

                System.Threading.Thread.Sleep(5);
            }
        }

        private void PosizionaTutti()
        {
            foreach (PedoneInfo p in _pedoni)
            {
                int x = Vista(p.Colonna) * 80 + 5;
                int y = Vista(p.Riga) * 80 + 65;

                p.Controllo.Location = new Point(x, y);
                p.Controllo.BringToFront();
            }
        }

        private void Scambia(Control primo, Control secondo)
        {
            Point posizione = primo.Location;
            primo.Location = secondo.Location;
            secondo.Location = posizione;
        }

        private void Pedone_Click(object sender, EventArgs e)
        {
            if (_partitaFinita)
            {
                return;
            }

            PictureBox pb = sender as PictureBox;
            PedoneInfo pezzo = pb.Tag as PedoneInfo;

            if (pezzo.Colore == _turno)
            {
                if (_selezionato != null && _selezionato.nome_pedina == "Re" && pezzo.nome_pedina == "Torre")
                {
                    if (Arrocco(_selezionato, pezzo, true))
                    {
                        _selezionato.Controllo.BackColor = Color.Transparent;
                        Animazione(_selezionato, _selezionato.Colonna, _selezionato.Riga);
                        Animazione(pezzo, pezzo.Colonna, pezzo.Riga);
                        _selezionato = null;
                        _enPassant = null;
                        CambiaTurno();
                        return;
                    }

                    MessageBox.Show("Arrocco non consentito.");
                }

                if (_selezionato != null)
                {
                    _selezionato.Controllo.BackColor = Color.Transparent;
                }

                if (_selezionato == pezzo)
                {
                    _selezionato = null;
                }
                else
                {
                    _selezionato = pezzo;
                    pb.BackColor = Color.Gold;
                }

                MostraCerchi();
            }
            else if (_selezionato != null)
            {
                TentaMossa(pezzo.Colonna, pezzo.Riga);
            }
        }

        private void Scacchiera_MouseClick(object sender, MouseEventArgs e)
        {
            if (_partitaFinita || _selezionato == null || e.Y < 60)
            {
                return;
            }

            int colonna = e.X / 80;
            int riga = (e.Y - 60) / 80;

            if (colonna < 8 && riga < 8)
            {
                TentaMossa(Vista(colonna), Vista(riga));
            }
        }

        private void TentaMossa(int colonna, int riga)
        {
            PedoneInfo pezzo = _selezionato;
            PedoneInfo catturato;

            if (MossaLegale(pezzo, colonna, riga, out catturato) == false)
            {
                return;
            }

            if (catturato != null)
            {
                catturato.Controllo.Visible = false;
                _pedoni.Remove(catturato);
            }

            if (pezzo.nome_pedina == "Pedone" && Math.Abs(riga - pezzo.Riga) == 2)
            {
                _enPassant = pezzo;
            }
            else
            {
                _enPassant = null;
            }

            pezzo.Colonna = colonna;
            pezzo.Riga = riga;
            pezzo.HaMosso = true;
            pezzo.Controllo.BackColor = Color.Transparent;
            _selezionato = null;

            Animazione(pezzo, colonna, riga);

            if (pezzo.nome_pedina == "Pedone" && (riga == 0 || riga == 7))
            {
                Promuovi(pezzo);
            }

            CambiaTurno();
        }

        private bool Arrocco(PedoneInfo re, PedoneInfo torre, bool esegui)
        {
            if (re.HaMosso || torre.HaMosso || re.Riga != torre.Riga)
            {
                return false;
            }

            if (PercorsoLibero(re, torre.Colonna, torre.Riga) == false || InScacco(re.Colore))
            {
                return false;
            }

            int direzione = -1;

            if (torre.Colonna > re.Colonna)
            {
                direzione = 1;
            }

            int partenza = re.Colonna;

            for (int i = 1; i <= 2; i++)
            {
                re.Colonna = partenza + i * direzione;

                if (InScacco(re.Colore))
                {
                    re.Colonna = partenza;
                    return false;
                }
            }

            if (esegui == false)
            {
                re.Colonna = partenza;
                return true;
            }

            torre.Colonna = partenza + direzione;
            re.HaMosso = true;
            torre.HaMosso = true;
            return true;
        }

        private void Promuovi(PedoneInfo pedone)
        {
            string[] scelte = { "Regina", "Torre", "Alfiere", "Cavallo" };
            pedone.nome_pedina = scelte[_random.Next(4)];

            foreach (Control c in Controls)
            {
                if (c.Tag is PedoneInfo)
                {
                    PedoneInfo info = c.Tag as PedoneInfo;

                    if (info != pedone && info.Colore == pedone.Colore && info.nome_pedina == pedone.nome_pedina)
                    {
                        pedone.Controllo.Image = info.Controllo.Image;
                        pedone.Controllo.BackgroundImage = info.Controllo.BackgroundImage;
                    }
                }
            }
        }

        private PedoneInfo PedoneIn(int colonna, int riga)
        {
            foreach (PedoneInfo p in _pedoni)
            {
                if (p.Colonna == colonna && p.Riga == riga)
                {
                    return p;
                }
            }
            return null;
        }

        private bool PercorsoLibero(PedoneInfo pezzo, int colonna, int riga)
        {
            int passoColonna = 0;
            int passoRiga = 0;

            if (colonna > pezzo.Colonna)
            {
                passoColonna = 1;
            }
            if (colonna < pezzo.Colonna)
            {
                passoColonna = -1;
            }
            if (riga > pezzo.Riga)
            {
                passoRiga = 1;
            }
            if (riga < pezzo.Riga)
            {
                passoRiga = -1;
            }

            int passi = Math.Abs(colonna - pezzo.Colonna);

            if (passi == 0)
            {
                passi = Math.Abs(riga - pezzo.Riga);
            }

            for (int i = 1; i < passi; i++)
            {
                if (PedoneIn(pezzo.Colonna + i * passoColonna, pezzo.Riga + i * passoRiga) != null)
                {
                    return false;
                }
            }

            return true;
        }

        private bool RegolaPezzo(PedoneInfo pezzo, int colonna, int riga)
        {
            int dc = Math.Abs(colonna - pezzo.Colonna);
            int dr = Math.Abs(riga - pezzo.Riga);
            PedoneInfo destinazione = PedoneIn(colonna, riga);

            if (dc == 0 && dr == 0)
            {
                return false;
            }

            if (destinazione != null && destinazione.Colore == pezzo.Colore)
            {
                return false;
            }

            switch (pezzo.nome_pedina)
            {
                case "Cavallo":
                    return dc * dr == 2;

                case "Re":
                    return dc <= 1 && dr <= 1;

                case "Torre":
                    return (dc == 0 || dr == 0) && PercorsoLibero(pezzo, colonna, riga);

                case "Alfiere":
                    return dc == dr && PercorsoLibero(pezzo, colonna, riga);

                case "Regina":
                    return (dc == 0 || dr == 0 || dc == dr) && PercorsoLibero(pezzo, colonna, riga);

                default:
                    return false;
            }
        }

        private bool MossaValida(PedoneInfo pezzo, int colonna, int riga, out PedoneInfo catturato)
        {
            catturato = null;

            if (pezzo.nome_pedina != "Pedone")
            {
                if (RegolaPezzo(pezzo, colonna, riga))
                {
                    catturato = PedoneIn(colonna, riga);
                    return true;
                }
                return false;
            }

            int direzione = 1;
            int rigaPartenza = 1;

            if (pezzo.Colore == "Light")
            {
                direzione = -1;
                rigaPartenza = 6;
            }

            int deltaColonna = colonna - pezzo.Colonna;
            int deltaRiga = riga - pezzo.Riga;
            PedoneInfo destinazione = PedoneIn(colonna, riga);

            if (deltaColonna == 0 && deltaRiga == direzione && destinazione == null)
            {
                return true;
            }

            if (deltaColonna == 0 && deltaRiga == 2 * direzione && pezzo.Riga == rigaPartenza)
            {
                if (destinazione == null && PedoneIn(colonna, pezzo.Riga + direzione) == null)
                {
                    return true;
                }
            }

            if (Math.Abs(deltaColonna) == 1 && deltaRiga == direzione)
            {
                if (destinazione != null)
                {
                    if (destinazione.Colore != pezzo.Colore)
                    {
                        catturato = destinazione;
                        return true;
                    }
                }
                else
                {
                    PedoneInfo accanto = PedoneIn(colonna, pezzo.Riga);

                    if (accanto != null && accanto == _enPassant && accanto.Colore != pezzo.Colore)
                    {
                        catturato = accanto;
                        return true;
                    }
                }
            }

            return false;
        }

        private bool InScacco(string colore)
        {
            PedoneInfo re = null;

            foreach (PedoneInfo p in _pedoni)
            {
                if (p.nome_pedina == "Re" && p.Colore == colore)
                {
                    re = p;
                }
            }

            if (re == null)
            {
                return false;
            }

            foreach (PedoneInfo p in _pedoni)
            {
                if (p.Colore != colore)
                {
                    if (p.nome_pedina == "Pedone")
                    {
                        int direzione = 1;

                        if (p.Colore == "Light")
                        {
                            direzione = -1;
                        }

                        if (Math.Abs(re.Colonna - p.Colonna) == 1 && re.Riga - p.Riga == direzione)
                        {
                            return true;
                        }
                    }
                    else if (RegolaPezzo(p, re.Colonna, re.Riga))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool MossaLegale(PedoneInfo pezzo, int colonna, int riga, out PedoneInfo catturato)
        {
            if (MossaValida(pezzo, colonna, riga, out catturato) == false)
            {
                return false;
            }

            int vecchiaColonna = pezzo.Colonna;
            int vecchiaRiga = pezzo.Riga;

            if (catturato != null)
            {
                _pedoni.Remove(catturato);
            }

            pezzo.Colonna = colonna;
            pezzo.Riga = riga;

            bool scacco = InScacco(pezzo.Colore);

            pezzo.Colonna = vecchiaColonna;
            pezzo.Riga = vecchiaRiga;

            if (catturato != null)
            {
                _pedoni.Add(catturato);
            }

            return scacco == false;
        }

        private bool HaMosse(string colore)
        {
            List<PedoneInfo> copia = new List<PedoneInfo>(_pedoni);

            foreach (PedoneInfo pezzo in copia)
            {
                if (pezzo.Colore == colore)
                {
                    for (int colonna = 0; colonna < 8; colonna++)
                    {
                        for (int riga = 0; riga < 8; riga++)
                        {
                            PedoneInfo catturato;

                            if (MossaLegale(pezzo, colonna, riga, out catturato))
                            {
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }

        private void CambiaTurno()
        {
            if (_turno == "Light")
            {
                _turno = "Dark";
                Text = "Turno: Nero";
            }
            else
            {
                _turno = "Light";
                Text = "Turno: Bianco";
            }

            Scambia(lbl_light_player, lbl_dark_player);
            Scambia(btn_stalemate_light, btn_stalemate_dark);
            Scambia(btn_surrender_light, btn_surrender_dark);
            Scambia(lbl_timer_light, lbl_timer_dark);

            AvviaOrologio();
            PosizionaTutti();
            AggiornaPulsanti();
            MostraCerchi();

            if (HaMosse(_turno) == false)
            {
                TerminaPartita();

                if (InScacco(_turno))
                {
                    MessageBox.Show("Scacco matto!");
                }
                else
                {
                    MessageBox.Show("Patta per stallo.");
                }
            }
            else if (InScacco(_turno))
            {
                Text = Text + " - Scacco!";
            }
        }

        private void AvviaOrologio()
        {
            _cronoBianco.Stop();
            _cronoNero.Stop();

            if (_turno == "Light")
            {
                _cronoBianco.Start();
            }
            else
            {
                _cronoNero.Start();
            }
        }

        private int SecondiRimasti(Stopwatch crono)
        {
            int secondi = _tempoInizialeSecondi - (int)crono.Elapsed.TotalSeconds;

            if (secondi < 0)
            {
                secondi = 0;
            }

            return secondi;
        }

        private string FormattaTempo(int secondi)
        {
            int minuti = secondi / 60;
            int resto = secondi % 60;

            if (resto < 10)
            {
                return minuti + ":0" + resto;
            }

            return minuti + ":" + resto;
        }

        private void AggiornaTempi()
        {
            lbl_timer_light.Text = FormattaTempo(SecondiRimasti(_cronoBianco));
            lbl_timer_dark.Text = FormattaTempo(SecondiRimasti(_cronoNero));
        }

        private void Orologio_Tick(object sender, EventArgs e)
        {
            if (_partitaFinita)
            {
                _orologio.Stop();
                return;
            }
            AggiornaTempi();

            string avversario = "Dark";
            string vincitore = giocatori.giocatore_perdente;
            string perdente = giocatori.giocatore_vincente;
            Stopwatch crono = _cronoBianco;

            if (_turno == "Dark")
            {
                avversario = "Light";
                vincitore = giocatori.giocatore_vincente;
                perdente = giocatori.giocatore_perdente;
                crono = _cronoNero;
            }

            if (SecondiRimasti(crono) > 0)
            {
                return;
            }

            TerminaPartita();

            if (PuoDareMatto(avversario))
            {
                MessageBox.Show(vincitore + ", hai vinto per tempo!\n" + perdente + ", hai perso per tempo.");
            }
            else
            {
                MessageBox.Show("Patta per tempo e materiale insufficiente.");
            }
        }

        private bool PuoDareMatto(string colore)
        {
            int pezzi = 0;
            bool cavallo = false;
            bool alfiere = false;
            bool aiutoPerCavallo = false;
            bool pedoneOCavallo = false;
            bool alfiereSuChiaro = false;
            bool alfiereSuScuro = false;

            foreach (PedoneInfo p in _pedoni)
            {
                if (p.nome_pedina == "Pedone" || p.nome_pedina == "Cavallo")
                {
                    pedoneOCavallo = true;
                }

                if (p.nome_pedina == "Alfiere")
                {
                    if ((p.Colonna + p.Riga) % 2 == 0)
                    {
                        alfiereSuChiaro = true;
                    }
                    else
                    {
                        alfiereSuScuro = true;
                    }
                }

                if (p.Colore == colore)
                {
                    pezzi++;

                    if (p.nome_pedina == "Pedone" || p.nome_pedina == "Torre" || p.nome_pedina == "Regina")
                    {
                        return true;
                    }

                    if (p.nome_pedina == "Cavallo")
                    {
                        cavallo = true;
                    }

                    if (p.nome_pedina == "Alfiere")
                    {
                        alfiere = true;
                    }
                }
                else if (p.nome_pedina != "Re" && p.nome_pedina != "Regina")
                {
                    aiutoPerCavallo = true;
                }
            }

            if (cavallo)
            {
                return pezzi > 2 || aiutoPerCavallo;
            }

            if (alfiere)
            {
                return pedoneOCavallo || (alfiereSuChiaro && alfiereSuScuro);
            }

            return false;
        }

        private void AggiornaPulsanti()
        {
            bool bianco = _turno == "Light" && _partitaFinita == false;
            bool nero = _turno == "Dark" && _partitaFinita == false;

            btn_stalemate_light.Enabled = bianco;
            btn_surrender_light.Enabled = bianco;
            btn_stalemate_dark.Enabled = nero;
            btn_surrender_dark.Enabled = nero;
        }

        private void TerminaPartita()
        {
            _partitaFinita = true;
            _orologio.Stop();
            _cronoBianco.Stop();
            _cronoNero.Stop();
            AggiornaPulsanti();
        }

        private void btn_surrender_light_Click(object sender, EventArgs e)
        {
            DialogResult risultato = MessageBox.Show(
               "Sei sicuro di voler arrenderti?",
               "Conferma",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Warning
            );

            if (risultato == DialogResult.Yes)
            {
                MessageBox.Show("Il nero ha vinto!", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _partitaFinita = true;

                btn_stalemate_dark.Enabled = false;
                btn_stalemate_light.Enabled = false;
                btn_surrender_dark.Enabled = false;
                btn_surrender_light.Enabled = false;
            }
        }

        private void btn_surrender_dark_Click(object sender, EventArgs e)
        {
            DialogResult risultato = MessageBox.Show(
               "Sei sicuro di voler arrenderti?",
               "Conferma",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Warning
            );

            if (risultato == DialogResult.Yes)
            {
                MessageBox.Show("Il bianco ha vinto!", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _partitaFinita = true;

                btn_stalemate_dark.Enabled = false;
                btn_stalemate_light.Enabled = false;
                btn_surrender_dark.Enabled = false;
                btn_surrender_light.Enabled = false;
            }
        }

        private void btn_stalemate_light_Click_1(object sender, EventArgs e)
        {
            DialogResult risultato = MessageBox.Show(
                   giocatori.giocatore_vincente + " ti sta chiedendo una patta, accetti?",
                   "Conferma",
                   MessageBoxButtons.YesNo,
                   MessageBoxIcon.Warning
                );

            if (risultato == DialogResult.Yes)
            {
                MessageBox.Show("Patta", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _partitaFinita = true;

                btn_stalemate_dark.Enabled = false;
                btn_stalemate_light.Enabled = false;
                btn_surrender_dark.Enabled = false;
                btn_surrender_light.Enabled = false;
            }
        }

        private void btn_stalemate_dark_Click_1(object sender, EventArgs e)
        {
            DialogResult risultato = MessageBox.Show(
                   giocatori.giocatore_perdente + " ti sta chiedendo una patta, accetti?",
                   "Conferma",
                   MessageBoxButtons.YesNo,
                   MessageBoxIcon.Warning
                );

            if (risultato == DialogResult.Yes)
            {
                MessageBox.Show("Patta", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _partitaFinita = true;

                btn_stalemate_dark.Enabled = false;
                btn_stalemate_light.Enabled = false;
                btn_surrender_dark.Enabled = false;
                btn_surrender_light.Enabled = false;
            }
        }
    }
}
