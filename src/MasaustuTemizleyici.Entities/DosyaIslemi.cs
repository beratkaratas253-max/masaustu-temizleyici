namespace MasaustuTemizleyici.Entities;

/// <summary>Bir taramada tek bir dosya için planlanan veya yapılan işlem.</summary>
public class DosyaIslemi
{
    public DosyaIslemi(DosyaBilgisi dosya, int kuralId, KuralIslemi islem, string hedefYol)
    {
        ArgumentNullException.ThrowIfNull(dosya);
        ArgumentException.ThrowIfNullOrWhiteSpace(hedefYol);

        Dosya = dosya;
        KuralId = kuralId;
        Islem = islem;
        HedefYol = hedefYol;
        Durum = IslemDurumu.Bekliyor;
    }

    /// <summary>Veritabanı kimliği. Kayıt eklenene kadar 0'dır.</summary>
    public int Id { get; set; }
    public DosyaBilgisi Dosya { get; }
    public int KuralId { get; }
    public KuralIslemi Islem { get; }
    public string HedefYol { get; private set; }
    public IslemDurumu Durum { get; private set; }
    public string? HataMesaji { get; private set; }
}
