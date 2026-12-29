namespace MasaustuTemizleyici.Entities;

/// <summary>Belirlenen gün kadar değiştirilmemiş dosyaları seçer. İstenirse uzantıyla sınırlanır.</summary>
public class YasKurali : DuzenlemeKurali
{
    public YasKurali(string ad, int oncelik, KuralIslemi islem, int? kategoriId, int enAzGun,
        IEnumerable<string> uzantilar)
        : base(ad, oncelik, islem, kategoriId, uzantilar)
    {
        if (enAzGun <= 0)
            throw new ArgumentException("Gün sayısı sıfırdan büyük olmalıdır.");
        EnAzGun = enAzGun;
    }

    public int EnAzGun { get; private set; }

    public override bool Eslesir(DosyaBilgisi dosya, DateTime simdi) =>
        (simdi - dosya.SonDegisiklik).TotalDays >= EnAzGun && UzantiUyuyor(dosya);
}
