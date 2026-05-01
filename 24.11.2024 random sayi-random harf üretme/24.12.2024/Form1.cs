using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace _24._12._2024
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int[] dizi = new int[10];
            for (int i = 0; i < dizi.Length; i++)
            {
                dizi[i] = rnd.Next(100);
                listBox1.Items.Add(dizi[i]);
            }


            dizi[0] = 1;
            dizi[1] = 5;
            dizi[2] = 6;
            dizi[3] = rnd.Next(10);

            label1.Text = dizi[3].ToString();

//////////////////////////////////////////////////////
            Random rn = new Random();
            char[] diz = new char[10];
            for (int i = 0; i < diz.Length; i++)
            {
                diz[i] = (char)rn.Next('A', 'Z' + 1);
                listBox2.Items.Add(diz[i]);
            }
        }
    }
}
