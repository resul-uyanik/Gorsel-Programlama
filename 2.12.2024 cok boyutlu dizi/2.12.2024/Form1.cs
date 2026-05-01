using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2._12._2024
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[,] cokboyutludizi = new int[2, 2]; 
            cokboyutludizi[0, 0] = 5;
            cokboyutludizi[0, 1] = 15;
            cokboyutludizi[1, 0] = 50;
            cokboyutludizi[1, 1] = 75;
            int a = cokboyutludizi[1, 1] * cokboyutludizi[0, 0];
            label1.Text = a.ToString();
        }
    }
}
