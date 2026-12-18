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
    public partial class Form2 : Form
    {
        int squadraScelta = -1;
        public Form2()
        {
            InitializeComponent();
            btn_inizia.Visible = false; 
        }
        private void ConfermaScelta(int squadra, string nomeColore)
        {
            squadraScelta = squadra;
            btn_rosso.Enabled = false;
            btn_blu.Enabled = false;
            btn_verde.Enabled = false;
            btn_giallo.Enabled = false;
            btn_inizia.Visible = true;
        }


        private void btn_inizia_Click(object sender, EventArgs e)
        {
            Form1 gioco = new Form1(squadraScelta);
            gioco.FormClosed += (s, args) => this.Close();
            gioco.Show();
            this.Hide();
        }

        private void btn_rosso_Click(object sender, EventArgs e)
        {
            ConfermaScelta(0, "Rosso");
            MessageBox.Show("INIZIA IL ROSSO!!");

        }

        private void btn_verde_Click(object sender, EventArgs e)
        {
            ConfermaScelta(2, "Verde");
            MessageBox.Show("INIZIA IL VERDE!!");
        }

        private void btn_blu_Click(object sender, EventArgs e)
        {
            ConfermaScelta(1, "Blu");
            MessageBox.Show("INIZIA IL BLU!!");
        }

        private void btn_giallo_Click(object sender, EventArgs e)
        {
            ConfermaScelta(3, "Giallo");
            MessageBox.Show("INIZIA IL GIALLO!!");
        }
    }
}
