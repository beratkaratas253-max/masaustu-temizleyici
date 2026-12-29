using System.Globalization;

namespace MasaustuTemizleyici.UI;

/// <summary>Bayt sayısını okunur yazar, örneğin 2202010 → "2,1 MB".</summary>
public static class BoyutBicimi
{
    private static readonly CultureInfo Turkce = new("tr-TR");
    private static readonly string[] Birimler = ["bayt", "KB", "MB", "GB", "TB"];

    public static string Yaz(long bayt)
    {
        double deger = bayt;
        int birim = 0;
        while (deger >= 1024 && birim < Birimler.Length - 1)
        {
            deger /= 1024;
            birim++;
        }
        return deger.ToString(birim == 0 ? "0" : "0.#", Turkce) + " " + Birimler[birim];
    }
}
