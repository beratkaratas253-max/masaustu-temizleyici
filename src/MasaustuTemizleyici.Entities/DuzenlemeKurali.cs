namespace MasaustuTemizleyici.Entities;

/// <summary>
/// Bütün düzenleme kurallarının ortak tabanı. Alt sınıflar yalnızca
/// bir dosyanın kurala uyup uymadığını kendilerine göre belirler.
/// </summary>
public abstract class DuzenlemeKurali
{
    protected DuzenlemeKurali(string ad, int oncelik, KuralIslemi islem, int? kategoriId,
        IEnumerable<string> uzantilar)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Kural adı boş bırakılamaz.");
        if (ad.Trim().Length > 100)
            throw new ArgumentException("Kural adı en fazla 100 karakter olabilir.");
        if (oncelik < 1)
            throw new ArgumentException("Öncelik en az 1 olmalıdır.");
        if (islem == KuralIslemi.Tasi && kategoriId is null)
            throw new ArgumentException("Taşıma kuralı için kategori seçilmelidir.");

        Ad = ad.Trim();
        Oncelik = oncelik;
        Islem = islem;
        KategoriId = islem == KuralIslemi.Tasi ? kategoriId : null;
        Uzantilar = uzantilar.Select(UzantiyiDuzelt).Distinct().ToList().AsReadOnly();
        Aktif = true;
    }

    /// <summary>Veritabanı kimliği. Kayıt eklenene kadar 0'dır.</summary>
    public int Id { get; set; }
    public string Ad { get; private set; }

    /// <summary>Küçük sayı önce denenir.</summary>
    public int Oncelik { get; private set; }
    public bool Aktif { get; private set; }
    public KuralIslemi Islem { get; private set; }

    /// <summary>Taşıma kurallarında hedef kategori. Karantina kurallarında boştur.</summary>
    public int? KategoriId { get; private set; }

    /// <summary>Boşsa kural bütün uzantılar için geçerlidir.</summary>
    public IReadOnlyList<string> Uzantilar { get; private set; }

    /// <summary>Dosyanın bu kurala uyup uymadığını söyler. Her kural türü farklı karar verir.</summary>
    public abstract bool Eslesir(DosyaBilgisi dosya, DateTime simdi);

    /// <summary>Kural yok edilmez, pasife alınır; böylece geçmiş kayıtları bozulmaz.</summary>
    public void PasifeAl() => Aktif = false;

    public void AktifEt() => Aktif = true;

    protected bool UzantiUyuyor(DosyaBilgisi dosya) =>
        Uzantilar.Count == 0 || Uzantilar.Contains(dosya.Uzanti);

    /// <summary>"JPG", ".jpg" ve " .Jpg " yazımlarını tek biçime (".jpg") getirir.</summary>
    private static string UzantiyiDuzelt(string uzanti)
    {
        string sade = uzanti.Trim().TrimStart('.').ToLowerInvariant();
        if (sade.Length is 0 or > 40 || sade.Contains('.') || sade.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new ArgumentException($"Geçersiz uzantı: '{uzanti}'");
        return "." + sade;
    }
}
