using MasaustuTemizleyici.BLL;
using MasaustuTemizleyici.DAL;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.Tests;

public class TaramaServisiTests
{
    private static readonly DateTime Simdi = new(2026, 12, 30);
    private readonly SahteDosyaSistemi _disk = new();
    private readonly BellekKuralDeposu _kurallar = new();
    private readonly BellekKategoriDeposu _kategoriler = new();
    private readonly TaramaServisi _servis;

    public TaramaServisiTests()
    {
        int fotograf = _kategoriler.Ekle(new Kategori("Fotoğraf", "Fotograflar"));
        _kurallar.Ekle(new UzantiKurali("Fotoğraf kuralı", 2, KuralIslemi.Tasi, fotograf, [".jpg"]));
        _servis = new TaramaServisi(_disk, _kurallar, _kategoriler,
            new KlasorGuvenligi([@"C:\Windows"], []), () => Simdi);
    }

    [Fact]
    public void EslesenDosya_KategoriKlasorunePlanlanir()
    {
        _disk.DosyaEkle("tatil.jpg");
        _disk.DosyaEkle("not.txt");

        Tarama tarama = _servis.Tara(SahteDosyaSistemi.Klasor);

        DosyaIslemi islem = Assert.Single(tarama.Islemler);
        Assert.Equal(@"C:\Ornek\Fotograflar\tatil.jpg", islem.HedefYol);
        Assert.Equal("Fotoğraf kuralı", islem.KuralAdi);
        Assert.Equal(TaramaDurumu.Onizleme, tarama.Durum);
    }

    [Fact]
    public void BirdenFazlaKuralUyarsa_OnceligiKucukOlanUygulanir()
    {
        _kurallar.Ekle(new BoyutKurali("Büyük dosyalar", 1, KuralIslemi.Karantina, null, 1000, []));
        _disk.DosyaEkle("buyuk.jpg", boyut: 5000);
        _disk.DosyaEkle("kucuk.jpg", boyut: 10);

        Tarama tarama = _servis.Tara(SahteDosyaSistemi.Klasor);

        Assert.Equal(@"C:\Ornek\_Karantina\buyuk.jpg", tarama.Islemler.Single(i => i.Dosya.Ad == "buyuk.jpg").HedefYol);
        Assert.Equal(@"C:\Ornek\Fotograflar\kucuk.jpg", tarama.Islemler.Single(i => i.Dosya.Ad == "kucuk.jpg").HedefYol);
    }

    [Fact]
    public void GizliDosyaVeKisayol_HicListelenmez()
    {
        _kurallar.Ekle(new YasKurali("Eski her şey", 1, KuralIslemi.Karantina, null, 1, []));
        _disk.DosyaEkle("gizli.jpg", gizli: true);
        _disk.DosyaEkle("Chrome.lnk");
        _disk.DosyaEkle("Oyun.URL");

        Assert.Empty(_servis.Tara(SahteDosyaSistemi.Klasor).Islemler);
    }

    [Fact]
    public void YasakVeyaOlmayanKlasor_Taranmaz()
    {
        Assert.Throws<IsKuraliException>(() => _servis.Tara(@"C:\Windows"));
        Assert.Throws<IsKuraliException>(() => _servis.Tara(@"C:\Yok"));
    }

    [Fact]
    public void HaricTutulanDosya_YenidenDahilEdilebilir()
    {
        _disk.DosyaEkle("tatil.jpg");
        DosyaIslemi islem = _servis.Tara(SahteDosyaSistemi.Klasor).Islemler[0];

        islem.HaricTut();
        Assert.Equal(IslemDurumu.Haric, islem.Durum);
        islem.DahilEt();
        Assert.Equal(IslemDurumu.Bekliyor, islem.Durum);
    }
}
