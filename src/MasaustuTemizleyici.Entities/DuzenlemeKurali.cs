namespace MasaustuTemizleyici.Entities;

/// <summary>
/// Bütün düzenleme kurallarının ortak tabanı. Alt sınıflar yalnızca
/// bir dosyanın kurala uyup uymadığını kendilerine göre belirler.
/// </summary>
public abstract class DuzenlemeKurali
{
    protected DuzenlemeKurali(string ad, int oncelik, KuralIslemi islem, int? kategoriId)
    {
        Ad = ad;
        Oncelik = oncelik;
        Islem = islem;
        KategoriId = kategoriId;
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

    public abstract bool Eslesir(DosyaBilgisi dosya, DateTime simdi);
}
