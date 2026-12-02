namespace gestione_conti_correnti
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbx_n1 = new System.Windows.Forms.ListBox();
            this.lbx_n2 = new System.Windows.Forms.ListBox();
            this.lbx_n3 = new System.Windows.Forms.ListBox();
            this.btn_n1 = new System.Windows.Forms.Button();
            this.lbl_n2 = new System.Windows.Forms.Label();
            this.lbl_n3 = new System.Windows.Forms.Label();
            this.txt_nome = new System.Windows.Forms.TextBox();
            this.txt_numero = new System.Windows.Forms.TextBox();
            this.txt_saldo = new System.Windows.Forms.TextBox();
            this.lbl_visualizza = new System.Windows.Forms.Label();
            this.lbl_n1 = new System.Windows.Forms.Label();
            this.btn_n3 = new System.Windows.Forms.Button();
            this.btn_n2 = new System.Windows.Forms.Button();
            this.btn_n5 = new System.Windows.Forms.Button();
            this.btn_n4 = new System.Windows.Forms.Button();
            this.btn_n6 = new System.Windows.Forms.Button();
            this.lbl_modifica1 = new System.Windows.Forms.Label();
            this.txt_modifica_nome = new System.Windows.Forms.TextBox();
            this.btn_conferma = new System.Windows.Forms.Button();
            this.lbl_modifica2 = new System.Windows.Forms.Label();
            this.lbl_modifica3 = new System.Windows.Forms.Label();
            this.txt_modifica_numero = new System.Windows.Forms.TextBox();
            this.txt_modifica_saldo = new System.Windows.Forms.TextBox();
            this.btn_conferma2 = new System.Windows.Forms.Button();
            this.btn_conferma3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbx_n1
            // 
            this.lbx_n1.FormattingEnabled = true;
            this.lbx_n1.ItemHeight = 16;
            this.lbx_n1.Location = new System.Drawing.Point(76, 46);
            this.lbx_n1.Margin = new System.Windows.Forms.Padding(4);
            this.lbx_n1.Name = "lbx_n1";
            this.lbx_n1.Size = new System.Drawing.Size(159, 116);
            this.lbx_n1.TabIndex = 0;
            this.lbx_n1.SelectedIndexChanged += new System.EventHandler(this.lbx_n1_SelectedIndexChanged);
            // 
            // lbx_n2
            // 
            this.lbx_n2.FormattingEnabled = true;
            this.lbx_n2.ItemHeight = 16;
            this.lbx_n2.Location = new System.Drawing.Point(415, 46);
            this.lbx_n2.Margin = new System.Windows.Forms.Padding(4);
            this.lbx_n2.Name = "lbx_n2";
            this.lbx_n2.Size = new System.Drawing.Size(159, 116);
            this.lbx_n2.TabIndex = 1;
            this.lbx_n2.SelectedIndexChanged += new System.EventHandler(this.lbx_n2_SelectedIndexChanged);
            // 
            // lbx_n3
            // 
            this.lbx_n3.FormattingEnabled = true;
            this.lbx_n3.ItemHeight = 16;
            this.lbx_n3.Location = new System.Drawing.Point(732, 46);
            this.lbx_n3.Margin = new System.Windows.Forms.Padding(4);
            this.lbx_n3.Name = "lbx_n3";
            this.lbx_n3.Size = new System.Drawing.Size(159, 116);
            this.lbx_n3.TabIndex = 2;
            this.lbx_n3.SelectedIndexChanged += new System.EventHandler(this.lbx_n3_SelectedIndexChanged);
            // 
            // btn_n1
            // 
            this.btn_n1.Location = new System.Drawing.Point(138, 400);
            this.btn_n1.Margin = new System.Windows.Forms.Padding(4);
            this.btn_n1.Name = "btn_n1";
            this.btn_n1.Size = new System.Drawing.Size(231, 63);
            this.btn_n1.TabIndex = 3;
            this.btn_n1.Text = "visualizza\r\nNome e cognome+Saldo\r\ninserendo il Numero\r\n";
            this.btn_n1.UseVisualStyleBackColor = true;
            this.btn_n1.Click += new System.EventHandler(this.btn_n1_Click);
            // 
            // lbl_n2
            // 
            this.lbl_n2.AutoSize = true;
            this.lbl_n2.Location = new System.Drawing.Point(467, 11);
            this.lbl_n2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_n2.Name = "lbl_n2";
            this.lbl_n2.Size = new System.Drawing.Size(55, 16);
            this.lbl_n2.TabIndex = 5;
            this.lbl_n2.Text = "Numero";
            // 
            // lbl_n3
            // 
            this.lbl_n3.AutoSize = true;
            this.lbl_n3.Location = new System.Drawing.Point(848, 11);
            this.lbl_n3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_n3.Name = "lbl_n3";
            this.lbl_n3.Size = new System.Drawing.Size(43, 16);
            this.lbl_n3.TabIndex = 6;
            this.lbl_n3.Text = "Saldo";
            // 
            // txt_nome
            // 
            this.txt_nome.Location = new System.Drawing.Point(76, 185);
            this.txt_nome.Margin = new System.Windows.Forms.Padding(4);
            this.txt_nome.Name = "txt_nome";
            this.txt_nome.Size = new System.Drawing.Size(159, 22);
            this.txt_nome.TabIndex = 7;
            // 
            // txt_numero
            // 
            this.txt_numero.Location = new System.Drawing.Point(416, 185);
            this.txt_numero.Margin = new System.Windows.Forms.Padding(4);
            this.txt_numero.Name = "txt_numero";
            this.txt_numero.Size = new System.Drawing.Size(157, 22);
            this.txt_numero.TabIndex = 8;
            // 
            // txt_saldo
            // 
            this.txt_saldo.Location = new System.Drawing.Point(732, 185);
            this.txt_saldo.Margin = new System.Windows.Forms.Padding(4);
            this.txt_saldo.Name = "txt_saldo";
            this.txt_saldo.Size = new System.Drawing.Size(159, 22);
            this.txt_saldo.TabIndex = 9;
            // 
            // lbl_visualizza
            // 
            this.lbl_visualizza.AutoSize = true;
            this.lbl_visualizza.Location = new System.Drawing.Point(459, 567);
            this.lbl_visualizza.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_visualizza.Name = "lbl_visualizza";
            this.lbl_visualizza.Size = new System.Drawing.Size(69, 16);
            this.lbl_visualizza.TabIndex = 10;
            this.lbl_visualizza.Text = "*Risultato*";
            // 
            // lbl_n1
            // 
            this.lbl_n1.AutoSize = true;
            this.lbl_n1.Location = new System.Drawing.Point(76, 11);
            this.lbl_n1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_n1.Name = "lbl_n1";
            this.lbl_n1.Size = new System.Drawing.Size(115, 16);
            this.lbl_n1.TabIndex = 11;
            this.lbl_n1.Text = "Nome e cognome";
            // 
            // btn_n3
            // 
            this.btn_n3.Location = new System.Drawing.Point(616, 400);
            this.btn_n3.Margin = new System.Windows.Forms.Padding(4);
            this.btn_n3.Name = "btn_n3";
            this.btn_n3.Size = new System.Drawing.Size(231, 63);
            this.btn_n3.TabIndex = 12;
            this.btn_n3.Text = "visualizza\r\nconto in rosso";
            this.btn_n3.UseVisualStyleBackColor = true;
            this.btn_n3.Click += new System.EventHandler(this.btn_n3_Click);
            // 
            // btn_n2
            // 
            this.btn_n2.Location = new System.Drawing.Point(377, 400);
            this.btn_n2.Margin = new System.Windows.Forms.Padding(4);
            this.btn_n2.Name = "btn_n2";
            this.btn_n2.Size = new System.Drawing.Size(231, 63);
            this.btn_n2.TabIndex = 13;
            this.btn_n2.Text = "visualizza\r\nNumero+Saldo\r\nInserendo il Nome\r\n";
            this.btn_n2.UseVisualStyleBackColor = true;
            this.btn_n2.Click += new System.EventHandler(this.btn_n2_Click);
            // 
            // btn_n5
            // 
            this.btn_n5.Location = new System.Drawing.Point(377, 470);
            this.btn_n5.Margin = new System.Windows.Forms.Padding(4);
            this.btn_n5.Name = "btn_n5";
            this.btn_n5.Size = new System.Drawing.Size(231, 63);
            this.btn_n5.TabIndex = 14;
            this.btn_n5.Text = "visualizza\r\nmedia dei saldi\r\n\r\n";
            this.btn_n5.UseVisualStyleBackColor = true;
            this.btn_n5.Click += new System.EventHandler(this.btn_n5_Click);
            // 
            // btn_n4
            // 
            this.btn_n4.Location = new System.Drawing.Point(138, 470);
            this.btn_n4.Margin = new System.Windows.Forms.Padding(4);
            this.btn_n4.Name = "btn_n4";
            this.btn_n4.Size = new System.Drawing.Size(231, 63);
            this.btn_n4.TabIndex = 15;
            this.btn_n4.Text = "visualizza\r\nNome del cliente più ricco";
            this.btn_n4.UseVisualStyleBackColor = true;
            this.btn_n4.Click += new System.EventHandler(this.btn_n4_Click);
            // 
            // btn_n6
            // 
            this.btn_n6.Location = new System.Drawing.Point(616, 470);
            this.btn_n6.Margin = new System.Windows.Forms.Padding(4);
            this.btn_n6.Name = "btn_n6";
            this.btn_n6.Size = new System.Drawing.Size(231, 63);
            this.btn_n6.TabIndex = 16;
            this.btn_n6.Text = "visualizza \r\nelenco clienti";
            this.btn_n6.UseVisualStyleBackColor = true;
            this.btn_n6.Click += new System.EventHandler(this.btn_n6_Click);
            // 
            // lbl_modifica1
            // 
            this.lbl_modifica1.AutoSize = true;
            this.lbl_modifica1.Location = new System.Drawing.Point(76, 228);
            this.lbl_modifica1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_modifica1.Name = "lbl_modifica1";
            this.lbl_modifica1.Size = new System.Drawing.Size(113, 16);
            this.lbl_modifica1.TabIndex = 17;
            this.lbl_modifica1.Text = "MODIFICA NOME";
            // 
            // txt_modifica_nome
            // 
            this.txt_modifica_nome.Location = new System.Drawing.Point(76, 248);
            this.txt_modifica_nome.Margin = new System.Windows.Forms.Padding(4);
            this.txt_modifica_nome.Name = "txt_modifica_nome";
            this.txt_modifica_nome.Size = new System.Drawing.Size(159, 22);
            this.txt_modifica_nome.TabIndex = 18;
            // 
            // btn_conferma
            // 
            this.btn_conferma.Location = new System.Drawing.Point(76, 278);
            this.btn_conferma.Margin = new System.Windows.Forms.Padding(4);
            this.btn_conferma.Name = "btn_conferma";
            this.btn_conferma.Size = new System.Drawing.Size(100, 38);
            this.btn_conferma.TabIndex = 19;
            this.btn_conferma.Text = "CONFERMA\r\n";
            this.btn_conferma.UseVisualStyleBackColor = true;
            this.btn_conferma.Click += new System.EventHandler(this.btn_conferma_Click);
            // 
            // lbl_modifica2
            // 
            this.lbl_modifica2.AutoSize = true;
            this.lbl_modifica2.Location = new System.Drawing.Point(428, 228);
            this.lbl_modifica2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_modifica2.Name = "lbl_modifica2";
            this.lbl_modifica2.Size = new System.Drawing.Size(133, 16);
            this.lbl_modifica2.TabIndex = 20;
            this.lbl_modifica2.Text = "MODIFICA NUMERO";
            // 
            // lbl_modifica3
            // 
            this.lbl_modifica3.AutoSize = true;
            this.lbl_modifica3.Location = new System.Drawing.Point(773, 228);
            this.lbl_modifica3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_modifica3.Name = "lbl_modifica3";
            this.lbl_modifica3.Size = new System.Drawing.Size(118, 16);
            this.lbl_modifica3.TabIndex = 21;
            this.lbl_modifica3.Text = "MODIFICA SALDO";
            // 
            // txt_modifica_numero
            // 
            this.txt_modifica_numero.Location = new System.Drawing.Point(415, 248);
            this.txt_modifica_numero.Margin = new System.Windows.Forms.Padding(4);
            this.txt_modifica_numero.Name = "txt_modifica_numero";
            this.txt_modifica_numero.Size = new System.Drawing.Size(159, 22);
            this.txt_modifica_numero.TabIndex = 22;
            // 
            // txt_modifica_saldo
            // 
            this.txt_modifica_saldo.Location = new System.Drawing.Point(732, 248);
            this.txt_modifica_saldo.Margin = new System.Windows.Forms.Padding(4);
            this.txt_modifica_saldo.Name = "txt_modifica_saldo";
            this.txt_modifica_saldo.Size = new System.Drawing.Size(159, 22);
            this.txt_modifica_saldo.TabIndex = 23;
            // 
            // btn_conferma2
            // 
            this.btn_conferma2.Location = new System.Drawing.Point(444, 278);
            this.btn_conferma2.Margin = new System.Windows.Forms.Padding(4);
            this.btn_conferma2.Name = "btn_conferma2";
            this.btn_conferma2.Size = new System.Drawing.Size(100, 38);
            this.btn_conferma2.TabIndex = 24;
            this.btn_conferma2.Text = "CONFERMA\r\n";
            this.btn_conferma2.UseVisualStyleBackColor = true;
            this.btn_conferma2.Click += new System.EventHandler(this.btn_conferma2_Click);
            // 
            // btn_conferma3
            // 
            this.btn_conferma3.Location = new System.Drawing.Point(791, 278);
            this.btn_conferma3.Margin = new System.Windows.Forms.Padding(4);
            this.btn_conferma3.Name = "btn_conferma3";
            this.btn_conferma3.Size = new System.Drawing.Size(100, 38);
            this.btn_conferma3.TabIndex = 25;
            this.btn_conferma3.Text = "CONFERMA\r\n";
            this.btn_conferma3.UseVisualStyleBackColor = true;
            this.btn_conferma3.Click += new System.EventHandler(this.btn_conferma3_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 722);
            this.Controls.Add(this.btn_conferma3);
            this.Controls.Add(this.btn_conferma2);
            this.Controls.Add(this.txt_modifica_saldo);
            this.Controls.Add(this.txt_modifica_numero);
            this.Controls.Add(this.lbl_modifica3);
            this.Controls.Add(this.lbl_modifica2);
            this.Controls.Add(this.btn_conferma);
            this.Controls.Add(this.txt_modifica_nome);
            this.Controls.Add(this.lbl_modifica1);
            this.Controls.Add(this.btn_n6);
            this.Controls.Add(this.btn_n4);
            this.Controls.Add(this.btn_n5);
            this.Controls.Add(this.btn_n2);
            this.Controls.Add(this.btn_n3);
            this.Controls.Add(this.lbl_n1);
            this.Controls.Add(this.lbl_visualizza);
            this.Controls.Add(this.txt_saldo);
            this.Controls.Add(this.txt_numero);
            this.Controls.Add(this.txt_nome);
            this.Controls.Add(this.lbl_n3);
            this.Controls.Add(this.lbl_n2);
            this.Controls.Add(this.btn_n1);
            this.Controls.Add(this.lbx_n3);
            this.Controls.Add(this.lbx_n2);
            this.Controls.Add(this.lbx_n1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lbx_n1;
        private System.Windows.Forms.ListBox lbx_n2;
        private System.Windows.Forms.ListBox lbx_n3;
        private System.Windows.Forms.Button btn_n1;
        private System.Windows.Forms.Label lbl_n2;
        private System.Windows.Forms.Label lbl_n3;
        private System.Windows.Forms.TextBox txt_nome;
        private System.Windows.Forms.TextBox txt_numero;
        private System.Windows.Forms.TextBox txt_saldo;
        private System.Windows.Forms.Label lbl_visualizza;
        private System.Windows.Forms.Label lbl_n1;
        private System.Windows.Forms.Button btn_n3;
        private System.Windows.Forms.Button btn_n2;
        private System.Windows.Forms.Button btn_n5;
        private System.Windows.Forms.Button btn_n4;
        private System.Windows.Forms.Button btn_n6;
        private System.Windows.Forms.Label lbl_modifica1;
        private System.Windows.Forms.TextBox txt_modifica_nome;
        private System.Windows.Forms.Button btn_conferma;
        private System.Windows.Forms.Label lbl_modifica2;
        private System.Windows.Forms.Label lbl_modifica3;
        private System.Windows.Forms.TextBox txt_modifica_numero;
        private System.Windows.Forms.TextBox txt_modifica_saldo;
        private System.Windows.Forms.Button btn_conferma2;
        private System.Windows.Forms.Button btn_conferma3;
    }
}

