using MasaustuTemizleyici.Entities;
using MasaustuTemizleyici.Entities.Arayuzler;

namespace MasaustuTemizleyici.BLL;

public record KarantinaKaydi(Tarama Tarama, DosyaIslemi Islem);

/// <summary>Karantinadaki dosyaları listeler ve Geri Dönüşüm Kutusu'na gönderir.</summary>
public class KarantinaServisi(IDosyaSistemi dosyaSistemi, ITaramaDeposu taramaDeposu)
{
    /// <summary>Karantina klasöründe hâlâ duran dosyaları döndürür.</summary>
    public IReadOnlyList<KarantinaKaydi> Listele() =>
        taramaDeposu.Listele()
            .SelectMany(t => t.Islemler.Select(i => new KarantinaKaydi(t, i)))
            .Where(k => k.Islem.Karantinada && dosyaSistemi.BilgiAl(k.Islem.HedefYol) is not null)
            .ToList();

    /// <summary>Dosyaları kalıcı olarak yok etmez. Gönderilemeyenlerin nedenlerini döndürür.</summary>
    public IReadOnlyList<string> CopeGonder(IReadOnlyCollection<DosyaIslemi> islemler)
    {
        if (islemler.Count == 0)
            throw new IsKuraliException("En az bir dosya seçin.");
        if (islemler.FirstOrDefault(i => !i.Karantinada) is DosyaIslemi uygunsuz)
            throw new IsKuraliException($"{uygunsuz.Dosya.Ad} karantinada değil, gönderilemez.");

        var sorunlar = new List<string>();
        foreach (DosyaIslemi islem in islemler)
        {
            try
            {
                dosyaSistemi.CopKutusunaGonder(islem.HedefYol);
            }
            catch (Exception hata) when (hata is IOException or UnauthorizedAccessException or OperationCanceledException)
            {
                sorunlar.Add($"{islem.Dosya.Ad}: {hata.Message}");
                continue;
            }
            islem.CopeGonderildiOlarakIsaretle();
            taramaDeposu.IslemGuncelle(islem);
        }
        return sorunlar;
    }
}
