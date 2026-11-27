namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private bool kayitAcik = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            kayitAcik = false;
            btnBaslat.Enabled = true;
            btnDurdur.Enabled = false;
            lblDurum.Text = "Kayıt: KAPALI";
            lblDurum.ForeColor = Color.Red;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (!kayitAcik) return;
            string zaman = DateTime.Now.ToString("HH:mm:ss");
            lstKayitlar.Items.Add(zaman + " - " + e.KeyCode);
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            kayitAcik = true;
            btnBaslat.Enabled = false;
            btnDurdur.Enabled = true;
            lblDurum.Text = "Kayıt: AÇIK";
            lblDurum.ForeColor = Color.Green;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            lstKayitlar.Items.Clear();
        }
    }
}
