using MasaustuTemizleyici.Entities;
using MasaustuTemizleyici.Entities.Arayuzler;

namespace MasaustuTemizleyici.BLL;

public class KuralServisi(IKuralDeposu kuralDeposu, IKategoriDeposu kategoriDeposu)
{
    /// <summary>Kural adında veya uzantılarında arar.</summary>
    public IReadOnlyList<DuzenlemeKurali> Listele(string arama, bool pasiflerDahil) =>
        kuralDeposu.Listele(yalnizAktif: !pasiflerDahil)
            .Where(k => string.IsNullOrWhiteSpace(arama) || Yardimcilar.Icerir(k.Ad, arama.Trim())
                || k.Uzantilar.Any(u => u.Contains(arama.Trim(), StringComparison.OrdinalIgnoreCase)))
            .ToList();

    public DuzenlemeKurali Ekle(KuralGirdisi girdi)
    {
        DuzenlemeKurali kural = Yardimcilar.KuralaUyarak(girdi.KuralOlustur);
        Denetle(kural, haricId: null);
        kuralDeposu.Ekle(kural);
        return kural;
    }

    /// <summary>
    /// Kuralın yeni sürümünü ekler, eskisini pasife alır. Böylece geçmişteki işlemler
    /// hangi kuralla yapıldıysa o hâliyle görünmeye devam eder.
    /// </summary>
    public DuzenlemeKurali Degistir(DuzenlemeKurali eski, KuralGirdisi girdi)
    {
        if (!eski.Aktif)
            throw new IsKuraliException("Pasif kural değiştirilemez. Önce aktif edin.");

        DuzenlemeKurali yeni = Yardimcilar.KuralaUyarak(girdi.KuralOlustur);
        Denetle(yeni, haricId: eski.Id);
        kuralDeposu.Degistir(eski, yeni);
        eski.PasifeAl();
        return yeni;
    }

    public void PasifeAl(DuzenlemeKurali kural)
    {
        kural.PasifeAl();
        kuralDeposu.Guncelle(kural);
    }

    public void AktifEt(DuzenlemeKurali kural)
    {
        Denetle(kural, haricId: kural.Id);
        kural.AktifEt();
        kuralDeposu.Guncelle(kural);
    }

    private void Denetle(DuzenlemeKurali aday, int? haricId)
    {
        if (aday.KategoriId is int kategoriId
            && kategoriDeposu.Listele(yalnizAktif: true).All(k => k.Id != kategoriId))
            throw new IsKuraliException("Seçilen kategori pasif veya bulunamadı.");

        foreach (DuzenlemeKurali diger in kuralDeposu.Listele(yalnizAktif: true).Where(k => k.Id != haricId))
        {
            if (Yardimcilar.AyniMetin(diger.Ad, aday.Ad))
                throw new IsKuraliException($"'{diger.Ad}' adlı etkin bir kural zaten var.");

            // K5: Bir uzantı aynı anda yalnızca bir etkin uzantı kuralında bulunur.
            if (aday is UzantiKurali && diger is UzantiKurali
                && aday.Uzantilar.Intersect(diger.Uzantilar).FirstOrDefault() is string ortak)
                throw new IsKuraliException($"{ortak} uzantısı '{diger.Ad}' kuralında zaten kullanılıyor.");
        }
    }
}
