using MasaustuTemizleyici.BLL;
using MasaustuTemizleyici.DAL;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.Tests;

public class DuzenlemeServisiTests
{
    private const string Kaynak = @"C:\Ornek\";
    private const string Hedef = @"C:\Ornek\Fotograflar\";

    private readonly SahteDosyaSistemi _disk = new();
    private readonly BellekTaramaDeposu _depo = new();
    private readonly DuzenlemeServisi _servis;

    public DuzenlemeServisiTests() => _servis = new DuzenlemeServisi(_disk, _depo);

    private Tarama OnizlemeHazirla(params string[] adlar)
    {
        var tarama = new Tarama(SahteDosyaSistemi.Klasor, SahteDosyaSistemi.Tarih);
        foreach (string ad in adlar)
        {
            _disk.DosyaEkle(ad);
            tarama.IslemEkle(new DosyaIslemi(_disk.BilgiAl(Kaynak + ad)!, 1, "Fotoğraf", KuralIslemi.Tasi, Hedef + ad));
        }
        return tarama;
    }

    private Tarama Uygulanmis(params string[] adlar)
    {
        Tarama tarama = OnizlemeHazirla(adlar);
        _servis.Onayla(tarama);
        _servis.Uygula(tarama);
        return tarama;
    }

    [Fact]
    public void OnaylananTarama_DosyalariTasirVeKaydeder()
    {
        Tarama tarama = Uygulanmis("a.jpg", "b.jpg");

        Assert.Equal(TaramaDurumu.Uygulandi, tarama.Durum);
        Assert.Equal([Hedef + "a.jpg", Hedef + "b.jpg"], _disk.Dosyalar.Keys.Order());
        Assert.Same(tarama, _depo.Getir(tarama.Id));
    }

    [Fact]
    public void OnaysizTarama_Uygulanamaz_DosyalarYerindeKalir()
    {
        Tarama tarama = OnizlemeHazirla("a.jpg");

        Assert.Throws<IsKuraliException>(() => _servis.Uygula(tarama));
        Assert.Equal([Kaynak + "a.jpg"], _disk.Dosyalar.Keys);
    }

    [Fact]
    public void HicDosyaSecilmemisse_Onaylanamaz()
    {
        Tarama tarama = OnizlemeHazirla("a.jpg");
        tarama.Islemler[0].HaricTut();

        Assert.Throws<IsKuraliException>(() => _servis.Onayla(tarama));
        Assert.Equal(TaramaDurumu.Onizleme, tarama.Durum);
    }

    [Fact]
    public void HaricTutulanDosya_Tasinmaz()
    {
        Tarama tarama = OnizlemeHazirla("a.jpg", "b.jpg");
        tarama.Islemler[0].HaricTut();
        _servis.Onayla(tarama);
        _servis.Uygula(tarama);

        Assert.Equal([Kaynak + "a.jpg", Hedef + "b.jpg"], _disk.Dosyalar.Keys.Order());
        Assert.Equal(TaramaDurumu.Uygulandi, tarama.Durum);
    }

    [Fact]
    public void AyniAdliDosyaVarsa_UzerineYazilmaz()
    {
        Tarama tarama = OnizlemeHazirla("a.jpg");
        _disk.DosyaEkle(@"Fotograflar\a.jpg", boyut: 999);
        _disk.DosyaEkle(@"Fotograflar\a (1).jpg", boyut: 888);
        _servis.Onayla(tarama);
        _servis.Uygula(tarama);

        Assert.Equal(999, _disk.Dosyalar[Hedef + "a.jpg"].BoyutBayt);
        Assert.Equal(888, _disk.Dosyalar[Hedef + "a (1).jpg"].BoyutBayt);
        Assert.Equal(Hedef + "a (2).jpg", tarama.Islemler[0].HedefYol);
        Assert.True(_disk.Dosyalar.ContainsKey(Hedef + "a (2).jpg"));
    }

    [Fact]
    public void SilinenVeyaDegisenDosya_Atlanir_DigerleriTasinir()
    {
        Tarama tarama = OnizlemeHazirla("silinen.jpg", "degisen.jpg", "saglam.jpg");
        _disk.Dosyalar.Remove(Kaynak + "silinen.jpg");
        _disk.DosyaEkle("degisen.jpg", boyut: 12345);
        _servis.Onayla(tarama);
        _servis.Uygula(tarama);

        Assert.Equal([IslemDurumu.Basarisiz, IslemDurumu.Basarisiz, IslemDurumu.Basarili], tarama.Islemler.Select(i => i.Durum));
        Assert.NotNull(tarama.Islemler[0].HataMesaji);
        Assert.Equal(TaramaDurumu.KismenUygulandi, tarama.Durum);
        Assert.True(_disk.Dosyalar.ContainsKey(Kaynak + "degisen.jpg"));
    }

    [Fact]
    public void GeriAl_DosyalariEskiYerineKoyar_IkinciKezReddedilir()
    {
        Tarama tarama = Uygulanmis("a.jpg", "b.jpg");

        _servis.GeriAl(tarama);

        Assert.Equal([Kaynak + "a.jpg", Kaynak + "b.jpg"], _disk.Dosyalar.Keys.Order());
        Assert.Equal(TaramaDurumu.GeriAlindi, tarama.Durum);
        Assert.Throws<IsKuraliException>(() => _servis.GeriAl(tarama));
    }

    [Fact]
    public void GeriAl_EskiYerdeYeniDosyaVarsa_OnuEzmez()
    {
        Tarama tarama = Uygulanmis("a.jpg");
        _disk.DosyaEkle("a.jpg", boyut: 777);

        _servis.GeriAl(tarama);

        Assert.Equal(777, _disk.Dosyalar[Kaynak + "a.jpg"].BoyutBayt);
        Assert.True(_disk.Dosyalar.ContainsKey(Kaynak + "a (1).jpg"));
    }

    [Fact]
    public void GeriAl_BirDosyaDonemezse_SonraYenidenDenenebilir()
    {
        Tarama tarama = Uygulanmis("a.jpg", "b.jpg");
        DosyaBilgisi b = _disk.Dosyalar[Hedef + "b.jpg"];
        _disk.Dosyalar.Remove(Hedef + "b.jpg");

        _servis.GeriAl(tarama);
        Assert.Equal(TaramaDurumu.Uygulandi, tarama.Durum);
        Assert.NotNull(tarama.Islemler[1].HataMesaji);

        _disk.Dosyalar[Hedef + "b.jpg"] = b;
        _servis.GeriAl(tarama);
        Assert.Equal(TaramaDurumu.GeriAlindi, tarama.Durum);
        Assert.Null(tarama.Islemler[1].HataMesaji);
    }

    [Fact]
    public void KayitBasarisizOlursa_DosyaEskiYerineDoner()
    {
        Tarama tarama = OnizlemeHazirla("a.jpg");
        var servis = new DuzenlemeServisi(_disk, new BozukTaramaDeposu());
        servis.Onayla(tarama);

        Assert.Throws<IsKuraliException>(() => servis.Uygula(tarama));
        Assert.Equal([Kaynak + "a.jpg"], _disk.Dosyalar.Keys);
    }

    /// <summary>Dosya taşındıktan sonra bağlantısı kopan veritabanını taklit eder.</summary>
    private class BozukTaramaDeposu : BellekTaramaDeposu
    {
        public override void IslemGuncelle(DosyaIslemi islem) => throw new InvalidOperationException("Bağlantı koptu");
    }
}
