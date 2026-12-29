using MasaustuTemizleyici.DAL;
using MasaustuTemizleyici.Entities;
using MySqlConnector;

namespace MasaustuTemizleyici.Tests;

/// <summary>Yerel ayar dosyasında "Test" bağlantısı yoksa testi atlar; proje MySQL olmadan da test edilebilir.</summary>
public sealed class MySqlFactAttribute : FactAttribute
{
    public MySqlFactAttribute()
    {
        if (MySqlTestOrtami.BaglantiMetni is null)
            Skip = "appsettings.Local.json içinde Test bağlantısı yok.";
    }
}

/// <summary>Test veritabanını gerçek kurulum betikleriyle her seferinde baştan kurar.</summary>
public class MySqlTestOrtami
{
    private static readonly string? DepoKlasoru = DepoKlasorunuBul();
    public static readonly string? BaglantiMetni = BaglantiyiOku();

    public MySqlTestOrtami()
    {
        if (BaglantiMetni is null) return;

        // Yanlışlıkla gerçek veriler silinmesin diye yalnızca _test ile biten veritabanı kabul edilir.
        string ad = new MySqlConnectionStringBuilder(BaglantiMetni).Database;
        if (!ad.EndsWith("_test"))
            throw new InvalidOperationException($"'{ad}' bir test veritabanı değil.");

        Calistir("DROP TABLE IF EXISTS dosya_islemleri, taramalar, kural_uzantilari, kurallar, kategoriler");
        Calistir(File.ReadAllText(Path.Combine(DepoKlasoru!, "database", "01_tablolar.sql")));
        Calistir(File.ReadAllText(Path.Combine(DepoKlasoru!, "database", "02_ornek_veri.sql")));
    }

    private static void Calistir(string sql)
    {
        using var baglanti = new MySqlConnection(BaglantiMetni);
        baglanti.Open();
        using var komut = new MySqlCommand(sql, baglanti);
        komut.ExecuteNonQuery();
    }

    private static string? DepoKlasorunuBul()
    {
        DirectoryInfo? klasor = new(AppContext.BaseDirectory);
        while (klasor is not null && !File.Exists(Path.Combine(klasor.FullName, "MasaustuTemizleyici.sln")))
            klasor = klasor.Parent;
        return klasor?.FullName;
    }

    private static string? BaglantiyiOku()
    {
        if (DepoKlasoru is null) return null;
        string dosya = Path.Combine(DepoKlasoru, "src", "MasaustuTemizleyici.UI", BaglantiAyari.DosyaAdi);
        try
        {
            return BaglantiAyari.Oku(dosya, "Test");
        }
        catch (VeriErisimException)
        {
            return null; // Dosya veya Test bağlantısı yok, MySQL testleri atlanır.
        }
    }
}
