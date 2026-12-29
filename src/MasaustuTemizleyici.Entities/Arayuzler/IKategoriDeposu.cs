namespace MasaustuTemizleyici.Entities.Arayuzler;

public interface IKategoriDeposu
{
    int Ekle(Kategori kategori);
    void Guncelle(Kategori kategori);
    IReadOnlyList<Kategori> Listele(bool yalnizAktif);
}
