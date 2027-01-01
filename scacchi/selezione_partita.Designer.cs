namespace scacchi
{
    partial class selezione_partita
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
            this.lbl_n1 = new System.Windows.Forms.Label();
            this.btn_rapid = new System.Windows.Forms.Button();
            this.btn_blitz = new System.Windows.Forms.Button();
            this.btn_bullet = new System.Windows.Forms.Button();
            this.btn_help = new System.Windows.Forms.Button();
            this.gpb_help = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gpb_help.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_n1
            // 
            this.lbl_n1.AutoSize = true;
            this.lbl_n1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.lbl_n1.Font = new System.Drawing.Font("Mongolian Baiti", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_n1.ForeColor = System.Drawing.SystemColors.MenuText;
            this.lbl_n1.Location = new System.Drawing.Point(57, 55);
            this.lbl_n1.Name = "lbl_n1";
            this.lbl_n1.Size = new System.Drawing.Size(364, 29);
            this.lbl_n1.TabIndex = 0;
            this.lbl_n1.Text = "Che modalità volete giocare?";
            // 
            // btn_rapid
            // 
            this.btn_rapid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btn_rapid.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_rapid.Location = new System.Drawing.Point(31, 164);
            this.btn_rapid.Name = "btn_rapid";
            this.btn_rapid.Size = new System.Drawing.Size(97, 47);
            this.btn_rapid.TabIndex = 1;
            this.btn_rapid.Text = "RAPID";
            this.btn_rapid.UseVisualStyleBackColor = false;
            this.btn_rapid.Click += new System.EventHandler(this.btn_rapid_Click);
            // 
            // btn_blitz
            // 
            this.btn_blitz.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btn_blitz.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_blitz.Location = new System.Drawing.Point(338, 164);
            this.btn_blitz.Name = "btn_blitz";
            this.btn_blitz.Size = new System.Drawing.Size(97, 47);
            this.btn_blitz.TabIndex = 2;
            this.btn_blitz.Text = "BLITZ";
            this.btn_blitz.UseVisualStyleBackColor = false;
            this.btn_blitz.Click += new System.EventHandler(this.btn_blitz_Click);
            // 
            // btn_bullet
            // 
            this.btn_bullet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btn_bullet.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_bullet.Location = new System.Drawing.Point(189, 164);
            this.btn_bullet.Name = "btn_bullet";
            this.btn_bullet.Size = new System.Drawing.Size(97, 47);
            this.btn_bullet.TabIndex = 3;
            this.btn_bullet.Text = "BULLET";
            this.btn_bullet.UseVisualStyleBackColor = false;
            this.btn_bullet.Click += new System.EventHandler(this.btn_bullet_Click);
            // 
            // btn_help
            // 
            this.btn_help.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.btn_help.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_help.Location = new System.Drawing.Point(12, 12);
            this.btn_help.Name = "btn_help";
            this.btn_help.Size = new System.Drawing.Size(42, 38);
            this.btn_help.TabIndex = 4;
            this.btn_help.Text = "?";
            this.btn_help.UseVisualStyleBackColor = false;
            this.btn_help.Click += new System.EventHandler(this.btn_help_Click);
            // 
            // gpb_help
            // 
            this.gpb_help.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.gpb_help.Controls.Add(this.label1);
            this.gpb_help.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gpb_help.Location = new System.Drawing.Point(50, 55);
            this.gpb_help.Name = "gpb_help";
            this.gpb_help.Size = new System.Drawing.Size(408, 220);
            this.gpb_help.TabIndex = 5;
            this.gpb_help.TabStop = false;
            this.gpb_help.Text = "Spiegazione modalità";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Mongolian Baiti", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(-4, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(412, 140);
            this.label1.TabIndex = 0;
            this.label1.Text = "Principalemente ci sono 3 modalità di gioco:\r\n\r\n- Rapid (partita di scacchi che d" +
    "ura 10 minuti).\r\n\r\n- Bullet (partita di scacchi che dura 3 minuti).\r\n\r\n- Blitz (" +
    "partita di scacchi che dura 1 minuto).";
            // 
            // selezione_partita
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::scacchi.Properties.Resources.caro_kann_defense_2_d5;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(470, 311);
            this.Controls.Add(this.gpb_help);
            this.Controls.Add(this.btn_help);
            this.Controls.Add(this.btn_bullet);
            this.Controls.Add(this.btn_blitz);
            this.Controls.Add(this.btn_rapid);
            this.Controls.Add(this.lbl_n1);
            this.Name = "selezione_partita";
            this.Text = "Form2";
            this.gpb_help.ResumeLayout(false);
            this.gpb_help.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_n1;
        private System.Windows.Forms.Button btn_rapid;
        private System.Windows.Forms.Button btn_blitz;
        private System.Windows.Forms.Button btn_bullet;
        private System.Windows.Forms.Button btn_help;
        private System.Windows.Forms.GroupBox gpb_help;
        private System.Windows.Forms.Label label1;
    }
}