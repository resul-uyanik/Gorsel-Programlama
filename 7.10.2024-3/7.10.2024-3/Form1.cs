namespace _7._10._2024_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte a = 2;
            byte b = 3;
            a -= b;
             MessageBox.Show(a.ToString());
        }
    }
}
