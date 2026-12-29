using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.BLL;

public enum KuralTuru
{
    Uzanti,
    Boyut,
    Yas
}

/// <summary>Kural ekranında girilen ham değerler.</summary>
/// <param name="Esik">Boyut kuralında megabayt, yaş kuralında gün. Uzantı kuralında kullanılmaz.</param>
/// <param name="Uzantilar">Virgül veya boşlukla ayrılmış liste, örneğin ".jpg, .png".</param>
public record KuralGirdisi(KuralTuru Tur, string Ad, int Oncelik, KuralIslemi Islem, int? KategoriId, long Esik,
    string Uzantilar)
{
    private const long Megabayt = 1024 * 1024;

    /// <summary>Var olan kuralı ekranda düzenlenebilecek değerlere çevirir.</summary>
    public static KuralGirdisi Yukle(DuzenlemeKurali kural)
    {
        (KuralTuru tur, long esik) = kural switch
        {
            BoyutKurali boyut => (KuralTuru.Boyut, boyut.EnAzBayt / Megabayt),
            YasKurali yas => (KuralTuru.Yas, yas.EnAzGun),
            _ => (KuralTuru.Uzanti, 0L)
        };
        return new KuralGirdisi(tur, kural.Ad, kural.Oncelik, kural.Islem, kural.KategoriId, esik,
            string.Join(", ", kural.Uzantilar));
    }

    /// <summary>Seçilen türe göre doğru kural sınıfını oluşturur.</summary>
    internal DuzenlemeKurali KuralOlustur()
    {
        string[] uzantilar = Uzantilar.Split([',', ';', ' '],
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return Tur switch
        {
            KuralTuru.Uzanti => new UzantiKurali(Ad, Oncelik, Islem, KategoriId, uzantilar),
            KuralTuru.Boyut => new BoyutKurali(Ad, Oncelik, Islem, KategoriId, Esik * Megabayt, uzantilar),
            KuralTuru.Yas => new YasKurali(Ad, Oncelik, Islem, KategoriId, (int)Esik, uzantilar),
            _ => throw new ArgumentException("Kural türü seçilmelidir.")
        };
    }
}
