namespace MasaustuTemizleyici.BLL;

/// <summary>K1: Windows'a ve programlara ait klasörlerin düzenlenmesini engeller.</summary>
public class KlasorGuvenligi
{
    private readonly List<string> _icindekilerleYasak;
    private readonly List<string> _kendisiYasak;

    /// <param name="icindekilerleYasak">Alt klasörleri de yasak olan klasörler.</param>
    /// <param name="kendisiYasak">Yalnızca kendisi yasak olan klasörler.</param>
    public KlasorGuvenligi(IEnumerable<string> icindekilerleYasak, IEnumerable<string> kendisiYasak)
    {
        _icindekilerleYasak = Hazirla(icindekilerleYasak);
        _kendisiYasak = Hazirla(kendisiYasak);
    }

    /// <summary>Bu bilgisayardaki sistem klasörleriyle hazırlanmış nesneyi döndürür.</summary>
    public static KlasorGuvenligi BuBilgisayarIcin()
    {
        string kullanici = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        return new KlasorGuvenligi(
            [
                Environment.GetFolderPath(Environment.SpecialFolder.Windows),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                Path.Combine(kullanici, "AppData")
            ],
            [kullanici]);
    }

    /// <summary>Klasör uygunsa düzenlenmiş tam yolunu döndürür, değilse <see cref="IsKuraliException"/> fırlatır.</summary>
    public string Denetle(string klasor)
    {
        if (string.IsNullOrWhiteSpace(klasor))
            throw new IsKuraliException("Önce bir klasör seçin.");
        if (!Path.IsPathFullyQualified(klasor.Trim()))
            throw new IsKuraliException("Klasörün tam yolunu yazın, örneğin C:\\Ornek\\Masaustu.");

        string tamYol = Duzelt(klasor.Trim());

        if (Path.GetPathRoot(tamYol) == tamYol)
            throw new IsKuraliException("Sürücünün tamamı düzenlenemez. İçinden bir klasör seçin.");

        bool yasak = _kendisiYasak.Any(y => Ayni(y, tamYol))
            || _icindekilerleYasak.Any(y => Ayni(y, tamYol)
                || tamYol.StartsWith(y + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase));
        if (yasak)
            throw new IsKuraliException("Bu klasör Windows veya programlar için gereklidir, düzenlenemez.");

        return tamYol;
    }

    private static List<string> Hazirla(IEnumerable<string> yollar) =>
        yollar.Where(y => !string.IsNullOrWhiteSpace(y)).Select(Duzelt).ToList();

    private static string Duzelt(string yol) => Path.TrimEndingDirectorySeparator(Path.GetFullPath(yol));

    private static bool Ayni(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);
}
