using MasaustuTemizleyici.Entities;
using MasaustuTemizleyici.Entities.Arayuzler;

namespace MasaustuTemizleyici.DAL;

/// <summary>MySQL bağlantısı hazır olana kadar ve testlerde kullanılan geçici depo.</summary>
public class BellekKategoriDeposu : IKategoriDeposu
{
    private readonly List<Kategori> _kategoriler = [];

    public int Ekle(Kategori kategori)
    {
        kategori.Id = _kategoriler.Count + 1;
        _kategoriler.Add(kategori);
        return kategori.Id;
    }

    // Aynı nesne tutulduğu için değişiklik zaten bellektedir.
    public void Guncelle(Kategori kategori) { }

    public IReadOnlyList<Kategori> Listele(bool yalnizAktif) =>
        _kategoriler.Where(k => k.Aktif || !yalnizAktif).ToList();
}
