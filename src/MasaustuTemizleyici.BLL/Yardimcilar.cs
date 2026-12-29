using System.Globalization;

namespace MasaustuTemizleyici.BLL;

/// <summary>Servislerin ortak kullandığı küçük işler.</summary>
internal static class Yardimcilar
{
    private static readonly CompareInfo Turkce = new CultureInfo("tr-TR").CompareInfo;

    /// <summary>Türkçe kurallarına göre büyük/küçük harf ayırmadan karşılaştırır (İ-i, I-ı).</summary>
    public static bool AyniMetin(string a, string b) => Turkce.Compare(a, b, CompareOptions.IgnoreCase) == 0;

    public static bool Icerir(string metin, string aranan) =>
        Turkce.IndexOf(metin, aranan, CompareOptions.IgnoreCase) >= 0;

    /// <summary>Varlığın reddettiği işlemi, kullanıcıya gösterilebilecek iş kuralı hatasına çevirir.</summary>
    public static T KuralaUyarak<T>(Func<T> islem)
    {
        try { return islem(); }
        catch (Exception hata) when (hata is InvalidOperationException or ArgumentException)
        {
            throw new IsKuraliException(hata.Message, hata);
        }
    }

    public static void KuralaUyarak(Action islem) => KuralaUyarak(() => { islem(); return true; });
}
