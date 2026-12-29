namespace MasaustuTemizleyici.Entities.Arayuzler;

public interface ITaramaDeposu
{
    /// <summary>Taramayı dosya işlemleriyle birlikte kaydeder ve yeni kimliği döndürür.</summary>
    int Ekle(Tarama tarama);
    void Guncelle(Tarama tarama);
    Tarama? Getir(int id);
    IReadOnlyList<Tarama> Listele();
}
