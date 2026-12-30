using System;
using System.Collections.Generic;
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
        }

        private List<PedoneInfo> _pedoni = new List<PedoneInfo>();
        private PedoneInfo _selezionato = null;
        private PedoneInfo _enPassant = null;
        private string _turno = "Light";
        private bool _partitaFinita = false;
        private Random _random = new Random();

        public scacchiera()
        {
            InitializeComponent();

            ClientSize = new Size(640, 760);
            BackColor = Color.Black;
            BackgroundImage = null;
            DoubleBuffered = true;
            pictureBox1.Visible = false;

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
                RegistraPedone(bianchi[i], "Light", i, 6, "Pedone");
                RegistraPedone(neri[i], "Dark", i, 1, "Pedone");
            }

            RegistraAltriPezzi();

            Paint += Scacchiera_Paint;
            MouseClick += Scacchiera_MouseClick;
            Shown += Scacchiera_Shown;

            Text = "Turno: Bianco";
        }

        private void Scacchiera_Shown(object sender, EventArgs e)
        {
            PosizionaTutti();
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
                        RegistraPedone(pb, "Light", colonna, 7, ordine[colonna]);
                    }
                    else
                    {
                        RegistraPedone(pb, "Dark", colonna, 0, ordine[colonna]);
                    }
                }
            }
        }

        private void RegistraPedone(PictureBox pb, string colore, int colonna, int riga, string nome)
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
            }
            else if (_selezionato != null)
            {
                TentaMossa(pezzo.Colonna, pezzo.Riga);
            }
        }

        private void Scacchiera_MouseClick(object sender, MouseEventArgs e)
        {
            if (_partitaFinita || _selezionato == null)
            {
                return;
            }

            int colonna = e.X / 80;
            if (e.Y < 60)
            {
                return;
            }

            int riga = (e.Y - 60) / 80;

            if (colonna < 8 && riga < 8)
            {
                TentaMossa(Vista(colonna), Vista(riga));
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
            pezzo.Controllo.BackColor = Color.Transparent;
            _selezionato = null;

            if (pezzo.nome_pedina == "Pedone" && (riga == 0 || riga == 7))
            {
                Promuovi(pezzo);
            }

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

            PosizionaTutti();
            Invalidate(true);

            if (HaMosse(_turno) == false)
            {
                _partitaFinita = true;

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
    }
}