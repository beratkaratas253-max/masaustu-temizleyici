using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.Tests;

public class TaramaTests
{
    private static readonly DateTime Tarih = new(2026, 12, 30);

    private static DosyaIslemi Islem(string yol) =>
        new(new DosyaBilgisi(yol, 10, Tarih, false), 1, "Fotoğraf", KuralIslemi.Tasi, @"C:\Ornek\Fotograflar\foto.jpg");

    [Fact]
    public void YeniTarama_OnizlemeDurumundadir()
    {
        Assert.Equal(TaramaDurumu.Onizleme, new Tarama(@"C:\Ornek", Tarih).Durum);
    }

    [Fact]
    public void BosKlasorYolu_Reddedilir()
    {
        Assert.Throws<ArgumentException>(() => new Tarama("  ", Tarih));
    }

    [Fact]
    public void AyniDosya_IkinciKezEklenemez()
    {
        var tarama = new Tarama(@"C:\Ornek", Tarih);
        tarama.IslemEkle(Islem(@"C:\Ornek\foto.jpg"));

        // Windows'ta dosya yolları büyük/küçük harfe duyarlı değildir.
        Assert.Throws<InvalidOperationException>(() => tarama.IslemEkle(Islem(@"C:\ORNEK\FOTO.JPG")));
        Assert.Single(tarama.Islemler);
    }

    [Fact]
    public void YeniIslem_BekliyorDurumundadir()
    {
        Assert.Equal(IslemDurumu.Bekliyor, Islem(@"C:\Ornek\foto.jpg").Durum);
    }
}
