using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _24._12._2024._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] adsoyad = new string[3];
            adsoyad[0] = "resul uyanık";
            adsoyad[1] = "res uya";
            adsoyad[2] = "resu uyan";
            for (int i = 0; i < adsoyad.Length; i++)
            {
                listBox1.Items.Add(adsoyad[i]);
            }
        }
    }
}
