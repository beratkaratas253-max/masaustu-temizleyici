namespace MasaustuTemizleyici.Entities;

/// <summary>Bir klasörün taranmasıyla başlayan düzenleme işlemi.</summary>
public class Tarama
{
    private readonly List<DosyaIslemi> _islemler = [];

    public Tarama(string klasorYolu, DateTime tarih)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(klasorYolu);

        KlasorYolu = klasorYolu;
        Tarih = tarih;
        Durum = TaramaDurumu.Onizleme;
    }

    /// <summary>Veritabanı kimliği. Kayıt eklenene kadar 0'dır.</summary>
    public int Id { get; set; }
    public string KlasorYolu { get; }
    public DateTime Tarih { get; }
    public TaramaDurumu Durum { get; private set; }

    /// <summary>Dışarıya salt okunur verilir; dosya yalnızca <see cref="IslemEkle"/> ile eklenir.</summary>
    public IReadOnlyList<DosyaIslemi> Islemler => _islemler.AsReadOnly();

    public void IslemEkle(DosyaIslemi islem)
    {
        ArgumentNullException.ThrowIfNull(islem);

        bool zatenVar = _islemler.Any(i =>
            string.Equals(i.Dosya.TamYol, islem.Dosya.TamYol, StringComparison.OrdinalIgnoreCase));
        if (zatenVar)
        {
            throw new InvalidOperationException($"{islem.Dosya.Ad} bu taramaya zaten eklendi.");
        }

        _islemler.Add(islem);
    }
}
