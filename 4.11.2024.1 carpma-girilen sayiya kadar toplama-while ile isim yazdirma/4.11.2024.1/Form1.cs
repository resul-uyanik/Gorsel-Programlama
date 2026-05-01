namespace _4._11._2024._1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int carp = 0;
            for (int i = 1; i < 10; i++) 
            {
                for (int j = 1; j < 10; j++)
                {
                    carp = i * j;
                    listBox1.Items.Add(i + "*" + j + "=" + carp);
                }
            }      
        }

        private void dongu_while_Click(object sender, EventArgs e)
        {
            byte i = 1;
            while (i < 11)
            {
                listBox1.Items.Add("Resul");
                i++;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
           int i = 0;
            int toplam = 0,sayi;
            sayi=Convert.ToInt16(textBox1.Text);

            while (i <= sayi) 
            {
                toplam += i;
                i++;
            }
            label3.Text = toplam.ToString();

        }
    }
}
