using MasaustuTemizleyici.Entities;
using MasaustuTemizleyici.Entities.Arayuzler;
using Microsoft.VisualBasic.FileIO;

namespace MasaustuTemizleyici.DAL;

/// <summary>Gerçek disk üzerinde çalışan dosya sistemi.</summary>
public class WindowsDosyaSistemi : IDosyaSistemi
{
    public bool KlasorVarMi(string yol) => Directory.Exists(yol);

    public IReadOnlyList<DosyaBilgisi> DosyalariListele(string klasor) =>
        new DirectoryInfo(klasor).EnumerateFiles().Select(BilgiyeCevir).ToList();

    public DosyaBilgisi? BilgiAl(string yol)
    {
        var dosya = new FileInfo(yol);
        return dosya.Exists ? BilgiyeCevir(dosya) : null;
    }

    public void KlasorOlustur(string yol) => Directory.CreateDirectory(yol);

    // overwrite: false → hedefte aynı adlı dosya varsa üzerine yazmaz, hata verir.
    public void Tasi(string kaynak, string hedef) => File.Move(kaynak, hedef, overwrite: false);

    public void CopKutusunaGonder(string yol)
    {
        // USB ve ağ sürücülerinde Geri Dönüşüm Kutusu yoktur, Windows orada kalıcı siler.
        if (new DriveInfo(Path.GetPathRoot(yol)!).DriveType != DriveType.Fixed)
            throw new IOException("Bu sürücüde Geri Dönüşüm Kutusu yok, dosya gönderilmedi.");

        // AllDialogs: dosya kutuya sığmayacak kadar büyükse Windows kalıcı silmeden önce sorar.
        FileSystem.DeleteFile(yol, UIOption.AllDialogs, RecycleOption.SendToRecycleBin, UICancelOption.ThrowException);
    }

    private static DosyaBilgisi BilgiyeCevir(FileInfo dosya) => new(
        dosya.FullName,
        dosya.Length,
        dosya.LastWriteTime,
        (dosya.Attributes & (FileAttributes.Hidden | FileAttributes.System)) != 0);
}
