namespace MasaustuTemizleyici.Entities.Arayuzler;

public interface IKuralDeposu
{
    int Ekle(DuzenlemeKurali kural);
    void Guncelle(DuzenlemeKurali kural);

    /// <summary>Tek işlemde yeni kuralı ekler ve eskisini pasife alır.</summary>
    void Degistir(DuzenlemeKurali eski, DuzenlemeKurali yeni);

    IReadOnlyList<DuzenlemeKurali> Listele(bool yalnizAktif);
}
