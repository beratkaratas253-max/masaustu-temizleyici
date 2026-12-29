using MasaustuTemizleyici.Entities;
using MasaustuTemizleyici.Entities.Arayuzler;
using MySqlConnector;

namespace MasaustuTemizleyici.DAL;

public class MySqlTaramaDeposu(string baglantiMetni) : MySqlDeposu(baglantiMetni), ITaramaDeposu
{
    public int Ekle(Tarama tarama)
    {
        (int taramaId, List<int> islemIdleri) = TekIslemde((baglanti, islem) =>
        {
            using MySqlCommand komut = Komut(baglanti, islem,
                "INSERT INTO taramalar (klasor_yolu, tarih, durum) VALUES (@klasor, @tarih, @durum)",
                ("@klasor", tarama.KlasorYolu), ("@tarih", tarama.Tarih), ("@durum", tarama.Durum.ToString()));
            komut.ExecuteNonQuery();
            int id = (int)komut.LastInsertedId;
            return (id, tarama.Islemler.Select(i => IslemEkle(baglanti, islem, id, i)).ToList());
        });

        // Kimlikler ancak bütün kayıtlar yazıldıktan sonra nesnelere verilir.
        for (int i = 0; i < islemIdleri.Count; i++)
            tarama.Islemler[i].Id = islemIdleri[i];
        return tarama.Id = taramaId;
    }

    public void Guncelle(Tarama tarama) => Calistir(baglanti =>
    {
        using MySqlCommand komut = Komut(baglanti, null, "UPDATE taramalar SET durum = @durum WHERE id = @id",
            ("@durum", tarama.Durum.ToString()), ("@id", tarama.Id));
        return komut.ExecuteNonQuery();
    });

    public void IslemGuncelle(DosyaIslemi dosya) => Calistir(baglanti =>
    {
        using MySqlCommand komut = Komut(baglanti, null,
            "UPDATE dosya_islemleri SET durum = @durum, hedef_yol = @hedef, hata_mesaji = @hata WHERE id = @id",
            ("@durum", dosya.Durum.ToString()), ("@hedef", dosya.HedefYol), ("@hata", dosya.HataMesaji), ("@id", dosya.Id));
        return komut.ExecuteNonQuery();
    });

    public Tarama? Getir(int id) => Oku(id).FirstOrDefault();

    public IReadOnlyList<Tarama> Listele() => Oku(null);

    private static int IslemEkle(MySqlConnection baglanti, MySqlTransaction islem, int taramaId, DosyaIslemi dosya)
    {
        using MySqlCommand komut = Komut(baglanti, islem,
            """
            INSERT INTO dosya_islemleri
                (tarama_id, kural_id, islem, kaynak_yol, hedef_yol, boyut_bayt, son_degisiklik, durum, hata_mesaji)
            VALUES (@tarama, @kural, @islem, @kaynak, @hedef, @boyut, @degisiklik, @durum, @hata)
            """,
            ("@tarama", taramaId), ("@kural", dosya.KuralId), ("@islem", dosya.Islem.ToString()),
            ("@kaynak", dosya.Dosya.TamYol), ("@hedef", dosya.HedefYol), ("@boyut", dosya.Dosya.BoyutBayt),
            ("@degisiklik", dosya.Dosya.SonDegisiklik), ("@durum", dosya.Durum.ToString()), ("@hata", dosya.HataMesaji));
        komut.ExecuteNonQuery();
        return (int)komut.LastInsertedId;
    }

    private List<Tarama> Oku(int? id) => Calistir(baglanti =>
    {
        ILookup<int, DosyaIslemi> islemler = IslemleriOku(baglanti, id);

        using MySqlCommand komut = Komut(baglanti, null,
            "SELECT id, klasor_yolu, tarih, durum FROM taramalar WHERE @id IS NULL OR id = @id ORDER BY tarih DESC, id DESC",
            ("@id", id));
        using MySqlDataReader okuyucu = komut.ExecuteReader();

        var taramalar = new List<Tarama>();
        while (okuyucu.Read())
        {
            int taramaId = okuyucu.GetInt32("id");
            taramalar.Add(Tarama.Yukle(taramaId, okuyucu.GetString("klasor_yolu"), okuyucu.GetDateTime("tarih"),
                Enum.Parse<TaramaDurumu>(okuyucu.GetString("durum")), islemler[taramaId]));
        }
        return taramalar;
    });

    private static ILookup<int, DosyaIslemi> IslemleriOku(MySqlConnection baglanti, int? taramaId)
    {
        using MySqlCommand komut = Komut(baglanti, null,
            """
            SELECT d.id, d.tarama_id, d.kural_id, k.ad AS kural_adi, d.islem, d.kaynak_yol, d.hedef_yol,
                   d.boyut_bayt, d.son_degisiklik, d.durum, d.hata_mesaji
            FROM dosya_islemleri d
            JOIN kurallar k ON k.id = d.kural_id
            WHERE @id IS NULL OR d.tarama_id = @id
            ORDER BY d.id
            """, ("@id", taramaId));
        using MySqlDataReader okuyucu = komut.ExecuteReader();

        var satirlar = new List<(int TaramaId, DosyaIslemi Islem)>();
        while (okuyucu.Read())
        {
            var dosya = new DosyaBilgisi(okuyucu.GetString("kaynak_yol"), okuyucu.GetInt64("boyut_bayt"),
                okuyucu.GetDateTime("son_degisiklik"), GizliVeyaSistem: false);
            satirlar.Add((okuyucu.GetInt32("tarama_id"), DosyaIslemi.Yukle(okuyucu.GetInt32("id"), dosya,
                okuyucu.GetInt32("kural_id"), okuyucu.GetString("kural_adi"),
                Enum.Parse<KuralIslemi>(okuyucu.GetString("islem")), okuyucu.GetString("hedef_yol"),
                Enum.Parse<IslemDurumu>(okuyucu.GetString("durum")), okuyucu["hata_mesaji"] as string)));
        }
        return satirlar.ToLookup(s => s.TaramaId, s => s.Islem);
    }
}
