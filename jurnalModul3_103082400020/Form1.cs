using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace jurnalModul3_103082400020
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            jawaban.Text = "Jawaban Anda Benar :D";
            jawaban.ForeColor = Color.Green;
        }

        private void jawaban_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            jawaban.Text = "Jawaban Anda Salah :<";
            jawaban.ForeColor = Color.Red;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            jawaban.Text = "Jawaban Anda Salah :<";
            jawaban.ForeColor = Color.Red;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            jawaban.Text = "Jawaban Anda Salah :<";
            jawaban.ForeColor = Color.Red;
        }
    }
}
