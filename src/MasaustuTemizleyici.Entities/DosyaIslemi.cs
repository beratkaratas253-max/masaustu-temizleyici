namespace MasaustuTemizleyici.Entities;

/// <summary>Bir taramada tek bir dosya için planlanan veya yapılan işlem.</summary>
public class DosyaIslemi
{
    public DosyaIslemi(DosyaBilgisi dosya, int kuralId, string kuralAdi, KuralIslemi islem, string hedefYol)
    {
        ArgumentNullException.ThrowIfNull(dosya);
        ArgumentException.ThrowIfNullOrWhiteSpace(hedefYol);

        Dosya = dosya;
        KuralId = kuralId;
        KuralAdi = kuralAdi;
        Islem = islem;
        HedefYol = hedefYol;
        Durum = IslemDurumu.Bekliyor;
    }

    /// <summary>Veritabanı kimliği. Kayıt eklenene kadar 0'dır.</summary>
    public int Id { get; set; }
    public DosyaBilgisi Dosya { get; }
    public int KuralId { get; }
    public string KuralAdi { get; }
    public KuralIslemi Islem { get; }
    public string HedefYol { get; private set; }
    public IslemDurumu Durum { get; private set; }
    public string? HataMesaji { get; private set; }

    /// <summary>Veritabanındaki kaydı, kayıtlı durumuyla yeniden oluşturur.</summary>
    public static DosyaIslemi Yukle(int id, DosyaBilgisi dosya, int kuralId, string kuralAdi, KuralIslemi islem,
        string hedefYol, IslemDurumu durum, string? hataMesaji) =>
        new(dosya, kuralId, kuralAdi, islem, hedefYol) { Id = id, Durum = durum, HataMesaji = hataMesaji };

    /// <summary>Kullanıcı önizlemede dosyanın işaretini kaldırdığında çağrılır.</summary>
    public void HaricTut() => DurumDegistir(IslemDurumu.Bekliyor, IslemDurumu.Haric);

    public void DahilEt() => DurumDegistir(IslemDurumu.Haric, IslemDurumu.Bekliyor);

    /// <param name="gercekHedef">Aynı adlı dosya yüzünden planlanan hedeften farklı olabilir.</param>
    public void BasariliOl(string gercekHedef)
    {
        DurumDegistir(IslemDurumu.Bekliyor, IslemDurumu.Basarili);
        HedefYol = gercekHedef;
    }

    public void BasarisizOl(string neden)
    {
        DurumDegistir(IslemDurumu.Bekliyor, IslemDurumu.Basarisiz);
        HataMesaji = neden;
    }

    public void GeriAlindiOlarakIsaretle()
    {
        DurumDegistir(IslemDurumu.Basarili, IslemDurumu.GeriAlindi);
        HataMesaji = null;
    }

    /// <summary>Dosya karantina klasöründe bekliyorsa doğrudur.</summary>
    public bool Karantinada => Islem == KuralIslemi.Karantina && Durum == IslemDurumu.Basarili;

    public void CopeGonderildiOlarakIsaretle()
    {
        if (!Karantinada)
            throw new InvalidOperationException($"{Dosya.Ad} karantinada değil.");
        Durum = IslemDurumu.CopeGonderildi;
        HataMesaji = null;
    }

    /// <summary>Dosya hâlâ hedefte sayılır, geri alma daha sonra yeniden denenebilir.</summary>
    public void GeriAlinamadi(string neden) => HataMesaji = neden;

    private void DurumDegistir(IslemDurumu beklenen, IslemDurumu yeni)
    {
        if (Durum == yeni) return;
        if (Durum != beklenen)
            throw new InvalidOperationException($"{Dosya.Ad} artık değiştirilemez.");
        Durum = yeni;
    }
}
