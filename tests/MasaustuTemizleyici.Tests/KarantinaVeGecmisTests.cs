using MasaustuTemizleyici.BLL;
using MasaustuTemizleyici.DAL;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.Tests;

public class KarantinaVeGecmisTests
{
    private const string Karantina = @"C:\Ornek\_Karantina\";

    private readonly SahteDosyaSistemi _disk = new();
    private readonly BellekTaramaDeposu _depo = new();
    private readonly DuzenlemeServisi _duzenleme;
    private readonly KarantinaServisi _karantina;
    private readonly GecmisServisi _gecmis;

    public KarantinaVeGecmisTests()
    {
        _duzenleme = new DuzenlemeServisi(_disk, _depo);
        _karantina = new KarantinaServisi(_disk, _depo);
        _gecmis = new GecmisServisi(_depo);
    }

    /// <summary>.exe dosyalarını karantinaya, diğerlerini Belgeler klasörüne taşır.</summary>
    private Tarama Uygula(DateTime tarih, params string[] adlar)
    {
        var tarama = new Tarama(SahteDosyaSistemi.Klasor, tarih);
        foreach (string ad in adlar)
        {
            _disk.DosyaEkle(ad);
            DosyaBilgisi dosya = _disk.BilgiAl(@"C:\Ornek\" + ad)!;
            tarama.IslemEkle(dosya.Uzanti == ".exe"
                ? new DosyaIslemi(dosya, 1, "Eski", KuralIslemi.Karantina, Karantina + ad)
                : new DosyaIslemi(dosya, 2, "Belge", KuralIslemi.Tasi, @"C:\Ornek\Belgeler\" + ad));
        }
        _duzenleme.Onayla(tarama);
        _duzenleme.Uygula(tarama);
        return tarama;
    }

    [Fact]
    public void Karantina_YalnizcaKarantinadaDuranDosyalariListeler()
    {
        Uygula(SahteDosyaSistemi.Tarih, "a.exe", "b.exe", "odev.pdf");
        _disk.Dosyalar.Remove(Karantina + "b.exe"); // Kullanıcı elle silmiş.

        Assert.Equal("a.exe", Assert.Single(_karantina.Listele()).Islem.Dosya.Ad);
    }

    [Fact]
    public void CopeGonderilenDosya_ListedenCikarVeKaydedilir()
    {
        Tarama tarama = Uygula(SahteDosyaSistemi.Tarih, "a.exe", "b.exe");

        IReadOnlyList<string> sorunlar = _karantina.CopeGonder([tarama.Islemler[0]]);

        Assert.Empty(sorunlar);
        Assert.Equal(IslemDurumu.CopeGonderildi, tarama.Islemler[0].Durum);
        Assert.False(_disk.Dosyalar.ContainsKey(Karantina + "a.exe"));
        Assert.Equal("b.exe", Assert.Single(_karantina.Listele()).Islem.Dosya.Ad);
    }

    [Fact]
    public void KarantinadaOlmayanDosya_CopeGonderilemez()
    {
        Tarama tarama = Uygula(SahteDosyaSistemi.Tarih, "odev.pdf");

        Assert.Throws<IsKuraliException>(() => _karantina.CopeGonder([tarama.Islemler[0]]));
        Assert.True(_disk.Dosyalar.ContainsKey(@"C:\Ornek\Belgeler\odev.pdf"));
    }

    [Fact]
    public void CopeGonderilenlerDisindakiler_GeriAlinabilir()
    {
        Tarama tarama = Uygula(SahteDosyaSistemi.Tarih, "a.exe", "odev.pdf");
        _karantina.CopeGonder([tarama.Islemler[0]]);

        _duzenleme.GeriAl(tarama);

        Assert.Equal([@"C:\Ornek\odev.pdf"], _disk.Dosyalar.Keys);
        Assert.Equal(TaramaDurumu.GeriAlindi, tarama.Durum);
        Assert.Equal(IslemDurumu.CopeGonderildi, tarama.Islemler[0].Durum);
    }

    [Fact]
    public void HepsiCopeGonderilmisTarama_GeriAlinamaz()
    {
        Tarama tarama = Uygula(SahteDosyaSistemi.Tarih, "a.exe");
        _karantina.CopeGonder([tarama.Islemler[0]]);

        Assert.False(tarama.GeriAlinabilir);
        Assert.Null(_duzenleme.SonGeriAlinabilir());
        Assert.Throws<IsKuraliException>(() => _duzenleme.GeriAl(tarama));
    }

    [Fact]
    public void Gecmis_FiltrelerTekBasinaVeBirlikteCalisir()
    {
        Tarama ocak = Uygula(new DateTime(2027, 1, 10, 9, 0, 0), "a.exe");
        Tarama subat = Uygula(new DateTime(2027, 2, 5, 23, 30, 0), "odev.pdf");
        Tarama mart = Uygula(new DateTime(2027, 3, 1), "rapor.pdf", "c.exe");
        _duzenleme.GeriAl(ocak);

        Assert.Equal([mart, subat, ocak], _gecmis.Listele(new GecmisFiltresi()));
        Assert.Equal([subat], _gecmis.Listele(new GecmisFiltresi(Ilk: new DateTime(2027, 2, 1), Son: new DateTime(2027, 2, 5))));
        Assert.Equal([ocak], _gecmis.Listele(new GecmisFiltresi(Durum: TaramaDurumu.GeriAlindi)));
        Assert.Equal([mart, ocak], _gecmis.Listele(new GecmisFiltresi(Uzanti: "EXE")));
        Assert.Equal([mart], _gecmis.Listele(new GecmisFiltresi(Durum: TaramaDurumu.Uygulandi, Uzanti: ".exe")));
    }

    [Fact]
    public void Gecmis_TersTarihAraligi_Reddedilir()
    {
        Assert.Throws<IsKuraliException>(() =>
            _gecmis.Listele(new GecmisFiltresi(Ilk: new DateTime(2027, 2, 2), Son: new DateTime(2027, 2, 1))));
    }
}
