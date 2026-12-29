using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.Tests;

public class DuzenlemeKuraliTests
{
    private const long Megabayt = 1024 * 1024;
    private static readonly DateTime Simdi = new(2026, 12, 30, 12, 0, 0);

    private static DosyaBilgisi Dosya(string ad, long boyut = 10, int gunOnce = 0) =>
        new(@"C:\Ornek\" + ad, boyut, Simdi.AddDays(-gunOnce), false);

    [Theory]
    [InlineData("tatil.jpg", true)]
    [InlineData("TATIL.JPG", true)]
    [InlineData("video.mp4", false)]
    [InlineData("jpg", false)]
    public void UzantiKurali_YalnizcaKendiUzantilariylaEslesir(string ad, bool beklenen)
    {
        // Uzantı noktasız ve büyük harfle yazılsa da kabul edilir.
        var kural = new UzantiKurali("Fotoğraf", 1, KuralIslemi.Tasi, 1, ["JPG", ".png"]);
        Assert.Equal(beklenen, kural.Eslesir(Dosya(ad), Simdi));
    }

    [Theory]
    [InlineData(99, false)]
    [InlineData(100, true)]
    public void BoyutKurali_SinirDegeriDahildir(int megabayt, bool beklenen)
    {
        var kural = new BoyutKurali("Büyük dosyalar", 1, KuralIslemi.Karantina, null, 100 * Megabayt, []);
        Assert.Equal(beklenen, kural.Eslesir(Dosya("film.mkv", megabayt * Megabayt), Simdi));
    }

    [Theory]
    [InlineData("kurulum.exe", 30, true)]
    [InlineData("kurulum.exe", 29, false)]
    [InlineData("odev.docx", 300, false)]
    public void YasKurali_GunVeUzantiBirlikteAranir(string ad, int gunOnce, bool beklenen)
    {
        var kural = new YasKurali("Eski kurulumlar", 1, KuralIslemi.Karantina, null, 30, [".exe", ".msi"]);
        Assert.Equal(beklenen, kural.Eslesir(Dosya(ad, gunOnce: gunOnce), Simdi));
    }

    [Fact]
    public void FarkliKurallar_AyniCagriylaCalisir()
    {
        DuzenlemeKurali[] kurallar =
        [
            new UzantiKurali("Fotoğraf", 1, KuralIslemi.Tasi, 1, [".jpg"]),
            new BoyutKurali("Büyük", 2, KuralIslemi.Karantina, null, Megabayt, []),
            new YasKurali("Eski", 3, KuralIslemi.Karantina, null, 30, [])
        ];
        DosyaBilgisi eskiKucukResim = Dosya("a.jpg", boyut: 5, gunOnce: 40);

        Assert.Equal([true, false, true], kurallar.Select(k => k.Eslesir(eskiKucukResim, Simdi)));
    }

    [Fact]
    public void GecersizKurallar_Olusturulamaz()
    {
        Assert.Throws<ArgumentException>(() => new UzantiKurali(" ", 1, KuralIslemi.Tasi, 1, [".jpg"]));
        Assert.Throws<ArgumentException>(() => new UzantiKurali("Boş", 1, KuralIslemi.Tasi, 1, []));
        Assert.Throws<ArgumentException>(() => new UzantiKurali("Hatalı", 1, KuralIslemi.Tasi, 1, ["j/pg"]));
        Assert.Throws<ArgumentException>(() => new UzantiKurali("Hedefsiz", 1, KuralIslemi.Tasi, null, [".jpg"]));
        Assert.Throws<ArgumentException>(() => new BoyutKurali("Sıfır", 1, KuralIslemi.Karantina, null, 0, []));
        Assert.Throws<ArgumentException>(() => new YasKurali("Sıfır", 1, KuralIslemi.Karantina, null, 0, []));
        Assert.Throws<ArgumentException>(() => new YasKurali("Öncelik", 0, KuralIslemi.Karantina, null, 30, []));
    }
}
