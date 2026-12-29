using MasaustuTemizleyici.Entities;
using MySqlConnector;

namespace MasaustuTemizleyici.DAL;

/// <summary>MySQL depolarının ortak bağlantı ve hata yönetimi.</summary>
public abstract class MySqlDeposu(string baglantiMetni)
{
    /// <summary>Bağlantıyı açar, işi yapar ve kapatır. MySQL hatalarını <see cref="VeriErisimException"/> yapar.</summary>
    protected T Calistir<T>(Func<MySqlConnection, T> yapilacak)
    {
        try
        {
            using var baglanti = new MySqlConnection(baglantiMetni);
            baglanti.Open();
            return yapilacak(baglanti);
        }
        catch (Exception hata) when (hata is MySqlException or ArgumentException)
        {
            throw new VeriErisimException(
                "Veritabanı işlemi yapılamadı. MySQL'in çalıştığını ve bağlantı ayarını kontrol edin.", hata);
        }
    }

    /// <summary>Birden çok kaydı tek işlemde yazar; biri başarısız olursa hiçbiri kaydedilmez.</summary>
    protected T TekIslemde<T>(Func<MySqlConnection, MySqlTransaction, T> yapilacak) => Calistir(baglanti =>
    {
        using MySqlTransaction islem = baglanti.BeginTransaction();
        T sonuc = yapilacak(baglanti, islem);
        islem.Commit();
        return sonuc;
    });

    /// <summary>Değerler SQL metnine eklenmez, her zaman parametre olarak gönderilir.</summary>
    protected static MySqlCommand Komut(MySqlConnection baglanti, MySqlTransaction? islem, string sql,
        params (string Ad, object? Deger)[] parametreler)
    {
        var komut = new MySqlCommand(sql, baglanti, islem);
        foreach ((string ad, object? deger) in parametreler)
            komut.Parameters.AddWithValue(ad, deger ?? DBNull.Value);
        return komut;
    }
}
