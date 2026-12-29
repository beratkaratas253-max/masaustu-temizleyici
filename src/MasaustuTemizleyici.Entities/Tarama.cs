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

    /// <summary>Veritabanındaki kaydı, kayıtlı durumuyla yeniden oluşturur.</summary>
    public static Tarama Yukle(int id, string klasorYolu, DateTime tarih, TaramaDurumu durum,
        IEnumerable<DosyaIslemi> islemler)
    {
        var tarama = new Tarama(klasorYolu, tarih) { Id = id, Durum = durum };
        tarama._islemler.AddRange(islemler);
        return tarama;
    }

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

    /// <summary>Uygulanmış ve hedefinde duran en az bir dosyası olan taramalarda doğrudur.</summary>
    public bool GeriAlinabilir => UygulanmisDurumda && _islemler.Any(i => i.Durum == IslemDurumu.Basarili);

    private bool UygulanmisDurumda => Durum is TaramaDurumu.Uygulandi or TaramaDurumu.KismenUygulandi;

    public void Onayla()
    {
        if (Durum != TaramaDurumu.Onizleme)
            throw new InvalidOperationException("Yalnızca önizlemedeki bir tarama onaylanabilir.");
        if (_islemler.All(i => i.Durum != IslemDurumu.Bekliyor))
            throw new InvalidOperationException("Uygulamak için en az bir dosya seçin.");
        Durum = TaramaDurumu.Onaylandi;
    }

    /// <summary>Bütün dosyalar denendikten sonra çağrılır; sonucu dosyaların durumundan belirler.</summary>
    public void Tamamla()
    {
        if (Durum != TaramaDurumu.Onaylandi)
            throw new InvalidOperationException("Yalnızca onaylanmış bir tarama tamamlanabilir.");
        Durum = _islemler.Any(i => i.Durum == IslemDurumu.Basarisiz)
            ? TaramaDurumu.KismenUygulandi
            : TaramaDurumu.Uygulandi;
    }

    /// <summary>K3: Bir tarama yalnızca bir kez geri alınır.</summary>
    public void GeriAl()
    {
        if (!UygulanmisDurumda)
            throw new InvalidOperationException("Bu işlem geri alınamaz veya zaten geri alındı.");
        Durum = TaramaDurumu.GeriAlindi;
    }
}
