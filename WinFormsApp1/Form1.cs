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

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (lstKayitlar.Items.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                        List<string> satirlar = new List<string>();
                        foreach (var oge in lstKayitlar.Items)
                        {
                            satirlar.Add(oge.ToString());
                        }

                        File.WriteAllLines(dialog.FileName, satirlar);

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
        }
    }
}
