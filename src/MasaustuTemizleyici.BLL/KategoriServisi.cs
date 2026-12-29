using MasaustuTemizleyici.Entities;
using MasaustuTemizleyici.Entities.Arayuzler;

namespace MasaustuTemizleyici.BLL;

public class KategoriServisi(IKategoriDeposu kategoriDeposu, IKuralDeposu kuralDeposu)
{
    public IReadOnlyList<Kategori> Listele(string arama, bool pasiflerDahil) =>
        kategoriDeposu.Listele(yalnizAktif: !pasiflerDahil)
            .Where(k => string.IsNullOrWhiteSpace(arama)
                || Yardimcilar.Icerir(k.Ad, arama.Trim()) || Yardimcilar.Icerir(k.KlasorAdi, arama.Trim()))
            .ToList();

    public Kategori Ekle(string ad, string klasorAdi)
    {
        Kategori kategori = Yardimcilar.KuralaUyarak(() => new Kategori(ad, klasorAdi));
        TekrariEngelle(kategori);
        kategoriDeposu.Ekle(kategori);
        return kategori;
    }

    public void Guncelle(Kategori kategori, string ad, string klasorAdi)
    {
        // Önce ayrı bir nesnede denenir; geçersiz giriş mevcut kategoriyi değiştirmez.
        Kategori aday = Yardimcilar.KuralaUyarak(() => new Kategori(ad, klasorAdi));
        aday.Id = kategori.Id;
        TekrariEngelle(aday);

        kategori.Degistir(ad, klasorAdi);
        kategoriDeposu.Guncelle(kategori);
    }

    /// <summary>K6: Etkin kuralı olan kategori pasife alınamaz.</summary>
    public void PasifeAl(Kategori kategori)
    {
        DuzenlemeKurali? kullanan = kuralDeposu.Listele(yalnizAktif: true).FirstOrDefault(k => k.KategoriId == kategori.Id);
        if (kullanan is not null)
            throw new IsKuraliException(
                $"'{kategori.Ad}' kategorisini '{kullanan.Ad}' kuralı kullanıyor. Önce o kuralı pasife alın veya değiştirin.");

        kategori.PasifeAl();
        kategoriDeposu.Guncelle(kategori);
    }

    public void AktifEt(Kategori kategori)
    {
        kategori.AktifEt();
        kategoriDeposu.Guncelle(kategori);
    }

    private void TekrariEngelle(Kategori aday)
    {
        foreach (Kategori k in kategoriDeposu.Listele(yalnizAktif: false).Where(k => k.Id != aday.Id))
        {
            string pasif = k.Aktif ? "" : " (pasif)";
            if (Yardimcilar.AyniMetin(k.Ad, aday.Ad))
                throw new IsKuraliException($"'{k.Ad}' adlı bir kategori zaten var{pasif}.");
            if (Yardimcilar.AyniMetin(k.KlasorAdi, aday.KlasorAdi))
                throw new IsKuraliException($"'{k.KlasorAdi}' klasörünü '{k.Ad}' kategorisi kullanıyor{pasif}.");
        }
    }
}
