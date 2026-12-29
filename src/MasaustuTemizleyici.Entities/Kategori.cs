namespace MasaustuTemizleyici.Entities;

/// <summary>Dosyaların toplanacağı grup, örneğin Fotoğraf → "Fotograflar" klasörü.</summary>
public class Kategori
{
    public Kategori(string ad, string klasorAdi)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(ad);
        ArgumentException.ThrowIfNullOrWhiteSpace(klasorAdi);

        Ad = ad.Trim();
        KlasorAdi = klasorAdi.Trim();
        Aktif = true;
    }

    /// <summary>Veritabanı kimliği. Kayıt eklenene kadar 0'dır.</summary>
    public int Id { get; set; }
    public string Ad { get; private set; }
    public string KlasorAdi { get; private set; }
    public bool Aktif { get; private set; }
}
