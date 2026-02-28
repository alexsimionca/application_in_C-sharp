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
    public partial class Form2 : Form
    {
        public string nume, prenume, user, parola;

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "")
            {
                MessageBox.Show("Nu ati completat corect!");

            }
            else
            {
                nume = textBox1.Text;
                prenume = textBox2.Text;
                user = textBox3.Text;
                parola = textBox4.Text;
                this.Close();
            }
        }
    }
}
