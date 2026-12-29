using MasaustuTemizleyici.Entities;
using MasaustuTemizleyici.Entities.Arayuzler;

namespace MasaustuTemizleyici.DAL;

/// <summary>MySQL bağlantısı hazır olana kadar ve testlerde kullanılan geçici depo.</summary>
public class BellekTaramaDeposu : ITaramaDeposu
{
    private readonly List<Tarama> _taramalar = [];

    public int Ekle(Tarama tarama)
    {
        tarama.Id = _taramalar.Count + 1;
        _taramalar.Add(tarama);
        return tarama.Id;
    }

    // Aynı nesneler tutulduğu için değişiklikler zaten bellektedir.
    public void Guncelle(Tarama tarama) { }
    public virtual void IslemGuncelle(DosyaIslemi islem) { }

    public Tarama? Getir(int id) => _taramalar.FirstOrDefault(t => t.Id == id);

    public IReadOnlyList<Tarama> Listele() => _taramalar.ToList();
}
