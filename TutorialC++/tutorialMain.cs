using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TutorialC__.UtilizatoriDataSetTableAdapters;

namespace TutorialC__
{
    public partial class tutorialMain : Form
    {

        public tutorialMain()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            Suma suma = new Suma() { TopLevel = false, TopMost = true };
            suma.FormBorderStyle = FormBorderStyle.None;
            panel2.Controls.Add(suma);
            suma.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            verificare oglindit = new verificare() { TopLevel = false, TopMost = true };
            oglindit.FormBorderStyle = FormBorderStyle.None;
            panel2.Controls.Add(oglindit);
            oglindit.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            maxim max = new maxim() { TopLevel = false, TopMost = true };
            max.FormBorderStyle = FormBorderStyle.None;
            panel2.Controls.Add(max);
            max.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            divizori max = new divizori() { TopLevel = false, TopMost = true };
            max.FormBorderStyle = FormBorderStyle.None;
            panel2.Controls.Add(max);
            max.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            prim max = new prim() { TopLevel = false, TopMost = true };
            max.FormBorderStyle = FormBorderStyle.None;
            panel2.Controls.Add(max);
            max.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            cmmdc max = new cmmdc() { TopLevel = false, TopMost = true };
            max.FormBorderStyle = FormBorderStyle.None;
            panel2.Controls.Add(max);
            max.Show();
        }

        
    }
}
