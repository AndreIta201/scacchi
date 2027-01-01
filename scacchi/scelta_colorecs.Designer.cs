namespace scacchi
{
    partial class scelta_colorecs
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_giocatore = new System.Windows.Forms.Label();
            this.btn_tira = new System.Windows.Forms.Button();
            this.lbl_risulato = new System.Windows.Forms.Label();
            this.lbl_countdown = new System.Windows.Forms.Label();
            this.img_dado2 = new System.Windows.Forms.PictureBox();
            this.img_dado1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.img_dado2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.img_dado1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_giocatore
            // 
            this.lbl_giocatore.AutoSize = true;
            this.lbl_giocatore.BackColor = System.Drawing.Color.Transparent;
            this.lbl_giocatore.Font = new System.Drawing.Font("Mongolian Baiti", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_giocatore.Location = new System.Drawing.Point(2, 9);
            this.lbl_giocatore.Name = "lbl_giocatore";
            this.lbl_giocatore.Size = new System.Drawing.Size(0, 34);
            this.lbl_giocatore.TabIndex = 2;
            // 
            // btn_tira
            // 
            this.btn_tira.BackColor = System.Drawing.Color.BlueViolet;
            this.btn_tira.Font = new System.Drawing.Font("Mongolian Baiti", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_tira.Location = new System.Drawing.Point(199, 253);
            this.btn_tira.Name = "btn_tira";
            this.btn_tira.Size = new System.Drawing.Size(301, 75);
            this.btn_tira.TabIndex = 3;
            this.btn_tira.Text = "TIRA";
            this.btn_tira.UseVisualStyleBackColor = false;
            this.btn_tira.Click += new System.EventHandler(this.btn_tira_Click);
            // 
            // lbl_risulato
            // 
            this.lbl_risulato.AutoSize = true;
            this.lbl_risulato.BackColor = System.Drawing.Color.Transparent;
            this.lbl_risulato.Font = new System.Drawing.Font("Mongolian Baiti", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_risulato.Location = new System.Drawing.Point(226, 371);
            this.lbl_risulato.Name = "lbl_risulato";
            this.lbl_risulato.Size = new System.Drawing.Size(175, 29);
            this.lbl_risulato.TabIndex = 4;
            this.lbl_risulato.Text = "RISULTATO";
            // 
            // lbl_countdown
            // 
            this.lbl_countdown.AutoSize = true;
            this.lbl_countdown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.lbl_countdown.Font = new System.Drawing.Font("Microsoft Sans Serif", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_countdown.ForeColor = System.Drawing.SystemColors.Info;
            this.lbl_countdown.Location = new System.Drawing.Point(12, 146);
            this.lbl_countdown.Name = "lbl_countdown";
            this.lbl_countdown.Size = new System.Drawing.Size(0, 108);
            this.lbl_countdown.TabIndex = 5;
            // 
            // img_dado2
            // 
            this.img_dado2.Image = global::scacchi.Properties.Resources.dice1;
            this.img_dado2.Location = new System.Drawing.Point(398, 94);
            this.img_dado2.Name = "img_dado2";
            this.img_dado2.Size = new System.Drawing.Size(129, 119);
            this.img_dado2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.img_dado2.TabIndex = 1;
            this.img_dado2.TabStop = false;
            // 
            // img_dado1
            // 
            this.img_dado1.Image = global::scacchi.Properties.Resources.dice6;
            this.img_dado1.Location = new System.Drawing.Point(170, 94);
            this.img_dado1.Name = "img_dado1";
            this.img_dado1.Size = new System.Drawing.Size(132, 119);
            this.img_dado1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.img_dado1.TabIndex = 0;
            this.img_dado1.TabStop = false;
            // 
            // scelta_colorecs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::scacchi.Properties.Resources.purple_chess_board_vector_hipster_purple_chess_board_vector_chess_board_pattern_143090552;
            this.ClientSize = new System.Drawing.Size(698, 500);
            this.Controls.Add(this.lbl_countdown);
            this.Controls.Add(this.lbl_risulato);
            this.Controls.Add(this.btn_tira);
            this.Controls.Add(this.lbl_giocatore);
            this.Controls.Add(this.img_dado2);
            this.Controls.Add(this.img_dado1);
            this.Name = "scelta_colorecs";
            this.Text = "scelta_colorecs";
            ((System.ComponentModel.ISupportInitialize)(this.img_dado2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.img_dado1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbl_giocatore;
        private System.Windows.Forms.Button btn_tira;
        private System.Windows.Forms.Label lbl_risulato;
        private System.Windows.Forms.PictureBox img_dado2;
        private System.Windows.Forms.PictureBox img_dado1;
        private System.Windows.Forms.Label lbl_countdown;
    }
}