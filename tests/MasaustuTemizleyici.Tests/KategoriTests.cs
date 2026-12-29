using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.Tests;

public class KategoriTests
{
    [Fact]
    public void Kategori_BosAd_Reddedilir()
    {
        Assert.Throws<ArgumentException>(() => new Kategori("  ", "Fotograflar"));
    }

    [Fact]
    public void Kategori_YeniKayit_Aktiftir()
    {
        Assert.True(new Kategori("Fotoğraf", "Fotograflar").Aktif);
    }

    [Theory]
    [InlineData(@"..\..\Windows")]
    [InlineData("..")]
    [InlineData(@"C:\Baska")]
    [InlineData("_Karantina")]
    public void Kategori_KlasorDisinaCikanVeyaAyrilmisAd_Reddedilir(string klasorAdi)
    {
        Assert.Throws<ArgumentException>(() => new Kategori("Deneme", klasorAdi));
    }
}
