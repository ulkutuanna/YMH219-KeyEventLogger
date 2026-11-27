namespace WinFormsApp1
{
    public partial class Form1 : Form
    {

        private KeyLogger logger = new KeyLogger();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDurdur_Click(object sender, EventArgs e)
        {
            logger.Durdur();
            btnBaslat.Enabled = true;
            btnDurdur.Enabled = false;
            lblDurum.Text = "Kayıt: KAPALI";
            lblDurum.ForeColor = Color.Red;
            lstKayitlar.Focus();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void TusKaydet(string tusAdi)
        {
            KeyRecord kayit = logger.Ekle(tusAdi);
            lstKayitlar.Items.Add(kayit.ToString());
            lstKayitlar.TopIndex = lstKayitlar.Items.Count - 1;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {


            if (logger.KayitAcik)
            {
                Keys tus = keyData & Keys.KeyCode;
                TusKaydet(tus.ToString());

                if (tus == Keys.Enter || tus == Keys.Space)
                {
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            logger.Baslat();
            btnBaslat.Enabled = false;
            btnDurdur.Enabled = true;
            lblDurum.Text = "Kayıt: AÇIK";
            lblDurum.ForeColor = Color.Green;
            lstKayitlar.Focus();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            logger.Temizle();
            lstKayitlar.Items.Clear();
            lstKayitlar.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (logger.KayitSayisi == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                lstKayitlar.Focus();
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin dosyası (*.txt)|*.txt";
                dialog.FileName = "tus_kayitlari.txt";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        logger.DosyayaKaydet(dialog.FileName);

                        MessageBox.Show("Kayıtlar dosyaya kaydedildi.", "Başarılı",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Dosya kaydedilemedi: " + ex.Message, "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            lstKayitlar.Focus();
        }

        private void lstKayitlar_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
