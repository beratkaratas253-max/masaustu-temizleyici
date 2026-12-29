namespace MasaustuTemizleyici.Entities;

/// <summary>Taramadaki tek bir dosyanın durumu.</summary>
public enum IslemDurumu
{
    Bekliyor,
    /// <summary>Kullanıcı önizlemede bu dosyanın işaretini kaldırdı.</summary>
    Haric,
    Basarili,
    Basarisiz,
    GeriAlindi,
    CopeGonderildi
}
