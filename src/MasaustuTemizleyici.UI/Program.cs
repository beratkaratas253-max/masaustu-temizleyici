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
        try
        {
            Application.Run(AnaFormuHazirla());
        }
        catch (VeriErisimException hata)
        {
            MessageBox.Show(hata.Message, "Masaüstü Temizleyici açılamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>Nesneler yalnızca burada birbirine bağlanır.</summary>
    private static AnaForm AnaFormuHazirla()
    {
        string baglanti = BaglantiAyari.Oku(Path.Combine(AppContext.BaseDirectory, BaglantiAyari.DosyaAdi));
        var kategoriDeposu = new MySqlKategoriDeposu(baglanti);
        var kuralDeposu = new MySqlKuralDeposu(baglanti);
        var taramaDeposu = new MySqlTaramaDeposu(baglanti);
        kategoriDeposu.Listele(yalnizAktif: true); // Bağlantı sorunu varsa pencere açılmadan anlaşılsın.

        var dosyaSistemi = new WindowsDosyaSistemi();
        var taramaServisi = new TaramaServisi(dosyaSistemi, kuralDeposu, kategoriDeposu,
            KlasorGuvenligi.BuBilgisayarIcin(), () => DateTime.Now);
        var duzenlemeServisi = new DuzenlemeServisi(dosyaSistemi, taramaDeposu);

        var kuralServisi = new KuralServisi(kuralDeposu, kategoriDeposu);
        var kategoriServisi = new KategoriServisi(kategoriDeposu, kuralDeposu);
        var karantinaServisi = new KarantinaServisi(dosyaSistemi, taramaDeposu);
        var gecmisServisi = new GecmisServisi(taramaDeposu);

        return new AnaForm(taramaServisi, duzenlemeServisi, kuralServisi, kategoriServisi, karantinaServisi, gecmisServisi);
    }
}
