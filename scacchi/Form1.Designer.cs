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
            this.lbl_n1.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_n1.Location = new System.Drawing.Point(40, 35);
            this.lbl_n1.Name = "lbl_n1";
            this.lbl_n1.Size = new System.Drawing.Size(370, 23);
            this.lbl_n1.TabIndex = 0;
            this.lbl_n1.Text = "Scegli il nome utente del giocatore 1: ";
            // 
            // lbl_n2
            // 
            this.lbl_n2.AutoSize = true;
            this.lbl_n2.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_n2.Location = new System.Drawing.Point(493, 35);
            this.lbl_n2.Name = "lbl_n2";
            this.lbl_n2.Size = new System.Drawing.Size(370, 23);
            this.lbl_n2.TabIndex = 1;
            this.lbl_n2.Text = "Scegli il nome utente del giocatore 2: ";
            // 
            // txt_nome1
            // 
            this.txt_nome1.Location = new System.Drawing.Point(139, 78);
            this.txt_nome1.Name = "txt_nome1";
            this.txt_nome1.Size = new System.Drawing.Size(179, 20);
            this.txt_nome1.TabIndex = 2;
            this.txt_nome1.TextChanged += new System.EventHandler(this.txt_nome1_TextChanged);
            // 
            // txt_nome2
            // 
            this.txt_nome2.Location = new System.Drawing.Point(588, 78);
            this.txt_nome2.Name = "txt_nome2";
            this.txt_nome2.Size = new System.Drawing.Size(179, 20);
            this.txt_nome2.TabIndex = 3;
            this.txt_nome2.TextChanged += new System.EventHandler(this.txt_nome2_TextChanged);
            // 
            // btn_conferma1
            // 
            this.btn_conferma1.Location = new System.Drawing.Point(176, 125);
            this.btn_conferma1.Name = "btn_conferma1";
            this.btn_conferma1.Size = new System.Drawing.Size(106, 40);
            this.btn_conferma1.TabIndex = 4;
            this.btn_conferma1.Text = "CONFERMA";
            this.btn_conferma1.UseVisualStyleBackColor = true;
            this.btn_conferma1.Click += new System.EventHandler(this.btn_conferma1_Click);
            // 
            // btn_conferma2
            // 
            this.btn_conferma2.Location = new System.Drawing.Point(622, 125);
            this.btn_conferma2.Name = "btn_conferma2";
            this.btn_conferma2.Size = new System.Drawing.Size(106, 40);
            this.btn_conferma2.TabIndex = 5;
            this.btn_conferma2.Text = "CONFERMA";
            this.btn_conferma2.UseVisualStyleBackColor = true;
            this.btn_conferma2.Click += new System.EventHandler(this.btn_conferma2_Click);
            // 
            // lbl_pronto
            // 
            this.lbl_pronto.AutoSize = true;
            this.lbl_pronto.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_pronto.Location = new System.Drawing.Point(341, 224);
            this.lbl_pronto.Name = "lbl_pronto";
            this.lbl_pronto.Size = new System.Drawing.Size(206, 23);
            this.lbl_pronto.TabIndex = 6;
            this.lbl_pronto.Text = "Giocatori pronti: 0...";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(889, 292);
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

