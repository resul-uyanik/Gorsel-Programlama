namespace _21._10._2024
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int sayi=Convert.ToInt16(textBox1.Text);

            if (sayi >= 50 && sayi <= 100)
            {
                MessageBox.Show("gecti");
            }

            else if (sayi >= 0 && sayi < 50)
            {
                MessageBox.Show("kaldı");
            }

            else   
            {
                MessageBox.Show("tekrar deneyiniz!!!");
            }
        }
    }
}
