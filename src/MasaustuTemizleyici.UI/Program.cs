using MasaustuTemizleyici.BLL;
using MasaustuTemizleyici.DAL;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.UI;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Nesneler yalnızca burada birbirine bağlanır. MySQL depoları hazır olunca bellek depolarının yerini alacak.
        var kategoriler = new BellekKategoriDeposu();
        var kurallar = new BellekKuralDeposu();
        OrnekVeriEkle(kategoriler, kurallar);

        var dosyaSistemi = new WindowsDosyaSistemi();
        var taramaServisi = new TaramaServisi(dosyaSistemi, kurallar, kategoriler,
            KlasorGuvenligi.BuBilgisayarIcin(), () => DateTime.Now);

        var duzenlemeServisi = new DuzenlemeServisi(dosyaSistemi, new BellekTaramaDeposu());

        Application.Run(new AnaForm(taramaServisi, duzenlemeServisi));
    }

    private static void OrnekVeriEkle(BellekKategoriDeposu kategoriler, BellekKuralDeposu kurallar)
    {
        int fotograf = kategoriler.Ekle(new Kategori("Fotoğraf", "Fotograflar"));
        int video = kategoriler.Ekle(new Kategori("Video", "Videolar"));
        int belge = kategoriler.Ekle(new Kategori("Belge", "Belgeler"));

        kurallar.Ekle(new UzantiKurali("Yarım kalan ve geçici dosyalar", 1, KuralIslemi.Karantina, null, [".tmp", ".crdownload"]));
        kurallar.Ekle(new YasKurali("30 günden eski kurulumlar", 2, KuralIslemi.Karantina, null, 30, [".exe", ".msi"]));
        kurallar.Ekle(new UzantiKurali("Fotoğraflar", 3, KuralIslemi.Tasi, fotograf, [".jpg", ".jpeg", ".png", ".gif", ".webp", ".heic"]));
        kurallar.Ekle(new UzantiKurali("Videolar", 4, KuralIslemi.Tasi, video, [".mp4", ".mov", ".mkv", ".avi"]));
        kurallar.Ekle(new UzantiKurali("Belgeler", 5, KuralIslemi.Tasi, belge, [".pdf", ".docx", ".xlsx", ".pptx", ".txt"]));
    }
}
