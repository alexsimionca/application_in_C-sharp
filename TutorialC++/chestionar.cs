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
    public partial class chestionar : Form
    {
        int correctAnswer;
        int questionNumber = 1;
        public static int score=0;
        int totalQuestions;

        public chestionar()
        {
            InitializeComponent();
            askQuestion(questionNumber);

            totalQuestions = 10;
        }

        private void checkAnswerEvent(object sender, EventArgs e)
        {
            var senderObject = (Button)sender;

            int buttonTag=Convert.ToInt32(senderObject.Tag);

            if(buttonTag==correctAnswer)
            {
                score++;
            }



            if(questionNumber==totalQuestions)
            {
                MessageBox.Show(
                    "Ai completat testul!!" + Environment.NewLine +
                    "Ai raspuns la " + score + " intrebari corecte." + Environment.NewLine+
                    "Apasa OK pentru a incheia testul"
                    ) ;

                ActiveForm.Close();
            }

            questionNumber++;
            askQuestion(questionNumber);
           
        }

        private void askQuestion(int qnum)
        {
            switch(qnum)
            {
                case 1:
                    TxtQst.Text = "Variabila x este de tip real. Care dintre următoarele expresii C/C++ are valoarea 1 dacă și numai dacă numărul real memorat în variabila x aparține intervalului (5,8]?";
                    button1.Text = "(x<8) && (x>=5)";
                    button2.Text = "(x<=8) || (x>5)";
                    button3.Text = "(x>8) || (x<=5)";
                    button4.Text = "(x<=8) && (x>5)";
                    correctAnswer = 4;
                    break;

                case 2:
                    TxtQst.Text = "Care este rezultatul evaluării expresiei C/C++ următoare: 11*3/2*2/3?";
                    button1.Text = "2";
                    button2.Text = "10";
                    button3.Text = "2.75";
                    button4.Text = "11";
                    correctAnswer = 2;
                    break;

                case 3:
                    TxtQst.Text = "Care dintre următoarele expresii C/C++ are valoarea 1 dacă și numai dacă numărul real memorat în variabila x se află în intervalul (-2,2)?";
                    button1.Text = "x*x-4<=0";
                    button2.Text = "4-x*x>0";
                    button3.Text = "(2<x)&&(x<-2)";
                    button4.Text = "(x-2)*(x+2)>0";
                    correctAnswer = 2;
                    break;

                case 4:
                    TxtQst.Text = "Variabilele x și y sunt tip int. Care dintre expresiile C/C++ de mai jos are valoarea 1 dacă și numai dacă valorile întregi nenule memorate în variabilele x și y sunt egale?";
                    button1.Text = "(x%y==0) && (y%x==0) && (x*y>0)";
                    button2.Text = "(x<=y) && (y<x)";
                    button3.Text = "(x<=y) || (y<=x)";
                    button4.Text = "x*x==y*y";
                    correctAnswer = 1;
                    break;

                case 5:
                    TxtQst.Text = "Care dintre următoarele expresii C/C++ are ca valoare cel mai mic dintre numerele naturale nenule, cu cel mult 4 cifre fiecare, memorate în variabilele întregi x şi y?";
                    button1.Text = "(x+y+abs(x-y))/2";
                    button2.Text = "x+y-abs(x-y)/2";
                    button3.Text = "(x+y-abs(x-y))/2";
                    button4.Text = "(x+y+abs(x+y))/2";
                    correctAnswer = 3;
                    break;

                case 6:
                    TxtQst.Text = "Fiecare dintre variabilele întregi x şi y memorează câte un număr natural. Care dintre expresiile C/C++ de mai jos are valoarea 1 dacă şi numai dacă numărul memorat în x este strict mai mare decât 0 şi numărul memorat în y este strict mai mare decât 5?";
                    button1.Text = "x*y-5!=0";
                    button2.Text = "x*(y-5)!=0";
                    button3.Text = "x*(y-5)>=0";
                    button4.Text = "!(x*(y-5)<=0)";
                    correctAnswer = 4;
                    break;

                case 7:
                    TxtQst.Text = "Care dintre următoarele expresii C/C++ are ca valoare cel mai mare dintre numerele naturale nenule, cu cel mult 4 cifre fiecare, memorate în variabilele întregi a şi b?";
                    button1.Text = "(a+b+abs(a-b))/2";
                    button2.Text = "a+b+abs(a-b)/2";
                    button3.Text = "(a+b-abs(a-b))/2";
                    button4.Text = "(a+b-abs(a+b))/2";
                    correctAnswer = 1;
                    break;

                case 8:
                    TxtQst.Text = "Care dintre expresiile C/C++ de mai jos este echivalentă cu următoarea expresie ((a>3) && (a<15)) || (a!=b)?";
                    button1.Text = "((a>3) || (a<15)) && (a==b)";
                    button2.Text = "!((a<=3) || (a>=15)) || (a!=b)";
                    button3.Text = "((a>3) || (a<15)) && (a!=b)";
                    button4.Text = "!(a<3 || a>15) && (a!=b)";
                    correctAnswer = 2;
                    break;

                case 9:
                    TxtQst.Text = "Variabilele x şi y sunt de tip întreg, x memorând valoarea 8, iar y valoarea 6. Care dintre expresiile C/C++ de mai jos are valoarea 0?";
                    button1.Text = "3*x-4*y==0";
                    button2.Text = "(x+y)/2 > x%y+1";
                    button3.Text = "!(x/2+2==y)";
                    button4.Text = "x-y+3!=0";
                    correctAnswer = 3;
                    break;

                case 10:
                    TxtQst.Text = "Care dintre următoarele expresii C/C++ are valoarea 1 dacă şi numai dacă variabilele x şi y memorează două numere naturale pare consecutive?";
                    button1.Text = "(x-y==2) && (y-x==2)";
                    button2.Text = "(x==2) && (y==4)";
                    button3.Text = "x-y==2";
                    button4.Text = "((x-y==2) || (y-x==2)) && (x%2==0)";
                    correctAnswer = 4;
                    break;

            }
        }

        private void tabelUserBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.tabelUserBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.utilizatoriDataSet);

        }

        private void chestionar_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'utilizatoriDataSet.TabelUser' table. You can move, or remove it, as needed.
            this.tabelUserTableAdapter.Fill(this.utilizatoriDataSet.TabelUser);

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
