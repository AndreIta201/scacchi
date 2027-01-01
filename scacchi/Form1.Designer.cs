namespace scacchi
{
    partial class Form1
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
            this.lbl_n2 = new System.Windows.Forms.Label();
            this.txt_nome1 = new System.Windows.Forms.TextBox();
            this.txt_nome2 = new System.Windows.Forms.TextBox();
            this.btn_conferma1 = new System.Windows.Forms.Button();
            this.btn_conferma2 = new System.Windows.Forms.Button();
            this.lbl_pronto = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_n1
            // 
            this.lbl_n1.AutoSize = true;
            this.lbl_n1.BackColor = System.Drawing.Color.Transparent;
            this.lbl_n1.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_n1.Location = new System.Drawing.Point(29, 46);
            this.lbl_n1.Name = "lbl_n1";
            this.lbl_n1.Size = new System.Drawing.Size(251, 46);
            this.lbl_n1.TabIndex = 0;
            this.lbl_n1.Text = "Scegli il nome utente del \r\ngiocatore 1: ";
            this.lbl_n1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_n2
            // 
            this.lbl_n2.AutoSize = true;
            this.lbl_n2.BackColor = System.Drawing.Color.Transparent;
            this.lbl_n2.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_n2.Location = new System.Drawing.Point(400, 46);
            this.lbl_n2.Name = "lbl_n2";
            this.lbl_n2.Size = new System.Drawing.Size(251, 46);
            this.lbl_n2.TabIndex = 1;
            this.lbl_n2.Text = "Scegli il nome utente del \r\ngiocatore 2: ";
            this.lbl_n2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_nome1
            // 
            this.txt_nome1.BackColor = System.Drawing.Color.Green;
            this.txt_nome1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nome1.Location = new System.Drawing.Point(58, 118);
            this.txt_nome1.Name = "txt_nome1";
            this.txt_nome1.Size = new System.Drawing.Size(179, 26);
            this.txt_nome1.TabIndex = 2;
            this.txt_nome1.TextChanged += new System.EventHandler(this.txt_nome1_TextChanged);
            // 
            // txt_nome2
            // 
            this.txt_nome2.BackColor = System.Drawing.Color.Green;
            this.txt_nome2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nome2.Location = new System.Drawing.Point(430, 118);
            this.txt_nome2.Name = "txt_nome2";
            this.txt_nome2.Size = new System.Drawing.Size(179, 26);
            this.txt_nome2.TabIndex = 3;
            this.txt_nome2.TextChanged += new System.EventHandler(this.txt_nome2_TextChanged);
            // 
            // btn_conferma1
            // 
            this.btn_conferma1.BackColor = System.Drawing.Color.Green;
            this.btn_conferma1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_conferma1.Location = new System.Drawing.Point(86, 165);
            this.btn_conferma1.Name = "btn_conferma1";
            this.btn_conferma1.Size = new System.Drawing.Size(120, 65);
            this.btn_conferma1.TabIndex = 4;
            this.btn_conferma1.Text = "CONFERMA";
            this.btn_conferma1.UseVisualStyleBackColor = false;
            this.btn_conferma1.Click += new System.EventHandler(this.btn_conferma1_Click);
            // 
            // btn_conferma2
            // 
            this.btn_conferma2.BackColor = System.Drawing.Color.Green;
            this.btn_conferma2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_conferma2.Location = new System.Drawing.Point(459, 165);
            this.btn_conferma2.Name = "btn_conferma2";
            this.btn_conferma2.Size = new System.Drawing.Size(120, 65);
            this.btn_conferma2.TabIndex = 5;
            this.btn_conferma2.Text = "CONFERMA";
            this.btn_conferma2.UseVisualStyleBackColor = false;
            this.btn_conferma2.Click += new System.EventHandler(this.btn_conferma2_Click);
            // 
            // lbl_pronto
            // 
            this.lbl_pronto.AutoSize = true;
            this.lbl_pronto.BackColor = System.Drawing.Color.Transparent;
            this.lbl_pronto.Font = new System.Drawing.Font("Mongolian Baiti", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_pronto.ForeColor = System.Drawing.Color.Black;
            this.lbl_pronto.Location = new System.Drawing.Point(176, 306);
            this.lbl_pronto.Name = "lbl_pronto";
            this.lbl_pronto.Size = new System.Drawing.Size(341, 40);
            this.lbl_pronto.TabIndex = 6;
            this.lbl_pronto.Text = "Giocatori pronti: 0...";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::scacchi.Properties.Resources.sfondo_form_1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(672, 386);
            this.Controls.Add(this.lbl_pronto);
            this.Controls.Add(this.btn_conferma2);
            this.Controls.Add(this.btn_conferma1);
            this.Controls.Add(this.txt_nome2);
            this.Controls.Add(this.txt_nome1);
            this.Controls.Add(this.lbl_n2);
            this.Controls.Add(this.lbl_n1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_n1;
        private System.Windows.Forms.Label lbl_n2;
        private System.Windows.Forms.TextBox txt_nome1;
        private System.Windows.Forms.TextBox txt_nome2;
        private System.Windows.Forms.Button btn_conferma1;
        private System.Windows.Forms.Button btn_conferma2;
        private System.Windows.Forms.Label lbl_pronto;
    }
}

