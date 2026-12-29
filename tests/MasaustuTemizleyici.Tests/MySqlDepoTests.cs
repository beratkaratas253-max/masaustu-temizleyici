using MasaustuTemizleyici.BLL;
using MasaustuTemizleyici.DAL;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.Tests;

public class MySqlDepoTests : IClassFixture<MySqlTestOrtami>
{
    private static readonly DateTime Tarih = new(2026, 12, 30, 14, 5, 6);

    private readonly string _baglanti = MySqlTestOrtami.BaglantiMetni ?? "";

    private MySqlKategoriDeposu Kategoriler => new(_baglanti);
    private MySqlKuralDeposu Kurallar => new(_baglanti);
    private MySqlTaramaDeposu Taramalar => new(_baglanti);

    private static Tarama YeniTarama(params string[] adlar)
    {
        var tarama = new Tarama(@"C:\Ornek", Tarih);
        foreach (string ad in adlar)
            tarama.IslemEkle(new DosyaIslemi(new DosyaBilgisi(@"C:\Ornek\" + ad, 2048, Tarih.AddDays(-3), false),
                3, "Fotoğraflar", KuralIslemi.Tasi, @"C:\Ornek\Fotograflar\" + ad));
        return tarama;
    }

    [MySqlFact]
    public void OrnekVeri_TurkceKarakterlerleOkunur()
    {
        Assert.Contains(Kategoriler.Listele(true), k => k is { Ad: "Fotoğraf", KlasorAdi: "Fotograflar", Aktif: true });

        YasKurali yas = Assert.IsType<YasKurali>(Kurallar.Listele(true).Single(k => k.Id == 2));
        Assert.Equal("30 günden eski kurulumlar", yas.Ad);
        Assert.Equal(30, yas.EnAzGun);
        Assert.Equal([".exe", ".msi"], yas.Uzantilar.Order());
    }

    [MySqlFact]
    public void Kural_KaydedilipAyniTurdeGeriOkunur()
    {
        int id = Kurallar.Ekle(new BoyutKurali("Büyük videolar", 9, KuralIslemi.Karantina, null, 5_000_000_000, [".mkv"]));

        BoyutKurali okunan = Assert.IsType<BoyutKurali>(Kurallar.Listele(true).Single(k => k.Id == id));
        Assert.Equal(5_000_000_000, okunan.EnAzBayt);
        Assert.Equal([".mkv"], okunan.Uzantilar);
    }

    [MySqlFact]
    public void PasifKuralVeKategori_YalnizAktifListesindeCikmaz()
    {
        int kategoriId = Kategoriler.Ekle(new Kategori("Arşiv", "Arsiv"));
        Kategori kategori = Kategoriler.Listele(true).Single(k => k.Id == kategoriId);
        kategori.PasifeAl();
        Kategoriler.Guncelle(kategori);

        var kural = new UzantiKurali("Arşivler", 8, KuralIslemi.Karantina, null, [".zip"]);
        Kurallar.Ekle(kural);
        kural.PasifeAl();
        Kurallar.Guncelle(kural);

        Assert.DoesNotContain(Kategoriler.Listele(true), k => k.Id == kategoriId);
        Assert.False(Kategoriler.Listele(false).Single(k => k.Id == kategoriId).Aktif);
        Assert.DoesNotContain(Kurallar.Listele(true), k => k.Id == kural.Id);
        Assert.Equal([".zip"], Kurallar.Listele(false).Single(k => k.Id == kural.Id).Uzantilar);
    }

    [MySqlFact]
    public void KuralDegisince_YeniSurumEklenirEskisiPasifOlur()
    {
        var eski = new UzantiKurali("Müzik", 7, KuralIslemi.Karantina, null, [".mp3"]);
        Kurallar.Ekle(eski);
        var yeni = new UzantiKurali("Müzik", 7, KuralIslemi.Karantina, null, [".mp3", ".flac"]);

        Kurallar.Degistir(eski, yeni);

        DuzenlemeKurali okunan = Assert.Single(Kurallar.Listele(true), k => k.Ad == "Müzik");
        Assert.Equal(yeni.Id, okunan.Id);
        Assert.Equal([".flac", ".mp3"], okunan.Uzantilar);
        Assert.False(Kurallar.Listele(false).Single(k => k.Id == eski.Id).Aktif);
    }

    [MySqlFact]
    public void Tarama_DosyaAdindakiTirnakVeEmojiyleSaklanir()
    {
        // Parametreli sorgu kullanılmasaydı bu ad SQL komutunu bozardı.
        const string ad = "Ali'nin \"tatili\"; DROP TABLE taramalar; 🏖.jpg";
        int id = Taramalar.Ekle(YeniTarama(ad));

        Tarama okunan = Taramalar.Getir(id)!;
        DosyaIslemi islem = Assert.Single(okunan.Islemler);
        Assert.Equal(@"C:\Ornek\" + ad, islem.Dosya.TamYol);
        Assert.Equal(Tarih, okunan.Tarih);
        Assert.Equal(Tarih.AddDays(-3), islem.Dosya.SonDegisiklik);
        Assert.Equal("Fotoğraflar", islem.KuralAdi);
    }

    [MySqlFact]
    public void UygulananTarama_ProgramYenidenAcilincaGeriAlinabilir()
    {
        var disk = new SahteDosyaSistemi();
        disk.DosyaEkle("a.jpg");
        var tarama = new Tarama(SahteDosyaSistemi.Klasor, Tarih);
        tarama.IslemEkle(new DosyaIslemi(disk.BilgiAl(@"C:\Ornek\a.jpg")!, 3, "Fotoğraflar", KuralIslemi.Tasi,
            @"C:\Ornek\Fotograflar\a.jpg"));
        var ilkAcilis = new DuzenlemeServisi(disk, Taramalar);
        ilkAcilis.Onayla(tarama);
        ilkAcilis.Uygula(tarama);

        // Yeni nesneler: programın kapatılıp yeniden açılmasına karşılık gelir.
        var ikinciAcilis = new DuzenlemeServisi(disk, Taramalar);
        Tarama son = ikinciAcilis.SonGeriAlinabilir()!;
        Assert.Equal(tarama.Id, son.Id);
        ikinciAcilis.GeriAl(son);

        Assert.True(disk.Dosyalar.ContainsKey(@"C:\Ornek\a.jpg"));
        Tarama okunan = Taramalar.Getir(tarama.Id)!;
        Assert.Equal(TaramaDurumu.GeriAlindi, okunan.Durum);
        Assert.Equal(IslemDurumu.GeriAlindi, okunan.Islemler[0].Durum);
        Assert.Throws<IsKuraliException>(() => ikinciAcilis.GeriAl(okunan));
    }

    [MySqlFact]
    public void HataliDosyaVarsa_TaramaninTamamiKaydedilmez()
    {
        int oncekiSayi = Taramalar.Listele().Count;
        Tarama tarama = YeniTarama("a.jpg");
        tarama.IslemEkle(new DosyaIslemi(new DosyaBilgisi(@"C:\Ornek\b.jpg", 1, Tarih, false),
            99999, "Olmayan kural", KuralIslemi.Tasi, @"C:\Ornek\Fotograflar\b.jpg"));

        Assert.Throws<VeriErisimException>(() => Taramalar.Ekle(tarama));
        Assert.Equal(oncekiSayi, Taramalar.Listele().Count);
    }

    [Fact]
    public void SunucuyaUlasilamazsa_AnlasilirHataVerir()
    {
        var depo = new MySqlKategoriDeposu("Server=127.0.0.1;Port=1;Database=x;User ID=x;Password=x;Connection Timeout=2");
        Assert.Throws<VeriErisimException>(() => depo.Listele(true));
    }
}
