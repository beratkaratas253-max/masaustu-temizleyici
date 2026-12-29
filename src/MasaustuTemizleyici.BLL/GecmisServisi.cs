using MasaustuTemizleyici.Entities;
using MasaustuTemizleyici.Entities.Arayuzler;

namespace MasaustuTemizleyici.BLL;

/// <summary>Boş bırakılan alanlar filtrelenmez. Tarihlerin ikisi de aralığa dahildir.</summary>
public record GecmisFiltresi(DateTime? Ilk = null, DateTime? Son = null, TaramaDurumu? Durum = null, string Uzanti = "");

public class GecmisServisi(ITaramaDeposu taramaDeposu)
{
    /// <summary>Filtreye uyan taramaları yeniden eskiye sıralar.</summary>
    public IReadOnlyList<Tarama> Listele(GecmisFiltresi filtre)
    {
        if (filtre.Ilk?.Date > filtre.Son?.Date)
            throw new IsKuraliException("Başlangıç tarihi bitiş tarihinden sonra olamaz.");

        string uzanti = filtre.Uzanti.Trim().TrimStart('.').ToLowerInvariant();
        return taramaDeposu.Listele()
            .Where(t => filtre.Ilk is null || t.Tarih.Date >= filtre.Ilk.Value.Date)
            .Where(t => filtre.Son is null || t.Tarih.Date <= filtre.Son.Value.Date)
            .Where(t => filtre.Durum is null || t.Durum == filtre.Durum)
            .Where(t => uzanti.Length == 0 || t.Islemler.Any(i => i.Dosya.Uzanti == "." + uzanti))
            .OrderByDescending(t => t.Tarih).ThenByDescending(t => t.Id)
            .ToList();
    }
}
