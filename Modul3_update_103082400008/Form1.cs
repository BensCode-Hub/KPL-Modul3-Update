using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Modul3_update_103082400008
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            labelJawaban.Text = "Jawaban Salah";
            labelJawaban.ForeColor = Color.Red;
        }

        private void btnA_Click(object sender, EventArgs e)
        {
            labelJawaban.Text = "Jawaban Benar";
            labelJawaban.ForeColor = Color.Green;
        }

        private void btnB_Click(object sender, EventArgs e)
        {
            labelJawaban.Text = "Jawaban Salah";
            labelJawaban.ForeColor = Color.Red;
        }

        private void btnD_Click(object sender, EventArgs e)
        {
            labelJawaban.Text = "Jawaban Salah";
            labelJawaban.ForeColor = Color.Red;
        }
    }
}
