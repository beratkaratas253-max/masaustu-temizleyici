using MasaustuTemizleyici.Entities;
using MasaustuTemizleyici.Entities.Arayuzler;

namespace MasaustuTemizleyici.BLL;

/// <summary>Klasörü okur ve her dosya için ne yapılacağını planlar. Hiçbir dosyayı değiştirmez.</summary>
public class TaramaServisi(
    IDosyaSistemi dosyaSistemi,
    IKuralDeposu kuralDeposu,
    IKategoriDeposu kategoriDeposu,
    KlasorGuvenligi klasorGuvenligi,
    Func<DateTime> saat)
{
    private static readonly string[] KisayolUzantilari = [".lnk", ".url"];

    public Tarama Tara(string klasor)
    {
        string yol = klasorGuvenligi.Denetle(klasor);
        if (!dosyaSistemi.KlasorVarMi(yol))
            throw new IsKuraliException($"Klasör bulunamadı: {yol}");

        DateTime simdi = saat();
        List<DuzenlemeKurali> kurallar = kuralDeposu.Listele(yalnizAktif: true)
            .OrderBy(k => k.Oncelik).ThenBy(k => k.Id).ToList();
        Dictionary<int, Kategori> kategoriler = kategoriDeposu.Listele(yalnizAktif: true).ToDictionary(k => k.Id);

        var tarama = new Tarama(yol, simdi);
        foreach (DosyaBilgisi dosya in dosyaSistemi.DosyalariListele(yol).Where(Duzenlenebilir))
        {
            // Çok biçimlilik: kuralın türünü bilmeden aynı çağrı yapılır.
            DuzenlemeKurali? kural = kurallar.FirstOrDefault(k => k.Eslesir(dosya, simdi));
            if (kural is null || HedefKlasor(kural, kategoriler) is not string hedefKlasor)
                continue;

            string hedefYol = Path.Combine(yol, hedefKlasor, dosya.Ad);
            tarama.IslemEkle(new DosyaIslemi(dosya, kural.Id, kural.Ad, kural.Islem, hedefYol));
        }
        return tarama;
    }

    /// <summary>K8: Gizli dosyalar, sistem dosyaları ve kısayollar listelenmez.</summary>
    private static bool Duzenlenebilir(DosyaBilgisi dosya) =>
        !dosya.GizliVeyaSistem && !KisayolUzantilari.Contains(dosya.Uzanti);

    private static string? HedefKlasor(DuzenlemeKurali kural, Dictionary<int, Kategori> kategoriler)
    {
        if (kural.Islem == KuralIslemi.Karantina)
            return Kategori.KarantinaKlasoru;
        return kural.KategoriId is int id && kategoriler.TryGetValue(id, out Kategori? kategori)
            ? kategori.KlasorAdi
            : null;
    }
}
