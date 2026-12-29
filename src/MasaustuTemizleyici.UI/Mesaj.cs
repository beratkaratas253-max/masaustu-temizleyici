using MasaustuTemizleyici.BLL;
using MasaustuTemizleyici.Entities;

namespace MasaustuTemizleyici.UI;

/// <summary>Bütün ekranların ortak uyarı ve onay pencereleri.</summary>
internal static class Mesaj
{
    public static void Uyar(IWin32Window sahip, string mesaj) =>
        MessageBox.Show(sahip, mesaj, "İşlem yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool Sor(IWin32Window sahip, string soru) =>
        MessageBox.Show(sahip, soru, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    /// <summary>İşi dener. İş kuralı veya veritabanı hatasını kullanıcıya gösterir ve false döndürür.</summary>
    public static bool Dene(IWin32Window sahip, Action yapilacak)
    {
        try
        {
            yapilacak();
            return true;
        }
        catch (Exception hata) when (hata is IsKuraliException or VeriErisimException)
        {
            Uyar(sahip, hata.Message);
            return false;
        }
    }
}
