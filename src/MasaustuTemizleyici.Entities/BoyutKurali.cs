namespace MasaustuTemizleyici.Entities;

/// <summary>Belirlenen boyuta ulaşan dosyaları seçer. İstenirse uzantıyla sınırlanır.</summary>
public class BoyutKurali : DuzenlemeKurali
{
    public BoyutKurali(string ad, int oncelik, KuralIslemi islem, int? kategoriId, long enAzBayt,
        IEnumerable<string> uzantilar)
        : base(ad, oncelik, islem, kategoriId, uzantilar)
    {
        if (enAzBayt <= 0)
            throw new ArgumentException("Boyut sıfırdan büyük olmalıdır.");
        EnAzBayt = enAzBayt;
    }

    public long EnAzBayt { get; private set; }

    public override bool Eslesir(DosyaBilgisi dosya, DateTime simdi) =>
        dosya.BoyutBayt >= EnAzBayt && UzantiUyuyor(dosya);
}
