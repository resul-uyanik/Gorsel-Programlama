namespace _7._10._2024_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int i = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            i++;
            MessageBox.Show(i + " kere tikladiniz");   
        }
    }
}
