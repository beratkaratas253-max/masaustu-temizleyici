using MasaustuTemizleyici.Entities;
using MasaustuTemizleyici.Entities.Arayuzler;
using MySqlConnector;

namespace MasaustuTemizleyici.DAL;

public class MySqlKuralDeposu(string baglantiMetni) : MySqlDeposu(baglantiMetni), IKuralDeposu
{
    public int Ekle(DuzenlemeKurali kural) =>
        kural.Id = TekIslemde((baglanti, islem) => Yaz(baglanti, islem, kural));

    public void Degistir(DuzenlemeKurali eski, DuzenlemeKurali yeni) =>
        yeni.Id = TekIslemde((baglanti, islem) =>
        {
            using MySqlCommand komut = Komut(baglanti, islem,
                "UPDATE kurallar SET aktif = FALSE WHERE id = @id", ("@id", eski.Id));
            komut.ExecuteNonQuery();
            return Yaz(baglanti, islem, yeni);
        });

    /// <summary>Kuralı ve uzantılarını yazar, yeni kimliği döndürür.</summary>
    private static int Yaz(MySqlConnection baglanti, MySqlTransaction islem, DuzenlemeKurali kural)
    {
        using MySqlCommand komut = Komut(baglanti, islem,
            """
            INSERT INTO kurallar (kategori_id, ad, tur, islem, esik_deger, oncelik, aktif)
            VALUES (@kategori, @ad, @tur, @islem, @esik, @oncelik, @aktif)
            """, Alanlar(kural));
        komut.ExecuteNonQuery();
        int id = (int)komut.LastInsertedId;

        foreach (string uzanti in kural.Uzantilar)
        {
            using MySqlCommand uzantiKomutu = Komut(baglanti, islem,
                "INSERT INTO kural_uzantilari (kural_id, uzanti) VALUES (@id, @uzanti)", ("@id", id), ("@uzanti", uzanti));
            uzantiKomutu.ExecuteNonQuery();
        }
        return id;
    }

    /// <summary>Kuralın kendi alanlarını günceller. Uzantı değişikliği için <see cref="Degistir"/> kullanılır.</summary>
    public void Guncelle(DuzenlemeKurali kural) => Calistir(baglanti =>
    {
        using MySqlCommand komut = Komut(baglanti, null,
            """
            UPDATE kurallar SET kategori_id = @kategori, ad = @ad, tur = @tur, islem = @islem,
                esik_deger = @esik, oncelik = @oncelik, aktif = @aktif
            WHERE id = @id
            """, [.. Alanlar(kural), ("@id", kural.Id)]);
        return komut.ExecuteNonQuery();
    });

    public IReadOnlyList<DuzenlemeKurali> Listele(bool yalnizAktif) => Calistir(baglanti =>
    {
        ILookup<int, string> uzantilar = UzantilariOku(baglanti);

        using MySqlCommand komut = Komut(baglanti, null,
            """
            SELECT id, kategori_id, ad, tur, islem, esik_deger, oncelik, aktif
            FROM kurallar WHERE aktif OR NOT @yalnizAktif ORDER BY oncelik, id
            """, ("@yalnizAktif", yalnizAktif));
        using MySqlDataReader okuyucu = komut.ExecuteReader();

        var kurallar = new List<DuzenlemeKurali>();
        while (okuyucu.Read())
            kurallar.Add(KuralaCevir(okuyucu, uzantilar));
        return kurallar;
    });

    /// <summary>Tablodaki tür bilgisine göre doğru alt sınıfı oluşturur.</summary>
    private static DuzenlemeKurali KuralaCevir(MySqlDataReader okuyucu, ILookup<int, string> uzantilar)
    {
        int id = okuyucu.GetInt32("id");
        string ad = okuyucu.GetString("ad");
        int oncelik = okuyucu.GetInt32("oncelik");
        var islem = Enum.Parse<KuralIslemi>(okuyucu.GetString("islem"));
        int? kategoriId = okuyucu["kategori_id"] as int?;
        long esik = okuyucu["esik_deger"] as long? ?? 0;

        DuzenlemeKurali kural = okuyucu.GetString("tur") switch
        {
            "Uzanti" => new UzantiKurali(ad, oncelik, islem, kategoriId, uzantilar[id]),
            "Boyut" => new BoyutKurali(ad, oncelik, islem, kategoriId, esik, uzantilar[id]),
            "Yas" => new YasKurali(ad, oncelik, islem, kategoriId, (int)esik, uzantilar[id]),
            string tur => throw new VeriErisimException($"Bilinmeyen kural türü: {tur}")
        };
        kural.Id = id;
        if (!okuyucu.GetBoolean("aktif"))
            kural.PasifeAl();
        return kural;
    }

    private static (string, object?)[] Alanlar(DuzenlemeKurali kural)
    {
        (string tur, long? esik) = kural switch
        {
            UzantiKurali => ("Uzanti", (long?)null),
            BoyutKurali boyut => ("Boyut", boyut.EnAzBayt),
            YasKurali yas => ("Yas", yas.EnAzGun),
            _ => throw new VeriErisimException($"Kaydedilemeyen kural türü: {kural.GetType().Name}")
        };
        return
        [
            ("@kategori", kural.KategoriId), ("@ad", kural.Ad), ("@tur", tur), ("@islem", kural.Islem.ToString()),
            ("@esik", esik), ("@oncelik", kural.Oncelik), ("@aktif", kural.Aktif)
        ];
    }

    private static ILookup<int, string> UzantilariOku(MySqlConnection baglanti)
    {
        using MySqlCommand komut = Komut(baglanti, null, "SELECT kural_id, uzanti FROM kural_uzantilari ORDER BY uzanti");
        using MySqlDataReader okuyucu = komut.ExecuteReader();
        var satirlar = new List<(int KuralId, string Uzanti)>();
        while (okuyucu.Read())
            satirlar.Add((okuyucu.GetInt32("kural_id"), okuyucu.GetString("uzanti")));
        return satirlar.ToLookup(s => s.KuralId, s => s.Uzanti);
    }
}
