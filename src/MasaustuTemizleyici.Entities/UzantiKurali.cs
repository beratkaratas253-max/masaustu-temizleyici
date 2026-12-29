namespace MasaustuTemizleyici.Entities;

/// <summary>Dosyayı uzantısına göre seçer, örneğin .jpg ve .png.</summary>
public class UzantiKurali : DuzenlemeKurali
{
    public UzantiKurali(string ad, int oncelik, KuralIslemi islem, int? kategoriId, IEnumerable<string> uzantilar)
        : base(ad, oncelik, islem, kategoriId, uzantilar)
    {
        if (Uzantilar.Count == 0)
            throw new ArgumentException("Uzantı kuralında en az bir uzantı olmalıdır.");
    }

    public override bool Eslesir(DosyaBilgisi dosya, DateTime simdi) => UzantiUyuyor(dosya);
}
