namespace MasaustuTemizleyici.Entities;

/// <summary>Diskteki bir dosyanın tarama anındaki bilgileri. Oluşturulduktan sonra değişmez.</summary>
public record DosyaBilgisi(string TamYol, long BoyutBayt, DateTime SonDegisiklik, bool GizliVeyaSistem)
{
    public string Ad => Path.GetFileName(TamYol);

    /// <summary>Noktasıyla birlikte küçük harfli uzantı, örneğin ".jpg". Uzantı yoksa boş metin.</summary>
    public string Uzanti => Path.GetExtension(TamYol).ToLowerInvariant();
}
