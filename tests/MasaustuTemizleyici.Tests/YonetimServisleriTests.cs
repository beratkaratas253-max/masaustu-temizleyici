using MasaustuTemizleyici.BLL;
using MasaustuTemizleyici.DAL;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.Tests;

public class YonetimServisleriTests
{
    private readonly BellekKategoriDeposu _kategoriDeposu = new();
    private readonly BellekKuralDeposu _kuralDeposu = new();
    private readonly KategoriServisi _kategoriler;
    private readonly KuralServisi _kurallar;
    private readonly Kategori _fotograf;

    public YonetimServisleriTests()
    {
        _kategoriler = new KategoriServisi(_kategoriDeposu, _kuralDeposu);
        _kurallar = new KuralServisi(_kuralDeposu, _kategoriDeposu);
        _fotograf = _kategoriler.Ekle("Fotoğraf", "Fotograflar");
    }

    private KuralGirdisi Girdi(string ad, string uzantilar, KuralTuru tur = KuralTuru.Uzanti, long esik = 0, int oncelik = 1) =>
        new(tur, ad, oncelik, KuralIslemi.Tasi, _fotograf.Id, esik, uzantilar);

    [Theory]
    [InlineData("", "Klasor")]
    [InlineData("Ad", "")]
    [InlineData("Ad", "a/b")]
    [InlineData("FOTOĞRAF", "Baska")]
    [InlineData("Baska", "fotograflar")]
    public void Kategori_GecersizVeyaTekrar_Eklenmez(string ad, string klasor)
    {
        Assert.Throws<IsKuraliException>(() => _kategoriler.Ekle(ad, klasor));
        Assert.Single(_kategoriler.Listele("", pasiflerDahil: true));
    }

    [Fact]
    public void Kategori_AdiDegismedenGuncellenebilir()
    {
        _kategoriler.Guncelle(_fotograf, "Fotoğraf", "Resimler");
        Assert.Equal("Resimler", _kategoriler.Listele("", false)[0].KlasorAdi);
    }

    [Fact]
    public void EtkinKuraliOlanKategori_PasifeAlinamaz()
    {
        DuzenlemeKurali kural = _kurallar.Ekle(Girdi("Resimler", ".jpg"));

        Assert.Throws<IsKuraliException>(() => _kategoriler.PasifeAl(_fotograf));
        Assert.True(_fotograf.Aktif);

        _kurallar.PasifeAl(kural);
        _kategoriler.PasifeAl(_fotograf);
        Assert.False(_fotograf.Aktif);
    }

    [Fact]
    public void AyniUzanti_IkinciEtkinKuralaEklenemez()
    {
        DuzenlemeKurali ilk = _kurallar.Ekle(Girdi("Resimler", ".jpg, .png"));

        IsKuraliException hata = Assert.Throws<IsKuraliException>(() => _kurallar.Ekle(Girdi("Başka", "JPG")));
        Assert.Contains(".jpg", hata.Message);
        Assert.Contains("Resimler", hata.Message);
        Assert.Same(ilk, Assert.Single(_kurallar.Listele("", true)));

        // İlk kural pasif olunca uzantı serbest kalır, ama eski kural artık geri açılamaz.
        _kurallar.PasifeAl(ilk);
        _kurallar.Ekle(Girdi("Başka", "JPG"));
        Assert.Throws<IsKuraliException>(() => _kurallar.AktifEt(ilk));
    }

    [Fact]
    public void YasKurali_UzantiKuraliylaAyniUzantiyiKullanabilir()
    {
        _kurallar.Ekle(Girdi("Resimler", ".jpg"));
        _kurallar.Ekle(Girdi("Eski resimler", ".jpg", KuralTuru.Yas, esik: 90));
        Assert.Equal(2, _kurallar.Listele("", false).Count);
    }

    [Fact]
    public void KuralDegisince_EskiHaliGecmisIcinSaklanir()
    {
        DuzenlemeKurali eski = _kurallar.Ekle(Girdi("Resimler", ".jpg"));

        DuzenlemeKurali yeni = _kurallar.Degistir(eski, Girdi("Resimler", ".jpg .png"));

        Assert.False(eski.Aktif);
        Assert.Equal([".jpg"], eski.Uzantilar);
        Assert.Equal([".jpg", ".png"], yeni.Uzantilar);
        Assert.Same(yeni, Assert.Single(_kurallar.Listele("", false)));
    }

    [Fact]
    public void GecersizDegisiklik_EskiKuraliBozmaz()
    {
        DuzenlemeKurali kural = _kurallar.Ekle(Girdi("Resimler", ".jpg"));

        Assert.Throws<IsKuraliException>(() => _kurallar.Degistir(kural, Girdi("Resimler", "")));
        Assert.Throws<IsKuraliException>(() => _kurallar.Degistir(kural, Girdi("Resimler", "", KuralTuru.Boyut, esik: 0)));
        Assert.Same(kural, Assert.Single(_kurallar.Listele("", true)));
        Assert.True(kural.Aktif);
    }

    [Fact]
    public void BoyutKurali_MegabaytOlarakGirilir()
    {
        var kural = Assert.IsType<BoyutKurali>(_kurallar.Ekle(Girdi("Büyük", "", KuralTuru.Boyut, esik: 100)));
        Assert.Equal(100L * 1024 * 1024, kural.EnAzBayt);
    }

    [Fact]
    public void PasifKategoriyeKuralBaglanamaz()
    {
        _kategoriler.PasifeAl(_fotograf);
        Assert.Throws<IsKuraliException>(() => _kurallar.Ekle(Girdi("Resimler", ".jpg")));
    }

    [Fact]
    public void Arama_TurkceBuyukKucukHarfAyirmaz()
    {
        _kurallar.Ekle(Girdi("İndirilen resimler", ".jpg"));
        _kurallar.Ekle(Girdi("Videolar", ".mp4", oncelik: 2));

        Assert.Equal("İndirilen resimler", Assert.Single(_kurallar.Listele("indirilen", false)).Ad);
        Assert.Equal("Videolar", Assert.Single(_kurallar.Listele("MP4", false)).Ad);
        Assert.Equal(2, _kurallar.Listele("  ", false).Count);
    }
}
