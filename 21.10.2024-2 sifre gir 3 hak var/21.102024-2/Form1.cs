namespace _21._102024_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           int sayi = 123;
           int sifre=Convert.ToInt32(textBox1.Text);
           
                if (sayi != sifre)
                {
                    for (int i = 0; i < 3; i++) 
                    { 
                        sifre = Convert.ToInt16(Console.ReadLine());
                        
                    }
                //Application.Exit();
            }
            else
            {
                MessageBox.Show("şifre doğru");
            }
        }
    }
}
