namespace WinFormsApp1;

public class KeyRecord
{
    public DateTime Zaman { get; }
    public string TusAdi { get; }

    public KeyRecord(string tusAdi)
    {
        Zaman = DateTime.Now;
        TusAdi = tusAdi;
    }

    public override string ToString()
    {
        return Zaman.ToString("HH:mm:ss") + " - " + TusAdi;
    }
}