namespace MasaustuTemizleyici.Entities.Arayuzler;

/// <summary>Disk işlemleri. Testlerde gerçek dosyalara dokunmayan bir sınıfla değiştirilebilir.</summary>
public interface IDosyaSistemi
{
    bool KlasorVarMi(string yol);

    /// <summary>Yalnızca verilen klasördeki dosyaları döndürür, alt klasörlere girmez.</summary>
    IReadOnlyList<DosyaBilgisi> DosyalariListele(string klasor);

    /// <summary>Dosya yoksa null döner.</summary>
    DosyaBilgisi? BilgiAl(string yol);

    void KlasorOlustur(string yol);
    void Tasi(string kaynak, string hedef);
    void CopKutusunaGonder(string yol);
}
