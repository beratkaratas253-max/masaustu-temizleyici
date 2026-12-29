using MasaustuTemizleyici.BLL;

namespace MasaustuTemizleyici.Tests;

public class KlasorGuvenligiTests
{
    private readonly KlasorGuvenligi _guvenlik = new(
        icindekilerleYasak: [@"C:\Windows", @"C:\Users\Ali\AppData"],
        kendisiYasak: [@"C:\Users\Ali"]);

    [Theory]
    [InlineData(@"C:\")]
    [InlineData(@"C:\Windows")]
    [InlineData(@"c:\windows\System32\")]
    [InlineData(@"C:\Ornek\..\Windows")]
    [InlineData(@"C:\Users\Ali")]
    [InlineData(@"C:\Users\Ali\AppData\Local")]
    [InlineData("Masaustu")]
    [InlineData("  ")]
    public void YasakKlasor_Reddedilir(string yol)
    {
        Assert.Throws<IsKuraliException>(() => _guvenlik.Denetle(yol));
    }

    [Theory]
    [InlineData(@"C:\Users\Ali\Desktop")]
    [InlineData(@"C:\WindowsYedek")]
    [InlineData(@"C:\Ornek\Masaustu\")]
    public void NormalKlasor_KabulEdilir(string yol)
    {
        Assert.Equal(Path.TrimEndingDirectorySeparator(yol), _guvenlik.Denetle(yol));
    }
}
