namespace _9._12._2024
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte i;
            for (i = 0; i < 100; i++)
            {
                if (i % 2 == 0)
                {

                    comboBox1.Items.Add(i.ToString());
                }
                label1.Text = comboBox1.Items.Count.ToString();
                comboBox1.SelectedIndex = 0;
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label2.Text = comboBox1.Items[comboBox1.SelectedIndex].ToString();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int sayi1 = Convert.ToInt32(textBox1.Text);
            int sayi2 = Convert.ToInt32(textBox2.Text);
            if (checkBox1.Checked)
                label4.Text = (sayi1 + sayi2).ToString();
            else if (checkBox2.Checked)
                label4.Text = (sayi1 - sayi2).ToString();
            else if (checkBox3.Checked)
                label4.Text = (sayi1 * sayi2).ToString();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            checkBox2.Checked = false;
            checkBox3.Checked = false;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox3.Checked = false;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            checkBox1.Checked = false;
            checkBox2.Checked = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int sayi1 = Convert.ToInt32(textBox1.Text);
            int sayi2 = Convert.ToInt32(textBox2.Text);
            if (checkBox4.Checked)
                label5.Text = Math.Pow(sayi1, sayi2).ToString();
            else if (checkBox5.Checked)
                label5.Text = Math.Max(sayi1, sayi2).ToString();
            else if (checkBox6.Checked)
                label5.Text = Math.Log(sayi1, sayi2).ToString();
            else if (checkBox7.Checked)
                label5.Text = Math.Sqrt(sayi1).ToString();
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            checkBox5.Checked = false;
            checkBox6.Checked = false;
            checkBox7.Checked = false;
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            checkBox4.Checked = false;
            checkBox6.Checked = false;
            checkBox7.Checked = false;
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            checkBox5.Checked = false;
            checkBox4.Checked = false;
            checkBox7.Checked = false;
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            checkBox5.Checked = false;
            checkBox6.Checked = false;
            checkBox4.Checked = false;
        }
    }
}
