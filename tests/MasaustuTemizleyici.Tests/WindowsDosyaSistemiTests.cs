using MasaustuTemizleyici.DAL;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.Tests;

/// <summary>Gerçek diskte, geçici bir klasörde çalışır.</summary>
public class WindowsDosyaSistemiTests
{
    private readonly WindowsDosyaSistemi _disk = new();
    private readonly string _klasor = Directory.CreateTempSubdirectory("temizleyici-").FullName;

    private string Dosya(string ad, string icerik = "x")
    {
        string yol = Path.Combine(_klasor, ad);
        File.WriteAllText(yol, icerik);
        return yol;
    }

    [Fact]
    public void Tasi_HedefteDosyaVarsaUzerineYazmaz()
    {
        string kaynak = Dosya("a.txt", "yeni");
        string hedef = Dosya("b.txt", "eski");

        Assert.Throws<IOException>(() => _disk.Tasi(kaynak, hedef));
        Assert.Equal("eski", File.ReadAllText(hedef));
        Assert.True(File.Exists(kaynak));
    }

    [Fact]
    public void Listele_AltKlasoreGirmez_GizliDosyayiIsaretler()
    {
        File.SetAttributes(Dosya("gizli.txt"), FileAttributes.Hidden);
        Directory.CreateDirectory(Path.Combine(_klasor, "alt"));
        Dosya(@"alt\ic.txt");

        DosyaBilgisi dosya = Assert.Single(_disk.DosyalariListele(_klasor));
        Assert.True(dosya.GizliVeyaSistem);
    }

    [Fact]
    public void OlmayanDosya_CopeGonderilemezHataVerir()
    {
        Assert.Throws<IOException>(() => _disk.CopKutusunaGonder(Path.Combine(_klasor, "yok.txt")));
    }
}
