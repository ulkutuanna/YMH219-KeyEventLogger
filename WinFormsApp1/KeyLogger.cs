namespace WinFormsApp1;

public class KeyLogger
{
    private readonly List<KeyRecord> kayitlar = new List<KeyRecord>();

    public bool KayitAcik { get; private set; }

    public int KayitSayisi
    {
        get { return kayitlar.Count; }
    }

    public void Baslat()
    {
        KayitAcik = true;
    }

    public void Durdur()
    {
        KayitAcik = false;
    }

    public void Temizle()
    {
        kayitlar.Clear();
    }

    public KeyRecord Ekle(string tusAdi)
    {
        KeyRecord kayit = new KeyRecord(tusAdi);
        kayitlar.Add(kayit);
        return kayit;
    }

    public void DosyayaKaydet(string dosyaYolu)
    {
        List<string> satirlar = new List<string>();
        foreach (KeyRecord kayit in kayitlar)
        {
            satirlar.Add(kayit.ToString());
        }
        File.WriteAllLines(dosyaYolu, satirlar);
    }
}