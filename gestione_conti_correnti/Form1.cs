using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace gestione_conti_correnti
{
    public partial class Form1 : Form
    {
        
        struct identita
        {
            public string nome;
            public string cognome;
        }

        identita[] persone = new identita[7];

        int indice = -1;
        string[] numero = new string[] { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
        int[] saldo = new int[] { 11534, -2345, 3451, 127, 45673, -13, 3452 };

        public Form1()
        {
            InitializeComponent();

            Color coloreAttivo = Color.FromArgb(0, 192, 192);
            Color coloreDisattivo = Color.FromArgb(0, 85, 85);

            btn_n1.FlatStyle = FlatStyle.Flat;
            btn_n1.BackColor = coloreDisattivo;
            btn_n1.Enabled = false;

            btn_n2.FlatStyle = FlatStyle.Flat;
            btn_n2.BackColor = coloreDisattivo;
            btn_n2.Enabled = false;

            persone[0].cognome = "Rossi";
            persone[0].nome = "Mario";

            persone[1].cognome = "Bianchi";
            persone[1].nome = "Luigi";

            persone[2].cognome = "Belli";
            persone[2].nome = "Giulia";

            persone[3].cognome = "Dotti";
            persone[3].nome = "Fabio";

            persone[4].cognome = "Merli";
            persone[4].nome = "Gianna";

            persone[5].cognome = "Zeri";
            persone[5].nome = "Giulio";

            persone[6].cognome = "Botti";
            persone[6].nome = "Maria";

            for (int i = 0; i < persone.Length; i++)
            {
                lbx_n1.Items.Add(persone[i].cognome + " " + persone[i].nome);
            }
            foreach (string n in numero)
            {
                lbx_n2.Items.Add(n);
            }
            foreach (int n2 in saldo)
            {
                lbx_n3.Items.Add(n2);
            }
            
        }

        private void btn_n1_Click(object sender, EventArgs e)
        {
                string n = txt_numero.Text; 
                bool trovato = false;
                for (int i = 0; i < numero.Length; i++)
                {
                    if (numero[i] == n)
                    {

                        lbl_visualizza.Text = persone[i].cognome + " " + persone[i].nome + " + " + saldo[i];
                        trovato = true;
                    }
                }
                if (trovato == false)
                {
                    lbl_visualizza.Text = "Conto non trovato";
                }
        }
        private void btn_n2_Click(object sender, EventArgs e)
        {
         
                string n = txt_nome.Text;
                bool trovato = false;
                for (int i = 0; i < persone.Length; i++)
                {
                    if (persone[i].cognome + " " + persone[i].nome == n)
                    {
                        lbl_visualizza.Text = numero[i] + " + " + saldo[i];
                        trovato = true;

                    }
                }
                if (trovato == false)
                {
                    lbl_visualizza.Text = "Cliente non trovato";
                }
        }

        private void btn_n3_Click(object sender, EventArgs e)
        {
            lbl_visualizza.Text = ""; 
            bool trovato = false;

            for (int i = 0; i < saldo.Length; i++)
            {
                if (saldo[i] < 0)
                {
                    lbl_visualizza.Text += persone[i].cognome + " " + persone[i].nome + Environment.NewLine;
                    trovato = true;
                }
            }

            if (!trovato)
            {
                lbl_visualizza.Text = "Nessuna persona con saldo negativo.";
            }


        }

        private void btn_n4_Click(object sender, EventArgs e)
        {
            int max = 0;
            bool trovato = false;
            for (int i = 0; i < saldo.Length; i++)
            {
                if (i == 0)
                {
                    max = saldo[i];
                    lbl_visualizza.Text = "Il più ricco è: " + persone[i].cognome + " " + persone[i].nome;
                    trovato = true;
                }
                else if (saldo[i] > max)
                {
                    max = saldo[i];
                    lbl_visualizza.Text = "Il più ricco è: " + persone[i].cognome + " " + persone[i].nome;
                    trovato = true;
                }

            }

        }

        private void btn_n5_Click(object sender, EventArgs e)
        {
            float media;
            int somma = 0;
            for (int i = 0; i < saldo.Length; i++)
            {
                somma += saldo[i];
            }
            media = somma / saldo.Length;
            lbl_visualizza.Text = "La media dei saldi è: " + media;
        }

        private void btn_n6_Click(object sender, EventArgs e)
        {
            lbl_visualizza.Text = "";

            
            int[] saldoOrdinato = (int[])saldo.Clone();
            identita[] personeOrdinate = (identita[])persone.Clone();
            string[] numeroOrdinato = (string[])numero.Clone();

            for (int i = 0; i < saldoOrdinato.Length; i++)
            {
                for (int j = i + 1; j < saldoOrdinato.Length; j++)
                {
                    if (saldoOrdinato[i] > saldoOrdinato[j])
                    {
                        int testSaldo = saldoOrdinato[i];
                        saldoOrdinato[i] = saldoOrdinato[j];
                        saldoOrdinato[j] = testSaldo;

                        identita testPersona = personeOrdinate[i];
                        personeOrdinate[i] = personeOrdinate[j];
                        personeOrdinate[j] = testPersona;

                        string testNumero = numeroOrdinato[i];
                        numeroOrdinato[i] = numeroOrdinato[j];
                        numeroOrdinato[j] = testNumero;
                    }
                }
                lbl_visualizza.Text += personeOrdinate[i].cognome + "\n";
            }
        }

        private void lbx_n1_SelectedIndexChanged(object sender, EventArgs e)
        {
            indice = lbx_n1.SelectedIndex; 

            if (indice != -1)
            {
                txt_modifica_nome.Text = lbx_n1.SelectedItem.ToString();
            }
        }
        private void lbx_n2_SelectedIndexChanged(object sender, EventArgs e)
        {
            indice = lbx_n2.SelectedIndex;

            if (indice != -1)
            {
                txt_modifica_numero.Text = lbx_n2.SelectedItem.ToString();
            }
        }

        private void lbx_n3_SelectedIndexChanged(object sender, EventArgs e)
        {
            indice = lbx_n3.SelectedIndex;

            if(indice != -1)
            {
                txt_modifica_saldo.Text = lbx_n3.SelectedItem.ToString();
               
            }
        }

        private void btn_conferma_Click(object sender, EventArgs e)
        {

            if (indice != -1 && !string.IsNullOrEmpty(txt_modifica_nome.Text))
            {
                lbx_n1.Items[indice] = txt_modifica_nome.Text;
                string[] parti = new string[2];
                parti = txt_modifica_nome.Text.Split(' ');

                if (parti.Length >= 2)
                {
                    persone[indice].cognome = parti[0];
                    persone[indice].nome = parti[1];
                }
            }
            else
            {
                MessageBox.Show("Inserire una modifica.");
            }

        }

        private void btn_conferma2_Click(object sender, EventArgs e)
        {
            if (indice != -1 && !string.IsNullOrEmpty(txt_modifica_numero.Text))
            {
                string testo = txt_modifica_numero.Text;

                if (testo.Length !=5)
                {
                    MessageBox.Show("Inserire un numero da 6 cifre");
                    return;
                }

                for (int i = 0; i < testo.Length; i++)
                {
                    if (!char.IsDigit(testo[i]))
                    {
                        MessageBox.Show("Puoi inserire solo numeri.");
                        return;
                    }
                }

                lbx_n2.Items[indice] = testo;
                numero[indice] = testo;
            }
            else
            {
                MessageBox.Show("Seleziona un conto e inserisci una modifica.");
            }
        }

        private void btn_conferma3_Click(object sender, EventArgs e)
        {
            int idx = lbx_n3.SelectedIndex;

            if (idx != -1 && !string.IsNullOrWhiteSpace(txt_modifica_saldo.Text))
            {
                if (int.TryParse(txt_modifica_saldo.Text.Trim(), out int conto))
                {
                    lbx_n3.Items[idx] = conto;
                    saldo[idx] = conto;
                }
                else
                {
                    MessageBox.Show("Puoi inserire solo numeri interi.");
                }
            }
            else
            {
                MessageBox.Show("Seleziona un saldo dalla lista e inserisci una modifica.");
            }
        }

        private void txt_numero_TextChanged(object sender, EventArgs e)
        {
            bool haTesto = !string.IsNullOrWhiteSpace(txt_numero.Text);
            btn_n1.BackColor = haTesto ? Color.FromArgb(0, 192, 192) : Color.FromArgb(0, 85, 85);
            btn_n1.Enabled = haTesto;
        }

        private void txt_nome_TextChanged(object sender, EventArgs e)
        {
            bool haTesto = !string.IsNullOrWhiteSpace(txt_nome.Text);
            btn_n2.BackColor = haTesto ? Color.FromArgb(0, 192, 192) : Color.FromArgb(0, 85, 85);
            btn_n2.Enabled = haTesto;
        }

        private void btn_pietro_Click(object sender, EventArgs e)
        {
            Form_schermata_scelta f2 = new Form_schermata_scelta();
            this.Hide();
            f2.ShowDialog();
            this.Show();
        }
    }

}

   

