namespace MasaustuTemizleyici.Entities;

/// <summary>Bir taramanın önizlemeden geri almaya kadar geçtiği aşamalar.</summary>
public enum TaramaDurumu
{
    Onizleme,
    Onaylandi,
    Uygulandi,
    KismenUygulandi,
    GeriAlindi,
    IptalEdildi
}
