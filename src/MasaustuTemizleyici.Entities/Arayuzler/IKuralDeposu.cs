namespace MasaustuTemizleyici.Entities.Arayuzler;

public interface IKuralDeposu
{
    int Ekle(DuzenlemeKurali kural);
    void Guncelle(DuzenlemeKurali kural);
    IReadOnlyList<DuzenlemeKurali> Listele(bool yalnizAktif);
}
