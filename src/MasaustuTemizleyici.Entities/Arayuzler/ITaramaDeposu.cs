namespace MasaustuTemizleyici.Entities.Arayuzler;

public interface ITaramaDeposu
{
    /// <summary>Taramayı dosya işlemleriyle birlikte kaydeder ve yeni kimliği döndürür.</summary>
    int Ekle(Tarama tarama);

    /// <summary>Taramanın durumunu kaydeder.</summary>
    void Guncelle(Tarama tarama);

    /// <summary>Tek bir dosyanın durumunu, hedefini ve hata mesajını kaydeder.</summary>
    void IslemGuncelle(DosyaIslemi islem);
    Tarama? Getir(int id);
    IReadOnlyList<Tarama> Listele();
}
