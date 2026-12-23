using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace scacchi
{
    public partial class scacchiera : Form
    {
        private const int Bordo = 0;

        private class PedoneInfo
        {
            public PictureBox Controllo { get; set; }
            public string Colore { get; set; }
            public int Colonna { get; set; }
            public int Riga { get; set; }
            public string nome_pedina { get; set; }
        }

        private readonly List<PedoneInfo> _pedoni = new List<PedoneInfo>();
        private PedoneInfo _selezionato = null;
        private PedoneInfo _enPassant = null; // pedone appena avanzato di 2
        private string _turno = "Light";
        private bool _partitaFinita = false;

        private float LarghezzaCasella => (ClientSize.Width - 2 * Bordo) / 8f;
        private float AltezzaCasella => (ClientSize.Height - 2 * Bordo) / 8f;

        public scacchiera()
        {
            InitializeComponent();

            ClientSize = new Size(640, 640);
            BackgroundImageLayout = ImageLayout.Stretch;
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

            MouseClick += Scacchiera_MouseClick;
            Shown += (s, e) => PosizionaTutti();

            Text = "Turno: Bianco";
        }

       
        private void RegistraAltriPezzi()
        {
            string[] ordine = { "Torre", "Cavallo", "Alfiere", "Regina", "Re", "Alfiere", "Cavallo", "Torre" };

            var altri = Controls.OfType<PictureBox>()
                .Where(pb => pb != pictureBox1 && !(pb.Tag is PedoneInfo))
                .ToList();

            foreach (var pb in altri)
            {
                int colonna = (int)((pb.Left + pb.Width / 2) / LarghezzaCasella);
                colonna = Math.Max(0, Math.Min(7, colonna));
                bool bianco = pb.Top + pb.Height / 2 > ClientSize.Height / 2;

                RegistraPedone(pb, bianco ? "Light" : "Dark", colonna, bianco ? 7 : 0, ordine[colonna]);
            }
        }

        private void RegistraPedone(PictureBox pb, string colore, int colonna, int riga, string nome)
        {
            var info = new PedoneInfo
            {
                Controllo = pb,
                Colore = colore,
                Colonna = colonna,
                Riga = riga,
                nome_pedina = nome
            };
            pb.Tag = info;
            pb.SizeMode = PictureBoxSizeMode.Zoom;
            pb.Size = new Size(70, 70);
            pb.Click += Pedone_Click;
            pb.Paint += Pedone_Paint;
            _pedoni.Add(info);
        }

        private void PosizionaTutti()
        {
            foreach (var pedone in _pedoni)
                PosizionaPedone(pedone);
        }

        private void PosizionaPedone(PedoneInfo pedone)
        {
            int x = (int)(Bordo + (pedone.Colonna + 0.5f) * LarghezzaCasella);
            int y = (int)(Bordo + (pedone.Riga + 0.5f) * AltezzaCasella);

            pedone.Controllo.Location = new Point(
                x - pedone.Controllo.Width / 2,
                y - pedone.Controllo.Height / 2);
            pedone.Controllo.BringToFront();
        }

        private PedoneInfo PedoneIn(int colonna, int riga)
        {
            return _pedoni.FirstOrDefault(p => p.Colonna == colonna && p.Riga == riga);
        }

        private void Pedone_Click(object sender, EventArgs e)
        {
            if (_partitaFinita) return;

            var pedone = (sender as PictureBox)?.Tag as PedoneInfo;
            if (pedone == null) return;

            if (pedone.Colore == _turno)
            {
                var precedente = _selezionato;
                _selezionato = (_selezionato == pedone) ? null : pedone;
                precedente?.Controllo.Invalidate();
                pedone.Controllo.Invalidate();
            }
            else if (_selezionato != null)
            {
                TentaMossa(pedone.Colonna, pedone.Riga);
            }
        }

        private void Scacchiera_MouseClick(object sender, MouseEventArgs e)
        {
            if (_partitaFinita || _selezionato == null) return;

            int colonna = (int)Math.Floor((e.X - Bordo) / LarghezzaCasella);
            int riga = (int)Math.Floor((e.Y - Bordo) / AltezzaCasella);

            if (colonna < 0 || colonna > 7 || riga < 0 || riga > 7) return;

            TentaMossa(colonna, riga);
        }

        private bool MossaValida(PedoneInfo pedone, int colonna, int riga, out PedoneInfo catturato)
        {
            catturato = null;

            if (pedone.nome_pedina != "Pedone")
            {
                if (!RegolaPezzo(pedone, colonna, riga)) return false;
                catturato = PedoneIn(colonna, riga);
                return true;
            }

            int direzione = pedone.Colore == "Light" ? -1 : 1;
            int rigaPartenza = pedone.Colore == "Light" ? 6 : 1;
            int deltaColonna = colonna - pedone.Colonna;
            int deltaRiga = riga - pedone.Riga;
            PedoneInfo destinazione = PedoneIn(colonna, riga);

            if (deltaColonna == 0 && deltaRiga == direzione)
                return destinazione == null;

            if (deltaColonna == 0 && deltaRiga == 2 * direzione && pedone.Riga == rigaPartenza)
                return destinazione == null && PedoneIn(colonna, pedone.Riga + direzione) == null;

            if (Math.Abs(deltaColonna) == 1 && deltaRiga == direzione)
            {
                if (destinazione != null)
                {
                    if (destinazione.Colore == pedone.Colore) return false;
                    catturato = destinazione;
                    return true;
                }

                // Presa al varco
                PedoneInfo accanto = PedoneIn(colonna, pedone.Riga);
                if (accanto != null && accanto == _enPassant && accanto.Colore != pedone.Colore)
                {
                    catturato = accanto;
                    return true;
                }
            }

            return false;
        }

        private bool RegolaPezzo(PedoneInfo pezzo, int colonna, int riga)
        {
            int dc = Math.Abs(colonna - pezzo.Colonna);
            int dr = Math.Abs(riga - pezzo.Riga);
            if (dc == 0 && dr == 0) return false;

            PedoneInfo destinazione = PedoneIn(colonna, riga);
            if (destinazione != null && destinazione.Colore == pezzo.Colore) return false;

            switch (pezzo.nome_pedina)
            {
                case "Cavallo": return dc * dr == 2;
                case "Re": return dc <= 1 && dr <= 1;
                case "Torre": return (dc == 0 || dr == 0) && PercorsoLibero(pezzo, colonna, riga);
                case "Alfiere": return dc == dr && PercorsoLibero(pezzo, colonna, riga);
                case "Regina": return (dc == 0 || dr == 0 || dc == dr) && PercorsoLibero(pezzo, colonna, riga);
                default: return false;
            }
        }

        private bool PercorsoLibero(PedoneInfo pezzo, int colonna, int riga)
        {
            int passoC = Math.Sign(colonna - pezzo.Colonna);
            int passoR = Math.Sign(riga - pezzo.Riga);

            for (int c = pezzo.Colonna + passoC, r = pezzo.Riga + passoR;
                 c != colonna || r != riga;
                 c += passoC, r += passoR)
            {
                if (PedoneIn(c, r) != null) return false;
            }
            return true;
        }
        private bool CasellaAttaccata(int colonna, int riga, string attaccante)
        {
            foreach (var p in _pedoni.Where(x => x.Colore == attaccante))
            {
                if (p.nome_pedina == "Pedone")
                {
                    // Il pedone attacca solo in diagonale
                    int direzione = p.Colore == "Light" ? -1 : 1;
                    if (Math.Abs(colonna - p.Colonna) == 1 && riga - p.Riga == direzione)
                        return true;
                }
                else if (RegolaPezzo(p, colonna, riga))
                    return true;
            }
            return false;
        }

        private bool InScacco(string colore)
        {
            var re = _pedoni.FirstOrDefault(p => p.nome_pedina == "Re" && p.Colore == colore);
            string avversario = colore == "Light" ? "Dark" : "Light";
            return re != null && CasellaAttaccata(re.Colonna, re.Riga, avversario);
        }

        private bool MossaLegale(PedoneInfo pezzo, int colonna, int riga, out PedoneInfo catturato)
        {
            if (!MossaValida(pezzo, colonna, riga, out catturato)) return false;

            // Provo la mossa, controllo il re e poi annullo
            int vecchiaColonna = pezzo.Colonna, vecchiaRiga = pezzo.Riga;
            if (catturato != null) _pedoni.Remove(catturato);
            pezzo.Colonna = colonna;
            pezzo.Riga = riga;

            bool scacco = InScacco(pezzo.Colore);

            pezzo.Colonna = vecchiaColonna;
            pezzo.Riga = vecchiaRiga;
            if (catturato != null) _pedoni.Add(catturato);

            return !scacco;
        }
        private bool HaMosse(string colore)
        {
            foreach (var pezzo in _pedoni.Where(p => p.Colore == colore).ToList())
                for (int colonna = 0; colonna < 8; colonna++)
                    for (int riga = 0; riga < 8; riga++)
                        if (MossaLegale(pezzo, colonna, riga, out _))
                            return true;
            return false;
        }
        private void TentaMossa(int colonna, int riga)
        {
            var pedone = _selezionato;
            if (!MossaValida(pedone, colonna, riga, out PedoneInfo catturato)) return;

            if (catturato != null)
            {
                catturato.Controllo.Visible = false;
                _pedoni.Remove(catturato);
            }

            bool doppioPasso = pedone.nome_pedina == "Pedone" && Math.Abs(riga - pedone.Riga) == 2;
            _enPassant = doppioPasso ? pedone : null;

            pedone.Colonna = colonna;
            pedone.Riga = riga;
            PosizionaPedone(pedone);

            _selezionato = null;
            pedone.Controllo.Invalidate();

            if (catturato != null && catturato.nome_pedina == "Re")
            {
                FinePartita($"Vince il {(pedone.Colore == "Light" ? "Bianco" : "Nero")}!");
                return;
            }

            // Promozione: il pedone in fondo diventa regina
            if (pedone.nome_pedina == "Pedone" && (riga == 0 || riga == 7))
                Promuovi(pedone);

            _turno = _turno == "Light" ? "Dark" : "Light";
            Text = "Turno: " + (_turno == "Light" ? "Bianco" : "Nero");

            if (!HaMosse(_turno))
                FinePartita(InScacco(_turno) ? "Scacco matto!" : "Patta per stallo.");
            else if (InScacco(_turno))
                Text += " - Scacco!";
        }

        private void Promuovi(PedoneInfo pedone)
        {
            pedone.nome_pedina = "Regina";

            var regina = Controls.OfType<PictureBox>().FirstOrDefault(pb =>
                pb.Tag is PedoneInfo info && info != pedone &&
                info.Colore == pedone.Colore && info.nome_pedina == "Regina");

            if (regina == null) return;
            pedone.Controllo.Image = regina.Image;
            pedone.Controllo.BackgroundImage = regina.BackgroundImage;
        }

        

        private void FinePartita(string messaggio)
        {
            _partitaFinita = true;
            Text = messaggio;
            MessageBox.Show(messaggio);
        }

        private void Pedone_Paint(object sender, PaintEventArgs e)
        {
            var pb = sender as PictureBox;
            if (pb == null || _selezionato == null || pb.Tag != _selezionato) return;

            using (var pen = new Pen(Color.Gold, 3))
                e.Graphics.DrawRectangle(pen, 1, 1, pb.Width - 3, pb.Height - 3);
        }
    }
}