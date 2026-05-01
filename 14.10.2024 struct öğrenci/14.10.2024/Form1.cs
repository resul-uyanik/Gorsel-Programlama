namespace _14._10._2024
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        struct ogrenci
        {
            public string adi;
            public string soyadi;
            public int numara;
            public string sinif;
        }
        ogrenci ogrbilgi = new ogrenci();
        enum gunler
        {
         pazartesi,// sýfýrýncý index
         salý,//birinci index
         çarþamba,//ikinci index
         perþembe,
         cuma,
         cumartesi,
         pazar,
        }
        gunler gunadi;
        

        private void Form1_Load(object sender, EventArgs e)
        {
            ogrbilgi.adi = "Resul";
            ogrbilgi.soyadi = "Uyanýk";
            ogrbilgi.numara = 1;
            ogrbilgi.sinif = "YBS-2B";

        }

        private void button1_Click(object sender, EventArgs e)
        {
            gunadi = (gunler)0;
            label8.Text= ogrbilgi.adi;
            label7.Text = ogrbilgi.soyadi;
            label6.Text = Convert.ToString(ogrbilgi.numara);
            label5.Text = ogrbilgi.sinif;
            label9.Text=gunadi.ToString();
        }
    }
}
