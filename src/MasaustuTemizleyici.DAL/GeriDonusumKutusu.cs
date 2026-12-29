using System.Runtime.InteropServices;

namespace MasaustuTemizleyici.DAL;

/// <summary>Windows'un Geri Dönüşüm Kutusu işlevini çağırır.</summary>
internal static class GeriDonusumKutusu
{
    private const uint Sil = 0x0003;                 // FO_DELETE
    private const ushort Sessiz = 0x0004;            // FOF_SILENT: ilerleme penceresi açma
    private const ushort OnaySorma = 0x0010;         // FOF_NOCONFIRMATION: onayı programımız zaten aldı
    private const ushort GeriAlinabilir = 0x0040;    // FOF_ALLOWUNDO: Geri Dönüşüm Kutusu'nu kullan
    private const ushort KaliciysaUyar = 0x4000;     // FOF_WANTNUKEWARNING: kutuya sığmıyorsa kullanıcıya sor

    public static void Gonder(string yol)
    {
        var islem = new DosyaIslemBilgisi
        {
            Islev = Sil,
            Kaynak = yol + '\0', // Windows, listenin sonunda iki boş karakter bekler.
            Bayraklar = Sessiz | OnaySorma | GeriAlinabilir | KaliciysaUyar
        };

        int sonuc = SHFileOperation(ref islem);
        if (islem.IptalEdildi)
            throw new OperationCanceledException("İşlem iptal edildi, dosya yerinde duruyor.");
        if (sonuc != 0)
            throw new IOException($"Geri Dönüşüm Kutusu'na gönderilemedi (Windows hata kodu {sonuc}).");
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct DosyaIslemBilgisi
    {
        public IntPtr Pencere;
        public uint Islev;
        public string Kaynak;
        public string? Hedef;
        public ushort Bayraklar;
        [MarshalAs(UnmanagedType.Bool)] public bool IptalEdildi;
        public IntPtr AdEslemeleri;
        public string? Baslik;
    }

    [DllImport("shell32.dll", EntryPoint = "SHFileOperationW", CharSet = CharSet.Unicode)]
    private static extern int SHFileOperation(ref DosyaIslemBilgisi islem);
}
