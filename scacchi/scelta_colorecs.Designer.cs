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
            this.img_dado1 = new System.Windows.Forms.PictureBox();
            this.img_dado2 = new System.Windows.Forms.PictureBox();
            this.lbl_giocatore = new System.Windows.Forms.Label();
            this.btn_tira = new System.Windows.Forms.Button();
            this.lbl_risulato = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.img_dado1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.img_dado2)).BeginInit();
            this.SuspendLayout();
            // 
            // img_dado1
            // 
            this.img_dado1.Image = global::scacchi.Properties.Resources.dice6;
            this.img_dado1.Location = new System.Drawing.Point(264, 162);
            this.img_dado1.Name = "img_dado1";
            this.img_dado1.Size = new System.Drawing.Size(123, 111);
            this.img_dado1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.img_dado1.TabIndex = 0;
            this.img_dado1.TabStop = false;
            // 
            // img_dado2
            // 
            this.img_dado2.Image = global::scacchi.Properties.Resources.dice1;
            this.img_dado2.Location = new System.Drawing.Point(445, 162);
            this.img_dado2.Name = "img_dado2";
            this.img_dado2.Size = new System.Drawing.Size(120, 111);
            this.img_dado2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.img_dado2.TabIndex = 1;
            this.img_dado2.TabStop = false;
            // 
            // lbl_giocatore
            // 
            this.lbl_giocatore.AutoSize = true;
            this.lbl_giocatore.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_giocatore.Location = new System.Drawing.Point(39, 34);
            this.lbl_giocatore.Name = "lbl_giocatore";
            this.lbl_giocatore.Size = new System.Drawing.Size(52, 18);
            this.lbl_giocatore.TabIndex = 2;
            this.lbl_giocatore.Text = "label1";
            // 
            // btn_tira
            // 
            this.btn_tira.Location = new System.Drawing.Point(264, 321);
            this.btn_tira.Name = "btn_tira";
            this.btn_tira.Size = new System.Drawing.Size(301, 75);
            this.btn_tira.TabIndex = 3;
            this.btn_tira.Text = "TIRA";
            this.btn_tira.UseVisualStyleBackColor = true;
            this.btn_tira.Click += new System.EventHandler(this.btn_tira_Click);
            // 
            // lbl_risulato
            // 
            this.lbl_risulato.AutoSize = true;
            this.lbl_risulato.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_risulato.Location = new System.Drawing.Point(355, 411);
            this.lbl_risulato.Name = "lbl_risulato";
            this.lbl_risulato.Size = new System.Drawing.Size(106, 18);
            this.lbl_risulato.TabIndex = 4;
            this.lbl_risulato.Text = "RISULTATO";
            // 
            // scelta_colorecs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lbl_risulato);
            this.Controls.Add(this.btn_tira);
            this.Controls.Add(this.lbl_giocatore);
            this.Controls.Add(this.img_dado2);
            this.Controls.Add(this.img_dado1);
            this.Name = "scelta_colorecs";
            this.Text = "scelta_colorecs";
            ((System.ComponentModel.ISupportInitialize)(this.img_dado1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.img_dado2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox img_dado1;
        private System.Windows.Forms.PictureBox img_dado2;
        private System.Windows.Forms.Label lbl_giocatore;
        private System.Windows.Forms.Button btn_tira;
        private System.Windows.Forms.Label lbl_risulato;
    }
}