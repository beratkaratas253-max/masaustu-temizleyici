using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.UI;

/// <summary>Durumların ekranda görünen Türkçe adları.</summary>
internal static class Adlar
{
    public static string Yaz(TaramaDurumu durum) => durum switch
    {
        TaramaDurumu.Onizleme => "Önizleme",
        TaramaDurumu.Onaylandi => "Yarım kaldı",
        TaramaDurumu.Uygulandi => "Uygulandı",
        TaramaDurumu.KismenUygulandi => "Kısmen uygulandı",
        TaramaDurumu.GeriAlindi => "Geri alındı",
        TaramaDurumu.IptalEdildi => "İptal edildi",
        _ => durum.ToString()
    };

    public static string Yaz(IslemDurumu durum) => durum switch
    {
        IslemDurumu.Bekliyor => "Bekliyor",
        IslemDurumu.Haric => "Seçilmedi",
        IslemDurumu.Basarili => "Taşındı",
        IslemDurumu.Basarisiz => "Taşınamadı",
        IslemDurumu.GeriAlindi => "Geri alındı",
        IslemDurumu.CopeGonderildi => "Geri Dönüşüm Kutusu'nda",
        _ => durum.ToString()
    };
}
