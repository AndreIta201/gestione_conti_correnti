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
            this.lbl_descrizione1 = new System.Windows.Forms.Label();
            this.lbl_descrizione2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_pietro = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbx_n1
            // 
            this.lbx_n1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lbx_n1.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbx_n1.FormattingEnabled = true;
            this.lbx_n1.ItemHeight = 16;
            this.lbx_n1.Location = new System.Drawing.Point(95, 46);
            this.lbx_n1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.lbx_n1.Name = "lbx_n1";
            this.lbx_n1.Size = new System.Drawing.Size(197, 116);
            this.lbx_n1.TabIndex = 0;
            this.lbx_n1.SelectedIndexChanged += new System.EventHandler(this.lbx_n1_SelectedIndexChanged);
            // 
            // lbx_n2
            // 
            this.lbx_n2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lbx_n2.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbx_n2.FormattingEnabled = true;
            this.lbx_n2.ItemHeight = 16;
            this.lbx_n2.Location = new System.Drawing.Point(518, 46);
            this.lbx_n2.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.lbx_n2.Name = "lbx_n2";
            this.lbx_n2.Size = new System.Drawing.Size(197, 116);
            this.lbx_n2.TabIndex = 1;
            this.lbx_n2.SelectedIndexChanged += new System.EventHandler(this.lbx_n2_SelectedIndexChanged);
            // 
            // lbx_n3
            // 
            this.lbx_n3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.lbx_n3.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbx_n3.FormattingEnabled = true;
            this.lbx_n3.ItemHeight = 16;
            this.lbx_n3.Location = new System.Drawing.Point(915, 46);
            this.lbx_n3.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.lbx_n3.Name = "lbx_n3";
            this.lbx_n3.Size = new System.Drawing.Size(197, 116);
            this.lbx_n3.TabIndex = 2;
            this.lbx_n3.SelectedIndexChanged += new System.EventHandler(this.lbx_n3_SelectedIndexChanged);
            // 
            // btn_n1
            // 
            this.btn_n1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_n1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_n1.Location = new System.Drawing.Point(173, 400);
            this.btn_n1.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btn_n1.Name = "btn_n1";
            this.btn_n1.Size = new System.Drawing.Size(288, 63);
            this.btn_n1.TabIndex = 3;
            this.btn_n1.Text = "visualizza\r\nPersona+Saldo\r\n\r\n";
            this.btn_n1.UseVisualStyleBackColor = false;
            this.btn_n1.Click += new System.EventHandler(this.btn_n1_Click);
            // 
            // lbl_n2
            // 
            this.lbl_n2.AutoSize = true;
            this.lbl_n2.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_n2.Location = new System.Drawing.Point(583, 11);
            this.lbl_n2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lbl_n2.Name = "lbl_n2";
            this.lbl_n2.Size = new System.Drawing.Size(65, 16);
            this.lbl_n2.TabIndex = 5;
            this.lbl_n2.Text = "Numero";
            // 
            // lbl_n3
            // 
            this.lbl_n3.AutoSize = true;
            this.lbl_n3.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_n3.Location = new System.Drawing.Point(1060, 11);
            this.lbl_n3.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lbl_n3.Name = "lbl_n3";
            this.lbl_n3.Size = new System.Drawing.Size(48, 16);
            this.lbl_n3.TabIndex = 6;
            this.lbl_n3.Text = "Saldo";
            // 
            // txt_nome
            // 
            this.txt_nome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txt_nome.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_nome.Location = new System.Drawing.Point(95, 185);
            this.txt_nome.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txt_nome.Name = "txt_nome";
            this.txt_nome.Size = new System.Drawing.Size(197, 26);
            this.txt_nome.TabIndex = 7;
            this.txt_nome.TextChanged += new System.EventHandler(this.txt_nome_TextChanged);
            // 
            // txt_numero
            // 
            this.txt_numero.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txt_numero.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_numero.Location = new System.Drawing.Point(520, 185);
            this.txt_numero.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txt_numero.Name = "txt_numero";
            this.txt_numero.Size = new System.Drawing.Size(196, 26);
            this.txt_numero.TabIndex = 8;
            this.txt_numero.TextChanged += new System.EventHandler(this.txt_numero_TextChanged);
            // 
            // lbl_visualizza
            // 
            this.lbl_visualizza.AutoSize = true;
            this.lbl_visualizza.Font = new System.Drawing.Font("Mongolian Baiti", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_visualizza.Location = new System.Drawing.Point(551, 537);
            this.lbl_visualizza.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lbl_visualizza.Name = "lbl_visualizza";
            this.lbl_visualizza.Size = new System.Drawing.Size(109, 23);
            this.lbl_visualizza.TabIndex = 10;
            this.lbl_visualizza.Text = "*Risultato*";
            // 
            // lbl_n1
            // 
            this.lbl_n1.AutoSize = true;
            this.lbl_n1.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_n1.Location = new System.Drawing.Point(95, 11);
            this.lbl_n1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lbl_n1.Name = "lbl_n1";
            this.lbl_n1.Size = new System.Drawing.Size(133, 16);
            this.lbl_n1.TabIndex = 11;
            this.lbl_n1.Text = "Nome e cognome";
            // 
            // btn_n3
            // 
            this.btn_n3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_n3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_n3.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_n3.Location = new System.Drawing.Point(770, 400);
            this.btn_n3.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btn_n3.Name = "btn_n3";
            this.btn_n3.Size = new System.Drawing.Size(288, 63);
            this.btn_n3.TabIndex = 12;
            this.btn_n3.Text = "visualizza\r\nconto in rosso";
            this.btn_n3.UseVisualStyleBackColor = false;
            this.btn_n3.Click += new System.EventHandler(this.btn_n3_Click);
            // 
            // btn_n2
            // 
            this.btn_n2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_n2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_n2.Location = new System.Drawing.Point(472, 400);
            this.btn_n2.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btn_n2.Name = "btn_n2";
            this.btn_n2.Size = new System.Drawing.Size(288, 63);
            this.btn_n2.TabIndex = 13;
            this.btn_n2.Text = "visualizza\r\nNumero+Saldo\r\n";
            this.btn_n2.UseVisualStyleBackColor = false;
            this.btn_n2.Click += new System.EventHandler(this.btn_n2_Click);
            // 
            // btn_n5
            // 
            this.btn_n5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_n5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_n5.Location = new System.Drawing.Point(472, 470);
            this.btn_n5.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btn_n5.Name = "btn_n5";
            this.btn_n5.Size = new System.Drawing.Size(288, 63);
            this.btn_n5.TabIndex = 14;
            this.btn_n5.Text = "visualizza\r\nmedia dei saldi\r\n\r\n";
            this.btn_n5.UseVisualStyleBackColor = false;
            this.btn_n5.Click += new System.EventHandler(this.btn_n5_Click);
            // 
            // btn_n4
            // 
            this.btn_n4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_n4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_n4.Location = new System.Drawing.Point(173, 470);
            this.btn_n4.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btn_n4.Name = "btn_n4";
            this.btn_n4.Size = new System.Drawing.Size(288, 63);
            this.btn_n4.TabIndex = 15;
            this.btn_n4.Text = "visualizza\r\nNome del cliente più ricco";
            this.btn_n4.UseVisualStyleBackColor = false;
            this.btn_n4.Click += new System.EventHandler(this.btn_n4_Click);
            // 
            // btn_n6
            // 
            this.btn_n6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_n6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_n6.Location = new System.Drawing.Point(770, 470);
            this.btn_n6.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btn_n6.Name = "btn_n6";
            this.btn_n6.Size = new System.Drawing.Size(288, 63);
            this.btn_n6.TabIndex = 16;
            this.btn_n6.Text = "visualizza \r\nelenco clienti";
            this.btn_n6.UseVisualStyleBackColor = false;
            this.btn_n6.Click += new System.EventHandler(this.btn_n6_Click);
            // 
            // lbl_modifica1
            // 
            this.lbl_modifica1.AutoSize = true;
            this.lbl_modifica1.Location = new System.Drawing.Point(95, 228);
            this.lbl_modifica1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lbl_modifica1.Name = "lbl_modifica1";
            this.lbl_modifica1.Size = new System.Drawing.Size(152, 16);
            this.lbl_modifica1.TabIndex = 17;
            this.lbl_modifica1.Text = "MODIFICA NOME";
            // 
            // txt_modifica_nome
            // 
            this.txt_modifica_nome.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txt_modifica_nome.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_modifica_nome.Location = new System.Drawing.Point(95, 249);
            this.txt_modifica_nome.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txt_modifica_nome.Name = "txt_modifica_nome";
            this.txt_modifica_nome.Size = new System.Drawing.Size(197, 26);
            this.txt_modifica_nome.TabIndex = 18;
            // 
            // btn_conferma
            // 
            this.btn_conferma.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_conferma.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_conferma.Location = new System.Drawing.Point(95, 278);
            this.btn_conferma.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btn_conferma.Name = "btn_conferma";
            this.btn_conferma.Size = new System.Drawing.Size(125, 38);
            this.btn_conferma.TabIndex = 19;
            this.btn_conferma.Text = "CONFERMA\r\n";
            this.btn_conferma.UseVisualStyleBackColor = false;
            this.btn_conferma.Click += new System.EventHandler(this.btn_conferma_Click);
            // 
            // lbl_modifica2
            // 
            this.lbl_modifica2.AutoSize = true;
            this.lbl_modifica2.Location = new System.Drawing.Point(535, 228);
            this.lbl_modifica2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lbl_modifica2.Name = "lbl_modifica2";
            this.lbl_modifica2.Size = new System.Drawing.Size(177, 16);
            this.lbl_modifica2.TabIndex = 20;
            this.lbl_modifica2.Text = "MODIFICA NUMERO";
            // 
            // lbl_modifica3
            // 
            this.lbl_modifica3.AutoSize = true;
            this.lbl_modifica3.Location = new System.Drawing.Point(948, 228);
            this.lbl_modifica3.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lbl_modifica3.Name = "lbl_modifica3";
            this.lbl_modifica3.Size = new System.Drawing.Size(160, 16);
            this.lbl_modifica3.TabIndex = 21;
            this.lbl_modifica3.Text = "MODIFICA SALDO";
            // 
            // txt_modifica_numero
            // 
            this.txt_modifica_numero.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txt_modifica_numero.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_modifica_numero.Location = new System.Drawing.Point(518, 249);
            this.txt_modifica_numero.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txt_modifica_numero.Name = "txt_modifica_numero";
            this.txt_modifica_numero.Size = new System.Drawing.Size(197, 26);
            this.txt_modifica_numero.TabIndex = 22;
            // 
            // txt_modifica_saldo
            // 
            this.txt_modifica_saldo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txt_modifica_saldo.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_modifica_saldo.Location = new System.Drawing.Point(915, 249);
            this.txt_modifica_saldo.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.txt_modifica_saldo.Name = "txt_modifica_saldo";
            this.txt_modifica_saldo.Size = new System.Drawing.Size(197, 26);
            this.txt_modifica_saldo.TabIndex = 23;
            // 
            // btn_conferma2
            // 
            this.btn_conferma2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_conferma2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_conferma2.Location = new System.Drawing.Point(555, 278);
            this.btn_conferma2.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btn_conferma2.Name = "btn_conferma2";
            this.btn_conferma2.Size = new System.Drawing.Size(125, 38);
            this.btn_conferma2.TabIndex = 24;
            this.btn_conferma2.Text = "CONFERMA\r\n";
            this.btn_conferma2.UseVisualStyleBackColor = false;
            this.btn_conferma2.Click += new System.EventHandler(this.btn_conferma2_Click);
            // 
            // btn_conferma3
            // 
            this.btn_conferma3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_conferma3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_conferma3.Location = new System.Drawing.Point(988, 278);
            this.btn_conferma3.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btn_conferma3.Name = "btn_conferma3";
            this.btn_conferma3.Size = new System.Drawing.Size(125, 38);
            this.btn_conferma3.TabIndex = 25;
            this.btn_conferma3.Text = "CONFERMA\r\n";
            this.btn_conferma3.UseVisualStyleBackColor = false;
            this.btn_conferma3.Click += new System.EventHandler(this.btn_conferma3_Click);
            // 
            // lbl_descrizione1
            // 
            this.lbl_descrizione1.AutoSize = true;
            this.lbl_descrizione1.Location = new System.Drawing.Point(240, 380);
            this.lbl_descrizione1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lbl_descrizione1.Name = "lbl_descrizione1";
            this.lbl_descrizione1.Size = new System.Drawing.Size(167, 16);
            this.lbl_descrizione1.TabIndex = 26;
            this.lbl_descrizione1.Text = "Necessita un Numero:";
            // 
            // lbl_descrizione2
            // 
            this.lbl_descrizione2.AutoSize = true;
            this.lbl_descrizione2.Location = new System.Drawing.Point(552, 380);
            this.lbl_descrizione2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.lbl_descrizione2.Name = "lbl_descrizione2";
            this.lbl_descrizione2.Size = new System.Drawing.Size(152, 16);
            this.lbl_descrizione2.TabIndex = 27;
            this.lbl_descrizione2.Text = "Necessita un Nome:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(95, 166);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(145, 16);
            this.label1.TabIndex = 28;
            this.label1.Text = "Inserire il Numero:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(518, 166);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(130, 16);
            this.label2.TabIndex = 29;
            this.label2.Text = "Inserire il Nome:";
            // 
            // btn_pietro
            // 
            this.btn_pietro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btn_pietro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_pietro.Location = new System.Drawing.Point(14, 661);
            this.btn_pietro.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.btn_pietro.Name = "btn_pietro";
            this.btn_pietro.Size = new System.Drawing.Size(125, 48);
            this.btn_pietro.TabIndex = 30;
            this.btn_pietro.Text = "Torna indetro";
            this.btn_pietro.UseVisualStyleBackColor = false;
            this.btn_pietro.Click += new System.EventHandler(this.btn_pietro_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1240, 722);
            this.Controls.Add(this.btn_pietro);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl_descrizione2);
            this.Controls.Add(this.lbl_descrizione1);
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
            this.Controls.Add(this.txt_numero);
            this.Controls.Add(this.txt_nome);
            this.Controls.Add(this.lbl_n3);
            this.Controls.Add(this.lbl_n2);
            this.Controls.Add(this.btn_n1);
            this.Controls.Add(this.lbx_n3);
            this.Controls.Add(this.lbx_n2);
            this.Controls.Add(this.lbx_n1);
            this.Font = new System.Drawing.Font("Mongolian Baiti", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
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
        private System.Windows.Forms.Label lbl_descrizione1;
        private System.Windows.Forms.Label lbl_descrizione2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_pietro;
    }
}

