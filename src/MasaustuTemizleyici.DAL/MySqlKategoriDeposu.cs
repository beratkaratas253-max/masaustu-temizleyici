using MasaustuTemizleyici.Entities;
using MasaustuTemizleyici.Entities.Arayuzler;
using MySqlConnector;

namespace MasaustuTemizleyici.DAL;

public class MySqlKategoriDeposu(string baglantiMetni) : MySqlDeposu(baglantiMetni), IKategoriDeposu
{
    public int Ekle(Kategori kategori) => Calistir(baglanti =>
    {
        using MySqlCommand komut = Komut(baglanti, null,
            "INSERT INTO kategoriler (ad, klasor_adi, aktif) VALUES (@ad, @klasor, @aktif)",
            ("@ad", kategori.Ad), ("@klasor", kategori.KlasorAdi), ("@aktif", kategori.Aktif));
        komut.ExecuteNonQuery();
        return kategori.Id = (int)komut.LastInsertedId;
    });

    public void Guncelle(Kategori kategori) => Calistir(baglanti =>
    {
        using MySqlCommand komut = Komut(baglanti, null,
            "UPDATE kategoriler SET ad = @ad, klasor_adi = @klasor, aktif = @aktif WHERE id = @id",
            ("@ad", kategori.Ad), ("@klasor", kategori.KlasorAdi), ("@aktif", kategori.Aktif), ("@id", kategori.Id));
        return komut.ExecuteNonQuery();
    });

    public IReadOnlyList<Kategori> Listele(bool yalnizAktif) => Calistir(baglanti =>
    {
        using MySqlCommand komut = Komut(baglanti, null,
            "SELECT id, ad, klasor_adi, aktif FROM kategoriler WHERE aktif OR NOT @yalnizAktif ORDER BY ad",
            ("@yalnizAktif", yalnizAktif));
        using MySqlDataReader okuyucu = komut.ExecuteReader();

        var kategoriler = new List<Kategori>();
        while (okuyucu.Read())
        {
            var kategori = new Kategori(okuyucu.GetString("ad"), okuyucu.GetString("klasor_adi"))
            {
                Id = okuyucu.GetInt32("id")
            };
            if (!okuyucu.GetBoolean("aktif"))
                kategori.PasifeAl();
            kategoriler.Add(kategori);
        }
        return kategoriler;
    });
}
