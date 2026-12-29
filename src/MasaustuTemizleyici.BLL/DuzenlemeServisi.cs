using MasaustuTemizleyici.Entities;
using MasaustuTemizleyici.Entities.Arayuzler;

namespace MasaustuTemizleyici.BLL;

/// <summary>Onaylanan taramayı uygular ve geri alır. Her dosyanın sonucunu ayrı ayrı kaydeder.</summary>
public class DuzenlemeServisi(IDosyaSistemi dosyaSistemi, ITaramaDeposu taramaDeposu)
{
    /// <summary>Kullanıcının onayını kaydeder. Bu adımda hiçbir dosya taşınmaz.</summary>
    public void Onayla(Tarama tarama)
    {
        KuralaUyarak(tarama.Onayla);
        taramaDeposu.Ekle(tarama);
    }

    /// <summary>K2: Yalnızca onaylanmış tarama uygulanır.</summary>
    public void Uygula(Tarama tarama)
    {
        if (tarama.Durum != TaramaDurumu.Onaylandi)
            throw new IsKuraliException("Dosyaları taşımadan önce listeyi onaylamanız gerekir.");

        foreach (DosyaIslemi islem in tarama.Islemler.Where(i => i.Durum == IslemDurumu.Bekliyor))
            DosyayiTasi(islem);

        tarama.Tamamla();
        taramaDeposu.Guncelle(tarama);
    }

    /// <summary>
    /// Taşınan dosyaları eski yerine koyar. Dönemeyen dosya kalırsa tarama geri alınmış sayılmaz,
    /// sorun giderilince yeniden denenebilir.
    /// </summary>
    public void GeriAl(Tarama tarama)
    {
        if (!tarama.GeriAlinabilir)
            throw new IsKuraliException("Bu işlem geri alınamaz veya zaten geri alındı.");

        foreach (DosyaIslemi islem in tarama.Islemler.Where(i => i.Durum == IslemDurumu.Basarili))
            DosyayiGeriGetir(islem);

        if (tarama.Islemler.Any(i => i.Durum == IslemDurumu.Basarili))
            return;

        tarama.GeriAl();
        taramaDeposu.Guncelle(tarama);
    }

    /// <summary>Geri alınabilecek en son taramayı döndürür, yoksa null.</summary>
    public Tarama? SonGeriAlinabilir() =>
        taramaDeposu.Listele().Where(t => t.GeriAlinabilir).MaxBy(t => t.Id);

    private void DosyayiTasi(DosyaIslemi islem)
    {
        string kaynak = islem.Dosya.TamYol;
        string hedef;
        try
        {
            // K7: Önizlemeden sonra silinen veya değişen dosyaya dokunulmaz.
            DosyaBilgisi? guncel = dosyaSistemi.BilgiAl(kaynak);
            if (guncel is null)
            {
                Basarisiz(islem, "Dosya artık yerinde yok.");
                return;
            }
            if (guncel.BoyutBayt != islem.Dosya.BoyutBayt || guncel.SonDegisiklik != islem.Dosya.SonDegisiklik)
            {
                Basarisiz(islem, "Dosya önizlemeden sonra değişti.");
                return;
            }

            dosyaSistemi.KlasorOlustur(Path.GetDirectoryName(islem.HedefYol)!);
            hedef = BosYolBul(islem.HedefYol);
            dosyaSistemi.Tasi(kaynak, hedef);
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            Basarisiz(islem, "Dosya taşınamadı: " + hata.Message);
            return;
        }

        try
        {
            islem.BasariliOl(hedef);
            taramaDeposu.IslemGuncelle(islem);
        }
        catch (Exception hata)
        {
            // Kaydı olmayan bir taşıma geri alınamayacağı için dosya eski yerine konur.
            dosyaSistemi.Tasi(hedef, kaynak);
            throw new IsKuraliException(
                $"{islem.Dosya.Ad} için sonuç kaydedilemedi. Dosya eski yerine konuldu ve işlem durduruldu.", hata);
        }
    }

    private void DosyayiGeriGetir(DosyaIslemi islem)
    {
        string? eskiYer = null;
        try
        {
            if (dosyaSistemi.BilgiAl(islem.HedefYol) is null)
            {
                islem.GeriAlinamadi("Dosya taşındığı klasörde bulunamadı.");
            }
            else
            {
                dosyaSistemi.KlasorOlustur(Path.GetDirectoryName(islem.Dosya.TamYol)!);
                string bosYol = BosYolBul(islem.Dosya.TamYol);
                dosyaSistemi.Tasi(islem.HedefYol, bosYol);
                eskiYer = bosYol;
                islem.GeriAlindiOlarakIsaretle();
            }
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            islem.GeriAlinamadi("Geri taşınamadı: " + hata.Message);
        }

        try
        {
            taramaDeposu.IslemGuncelle(islem);
        }
        catch (Exception hata)
        {
            // Kayıtla disk aynı kalsın: geri alma kaydedilemediyse dosya hedefine döndürülür.
            if (eskiYer is not null)
                dosyaSistemi.Tasi(eskiYer, islem.HedefYol);
            throw new IsKuraliException(
                $"{islem.Dosya.Ad} için sonuç kaydedilemedi, geri alma durduruldu. Daha sonra yeniden deneyin.", hata);
        }
    }

    private void Basarisiz(DosyaIslemi islem, string neden)
    {
        islem.BasarisizOl(neden);
        taramaDeposu.IslemGuncelle(islem);
    }

    /// <summary>K4: Aynı adlı dosya varsa "foto (1).jpg", "foto (2).jpg" gibi ilk boş adı bulur.</summary>
    private string BosYolBul(string yol)
    {
        string klasor = Path.GetDirectoryName(yol)!;
        string ad = Path.GetFileNameWithoutExtension(yol);
        string uzanti = Path.GetExtension(yol);

        string aday = yol;
        for (int sira = 1; dosyaSistemi.BilgiAl(aday) is not null; sira++)
            aday = Path.Combine(klasor, $"{ad} ({sira}){uzanti}");
        return aday;
    }

    private static void KuralaUyarak(Action islem)
    {
        try { islem(); }
        catch (InvalidOperationException hata) { throw new IsKuraliException(hata.Message, hata); }
    }
}
