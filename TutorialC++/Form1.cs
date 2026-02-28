using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TutorialC__
{
    public partial class Form1 : Form
    {
        public string nume="", prenume="";
        public static string numeDeUtilizator;
        public int ok = -1, k=1, m=0;
        public int score=0;
        public int variabila = 0;
        public Form1()
        {
            InitializeComponent();
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'utilizatoriDataSet.TabelUser' table. You can move, or remove it, as needed.
            this.tabelUserTableAdapter.Fill(this.utilizatoriDataSet.TabelUser);


        }

       

        private void buttonSignIn_Click(object sender, EventArgs e)
        {
            Form2 w = new Form2();
            w.ShowDialog();
            string nume, prenume, user, parola;
            nume = w.nume;
            prenume = w.prenume;
            user = w.user;
            parola = w.parola;
            int gasit = 0;
            for (int i = 0; i < utilizatoriDataSet.TabelUser.Count && gasit == 0; i++)
            {
                if (utilizatoriDataSet.TabelUser[i].Utilizator == user)
                {
                    gasit = 1;
                }
            }
            if (gasit==1)
            {
                MessageBox.Show("Esti deja inregistrt! Conecteaza-te!");
            }
            else
            {
                int punctaj = 0;
                tabelUserTableAdapter.InsertUser(nume, prenume, user, parola, punctaj);
                tabelUserTableAdapter.Fill(this.utilizatoriDataSet.TabelUser);
            }

        }

        
        
        
        private void utilizatoriToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabelUserTableAdapter.Fill(this.utilizatoriDataSet.TabelUser);
        }

        private void utilizatoriAlfabeticToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            tabelUserTableAdapter.FillByAlfabetic(utilizatoriDataSet.TabelUser);
            tabelUserTableAdapter.GetDataBy1();
        }



        private void button3_Click(object sender, EventArgs e)
        {
            tutorialMain pbinfo= new tutorialMain();
            pbinfo.Show();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            chestionar chestionar=new chestionar();
            chestionar.ShowDialog();
            this.Hide();
            chestionar = null;
            this.Show();
            score = chestionar.score*10;
            labelPunctaj.Text = score.ToString();
            chestionar.score = 0;
            tabelUserTableAdapter.UpdatePunctaj(score, numeDeUtilizator);
            tabelUserTableAdapter.Fill(utilizatoriDataSet.TabelUser);
        }

        

        private void adaugareToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Form2 w = new Form2();
            w.ShowDialog();
            string nume, prenume, user, parola;
            nume = w.nume;
            prenume = w.prenume;
            user = w.user;
            parola = w.parola;
            int gasit = 0;
            for (int i = 0; i < utilizatoriDataSet.TabelUser.Count && gasit == 0; i++)
            {
                if (utilizatoriDataSet.TabelUser[i].Utilizator == user)
                {
                    gasit = 1;
                }
            }
            if (gasit == 1)
            {
                MessageBox.Show("Contul acesta este deja existent");
            }
            else
            {
                int punctaj = 0;
                tabelUserTableAdapter.InsertUser(nume, prenume, user, parola, punctaj);
                tabelUserTableAdapter.Fill(this.utilizatoriDataSet.TabelUser);
                tabelUserBindingSource.MoveLast();
            }
        }

        private void stergereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Stergere stergere = new Stergere();
            stergere.ShowDialog();
            stergere = null;
            
            int ok = -1;
            for (int i = 0; i < utilizatoriDataSet.TabelUser.Count && ok == -1; i++)
            {

                if (utilizatoriDataSet.TabelUser[i].Utilizator == Stergere.user)
                {
                    ok = i;
                }
            }

            if (ok != -1)
            {
                tabelUserTableAdapter.DeleteQueryUtilizator(Stergere.user);
                tabelUserTableAdapter.Fill(this.utilizatoriDataSet.TabelUser);
            }
            else
            {
                MessageBox.Show("Utilizatorul nu exista!", "Atentie!", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void vizualizareToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void punctajDescrescatorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabelUserTableAdapter.FillByDescrescator(utilizatoriDataSet.TabelUser);
            tabelUserTableAdapter.GetDataBy1();
        }

        private void labelPunctaj_TextChanged(object sender, EventArgs e)
        {
           
                //tabelUserTableAdapter.UpdatePunctaj(score, numeDeUtilizator);
                //tabelUserTableAdapter.Fill(utilizatoriDataSet.TabelUser);
            
            
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://www.pbinfo.ro");
        }

        private void buttonLogout_Click(object sender, EventArgs e)
        {
            label4.Visible = true;
            label5.Visible = false;
            labelPunctaj.Text = "";
            button3.Visible = false;
            button4.Visible = false;
            ok = -1;
            label6.Text = "";
            panel1.Visible = true;
            textBoxUser.Text = "";
            textBoxParola.Text = "";
            menuStrip1.Visible = false;
            tabelUserDataGridView.Visible = false;
            buttonLogout.Visible = false;
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            
            ok = -1;
            k = 0;
            if (textBoxUser.Text == "" || textBoxParola.Text == "")
            {
                MessageBox.Show("Utilizator sau parola incorecte!", "Atentie!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBoxUser.Text = "";
                textBoxParola.Text = "";
            }
            else 
            {
                string x = textBoxUser.Text;
                string y = textBoxParola.Text;
                for(int i=0;i< utilizatoriDataSet.TabelUser.Count&&ok==-1;i++)
                {
                    if(utilizatoriDataSet.TabelUser[i].Utilizator==x)
                    {
                        ok = i;
                    }
                }
                if(ok!=-1)
                {
                    nume = utilizatoriDataSet.TabelUser[ok].Nume;
                    prenume = utilizatoriDataSet.TabelUser[ok].Prenume;
                    if(utilizatoriDataSet.TabelUser[ok].Parola==y)
                    {
                        label5.Visible = true;
                        labelPunctaj.Visible = true;
                        buttonLogout.Visible = true;
                        button3.Visible = true;
                        button4.Visible = true;
                        label6.Text ="Bine ai venit "+ nume + " " + prenume;
                        numeDeUtilizator = utilizatoriDataSet.TabelUser[ok].Utilizator;
                        labelPunctaj.Text= utilizatoriDataSet.TabelUser[ok].Punctaj.ToString();
                        panel1.Visible = false;
                        variabila = utilizatoriDataSet.TabelUser[ok].Punctaj;
                        if (utilizatoriDataSet.TabelUser[ok].Utilizator=="admin")
                        {
                            menuStrip1.Visible = true;
                            tabelUserDataGridView.Visible = true;
                            button4.Visible = false;
                            button3.Visible=false;
                            label4.Visible = false;
                            label5.Visible = false;
                            labelPunctaj.Visible=false;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Utilizator sau parola incorecte!", "Atentie!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        textBoxUser.Text = "";
                        textBoxParola.Text = "";
                    }
                }
                else
                {
                    MessageBox.Show("Utilizator sau parola incorecte!", "Atentie!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBoxUser.Text = "";
                    textBoxParola.Text = "";
                }
            }
        }
    }
}
