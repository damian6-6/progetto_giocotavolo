using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace progetto_giocotavolo
{
    public partial class Form1 : Form
    {
        int squadraScelta;
        Random rnd = new Random();
        int dado ;
        public Form1(int ss)
        {
            InitializeComponent();

            squadraScelta = ss;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dado = rnd.Next(1, 7);
            switch (dado)
            {
                case 1: 
                    pct_dado.Image = Properties.Resources.dado_n1;
                    break;
                case 2: 
                    pct_dado.Image= Properties.Resources.dado_n2;
                    break;
                case 3:
                    pct_dado.Image=Properties.Resources.dado_n3;
                    break;
                case 4:
                    pct_dado.Image = Properties.Resources.dado_n4;
                    break;
                case 5:
                    pct_dado.Image = Properties.Resources.dado_n5;
                    break;
                case 6:

                    pct_dado.Image = Properties.Resources.dado_n6;
                    break;



                   
            }
        }

        private void ped_gialla4_Click(object sender, EventArgs e)
        {

        }
    }
}
