using MasaustuTemizleyici.Entities;
using MasaustuTemizleyici.Entities.Arayuzler;

namespace MasaustuTemizleyici.Tests;

/// <summary>Testlerde gerçek diske dokunmadan dosya sistemi gibi davranır.</summary>
public class SahteDosyaSistemi : IDosyaSistemi
{
    public const string Klasor = @"C:\Ornek";
    public static readonly DateTime Tarih = new(2026, 12, 1);

    public Dictionary<string, DosyaBilgisi> Dosyalar { get; } = new(StringComparer.OrdinalIgnoreCase);

    public void DosyaEkle(string ad, long boyut = 10, bool gizli = false)
    {
        string yol = Path.Combine(Klasor, ad);
        Dosyalar[yol] = new DosyaBilgisi(yol, boyut, Tarih, gizli);
    }

    public bool KlasorVarMi(string yol) => yol.Equals(Klasor, StringComparison.OrdinalIgnoreCase);

    public IReadOnlyList<DosyaBilgisi> DosyalariListele(string klasor) => Dosyalar.Values.ToList();

    public DosyaBilgisi? BilgiAl(string yol) => Dosyalar.GetValueOrDefault(yol);

    public void KlasorOlustur(string yol) { }

    public void Tasi(string kaynak, string hedef)
    {
        DosyaBilgisi dosya = Dosyalar[kaynak];
        Dosyalar.Remove(kaynak);
        Dosyalar.Add(hedef, dosya with { TamYol = hedef });
    }

    public void CopKutusunaGonder(string yol) => Dosyalar.Remove(yol);
}
