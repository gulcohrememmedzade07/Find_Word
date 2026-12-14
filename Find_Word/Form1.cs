namespace Find_Word
{
    public partial class Form1 : Form
    {
        string[] sozler = { "kitab", "qelem", "masa", "alma", "deftr", "baki" };
        string gizliSoz;
        char[] ekrandakiSoz;
        int can = 3;
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            OyunuBaslat();
        }
        void OyunuBaslat()
        {
            can = 3;
            gizliSoz = sozler[rnd.Next(sozler.Length)];
            ekrandakiSoz = new char[gizliSoz.Length];

            for (int i = 0; i < gizliSoz.Length; i++)
            {
                ekrandakiSoz[i] = '_';
            }

            EkraniYenile();
        }

        void EkraniYenile()
        {
            label3.Text = string.Join(" ", ekrandakiSoz);
            label2.Text = can.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string giris = textBox1.Text.Trim().ToLower();
            textBox1.Clear();
            textBox1.Focus();

            if (giris.Length != 1)
            {
                MessageBox.Show("Zəhmət olmasa yalnız 1 hərf daxil edin.");
                return;
            }

            char herf = giris[0];
            bool tapildi = false;

            for (int i = 0; i < gizliSoz.Length; i++)
            {
                if (gizliSoz[i] == herf)
                {
                    ekrandakiSoz[i] = herf;
                    tapildi = true;
                }
            }

            if (!tapildi)
            {
                can--;
            }

            EkraniYenile();

            if (!new string(ekrandakiSoz).Contains("_"))
            {
                MessageBox.Show("Təbriklər! Sözü tapdınız: " + gizliSoz);
                OyunuBaslat();
            }
            else if (can <= 0)
            {
                MessageBox.Show("Uduzdunuz! Gizli söz: " + gizliSoz);
                OyunuBaslat();
            }
        }
    }
}
