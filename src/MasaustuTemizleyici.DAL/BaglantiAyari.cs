using System.Text.Json;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.DAL;

/// <summary>Bağlantı bilgisini, depoya girmeyen yerel ayar dosyasından okur.</summary>
public static class BaglantiAyari
{
    public const string DosyaAdi = "appsettings.Local.json";

    public static string Oku(string dosyaYolu, string ad = "Varsayilan")
    {
        if (!File.Exists(dosyaYolu))
            throw new VeriErisimException(
                $"{DosyaAdi} bulunamadı. appsettings.example.json dosyasını bu adla kopyalayıp bağlantı bilgilerini doldurun.");
        try
        {
            using JsonDocument ayarlar = JsonDocument.Parse(File.ReadAllText(dosyaYolu));
            string? baglanti = ayarlar.RootElement.GetProperty("ConnectionStrings").GetProperty(ad).GetString();
            if (!string.IsNullOrWhiteSpace(baglanti))
                return baglanti;
        }
        catch (Exception hata) when (hata is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new VeriErisimException($"{DosyaAdi} okunamadı. Dosyanın biçimini örnekle karşılaştırın.", hata);
        }
        throw new VeriErisimException($"{DosyaAdi} içindeki '{ad}' bağlantısı boş.");
    }
}
