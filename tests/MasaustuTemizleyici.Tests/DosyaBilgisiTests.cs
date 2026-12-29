using System.Globalization;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.Tests;

public class DosyaBilgisiTests
{
    private static DosyaBilgisi Dosya(string yol) => new(yol, 1024, new DateTime(2026, 12, 1), false);

    [Fact]
    public void Uzanti_TurkceKulturde_KucukHarfeDogruCevrilir()
    {
        CultureInfo onceki = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            // Türkçe kültürde "I" harfi "ı" olur; uzantı buna rağmen ".gif" çıkmalıdır.
            Assert.Equal(".gif", Dosya(@"C:\Ornek\RESIM.GIF").Uzanti);
        }
        finally
        {
            CultureInfo.CurrentCulture = onceki;
        }
    }

    [Fact]
    public void Uzanti_Yoksa_BosDoner()
    {
        Assert.Equal("", Dosya(@"C:\Ornek\README").Uzanti);
    }
}
