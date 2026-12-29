namespace MasaustuTemizleyici.Entities;

/// <summary>Dosyaların toplanacağı grup, örneğin Fotoğraf → "Fotograflar" klasörü.</summary>
public class Kategori
{
    /// <summary>Gereksiz dosyaların taşındığı klasör. Kategori klasörü olarak kullanılamaz.</summary>
    public const string KarantinaKlasoru = "_Karantina";

    public const int EnUzunAd = 100;

    public Kategori(string ad, string klasorAdi)
    {
        Ad = AdiDogrula(ad);
        KlasorAdi = KlasorAdiniDogrula(klasorAdi);
        Aktif = true;
    }

    /// <summary>Veritabanı kimliği. Kayıt eklenene kadar 0'dır.</summary>
    public int Id { get; set; }
    public string Ad { get; private set; }
    public string KlasorAdi { get; private set; }
    public bool Aktif { get; private set; }

    /// <summary>Kategori yok edilmez, pasife alınır; böylece eski kayıtlar bozulmaz.</summary>
    public void PasifeAl() => Aktif = false;

    public void AktifEt() => Aktif = true;

    public void Degistir(string ad, string klasorAdi)
    {
        // İkisi de doğrulanmadan hiçbiri değişmez.
        string yeniAd = AdiDogrula(ad);
        string yeniKlasorAdi = KlasorAdiniDogrula(klasorAdi);
        Ad = yeniAd;
        KlasorAdi = yeniKlasorAdi;
    }

    private static string AdiDogrula(string ad)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Kategori adı boş bırakılamaz.");
        if (ad.Trim().Length > EnUzunAd)
            throw new ArgumentException($"Kategori adı en fazla {EnUzunAd} karakter olabilir.");
        return ad.Trim();
    }

    /// <summary>Hedef, taranan klasörün dışına çıkamasın diye yalnızca düz bir klasör adı kabul edilir.</summary>
    private static string KlasorAdiniDogrula(string klasorAdi)
    {
        string sade = (klasorAdi ?? "").Trim();
        if (sade.Length == 0)
            throw new ArgumentException("Klasör adı boş bırakılamaz.");
        if (sade.Length > EnUzunAd)
            throw new ArgumentException($"Klasör adı en fazla {EnUzunAd} karakter olabilir.");
        if (sade.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || sade.EndsWith('.'))
            throw new ArgumentException($"Geçersiz klasör adı: '{klasorAdi}'");
        if (sade.Equals(KarantinaKlasoru, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"{KarantinaKlasoru} adı karantina için ayrılmıştır.");
        return sade;
    }
}
