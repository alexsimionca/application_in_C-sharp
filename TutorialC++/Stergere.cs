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
    public partial class Stergere : Form
    {
        public Stergere()
        {
            InitializeComponent();
        }

        public static string user;

        private void button1_Click(object sender, EventArgs e)
        {
            user = textBox1.Text;
            ActiveForm.Close();
        }

        private void Stergere_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'utilizatoriDataSet.TabelUser' table. You can move, or remove it, as needed.
            this.tabelUserTableAdapter.Fill(this.utilizatoriDataSet.TabelUser);

        }
    }
}
