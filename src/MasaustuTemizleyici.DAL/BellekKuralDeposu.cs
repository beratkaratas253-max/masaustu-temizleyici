using MasaustuTemizleyici.Entities;
using MasaustuTemizleyici.Entities.Arayuzler;

namespace MasaustuTemizleyici.DAL;

/// <summary>MySQL bağlantısı hazır olana kadar ve testlerde kullanılan geçici depo.</summary>
public class BellekKuralDeposu : IKuralDeposu
{
    private readonly List<DuzenlemeKurali> _kurallar = [];

    public int Ekle(DuzenlemeKurali kural)
    {
        kural.Id = _kurallar.Count + 1;
        _kurallar.Add(kural);
        return kural.Id;
    }

    // Aynı nesne tutulduğu için değişiklik zaten bellektedir.
    public void Guncelle(DuzenlemeKurali kural) { }

    public void Degistir(DuzenlemeKurali eski, DuzenlemeKurali yeni)
    {
        Ekle(yeni);
        eski.PasifeAl();
    }

    public IReadOnlyList<DuzenlemeKurali> Listele(bool yalnizAktif) =>
        _kurallar.Where(k => k.Aktif || !yalnizAktif).ToList();
}
