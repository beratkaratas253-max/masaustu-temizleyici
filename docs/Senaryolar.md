# Kullanım Senaryoları

**Tarih:** 30 Aralık 2026
**Ortam:** Windows 11, .NET 10, yerel MySQL 8.4.9. Proje GitHub'dan yeni bir klasöre indirildi, boş bir veritabanına
`01_tablolar.sql` ve `02_ornek_veri.sql` ile kuruldu.
**Yöntem:** Uygulamanın gerçek pencereleri bir betikle açılıp düğmelerine basıldı. Her adımdan sonra klasör ve veritabanı ayrıca sorgulandı.
**Başlangıç verisi:** 3 kategori, 5 kural, 0 tarama. Klasörler `tools/OrnekKlasorOlustur.ps1` ile hazırlanan 11 sahte dosya içerir.

| No | Senaryo | Tür | İş kuralı | Sonuç |
|---|---|---|---|---|
| S1 | Klasörü tarayıp düzenleme | Başarılı işlem | - | Geçti |
| S2 | Sistem klasörünü tarama | Reddedilen işlem | K1 | Geçti |
| S3 | Kullanılan uzantıyla kural ekleme | Reddedilen işlem | K5 | Geçti |
| S4 | Hedefte aynı adlı dosya olması | Başarılı işlem | K4 | Geçti |
| S5 | Geri alma ve ikinci kez deneme | Başarılı, sonra reddedilen | K3 | Geçti |
| S6 | Önizlemeden sonra silinen dosya | Kısmen başarılı | K7 | Geçti |
| S7 | Kuralı olan kategoriyi pasife alma | Reddedilen işlem | K6 | Geçti |
| S8 | Eklenen kuralın kalıcı olması | Başarılı işlem | - | Geçti |

## S1: Klasörü tarayıp düzenleme
- **Başlangıç:** `C:\Ornek\Senaryo1` klasöründe 11 dosya.
- **Adımlar:** Klasörü yaz, **Tara**, **Uygula**, onay sorusuna **Evet**.
- **Beklenen:** Kurala uyan dosyalar kendi klasörlerine gider, diğerleri yerinde kalır, işlem geçmişte görünür.
- **Gerçekleşen:** 7 dosya listelendi ve taşındı: 2'si `Fotograflar`, 1'i `Videolar`, 2'si `Belgeler`, 2'si `_Karantina`. Gizli dosya, kısayol, bilinmeyen tür ve yeni kurulum dosyası yerinde kaldı.
- **Veritabanı:** 1 tarama `Uygulandi`, 7 dosya kaydı.

## S2: Sistem klasörünü tarama
- **Başlangıç:** Kayıtlı tarama yok.
- **Adımlar:** Klasör kutusuna `C:\Windows` yaz, **Tara**.
- **Beklenen:** Tarama başlamaz, neden açıklanır.
- **Gerçekleşen:** "Bu klasör Windows veya programlar için gereklidir, düzenlenemez." uyarısı çıktı, liste boş kaldı.
- **Veritabanı:** Tarama sayısı 0 olarak kaldı.

## S3: Kullanılan uzantıyla kural ekleme
- **Başlangıç:** `.jpg` uzantısı "Fotoğraflar" kuralında.
- **Adımlar:** **Kurallar** ekranında yeni ad ve `.jpg` uzantısını yaz, **Yeni ekle**.
- **Beklenen:** Kural eklenmez, ilk kural değişmez.
- **Gerçekleşen:** ".jpg uzantısı 'Fotoğraflar' kuralında zaten kullanılıyor." uyarısı çıktı.
- **Veritabanı:** Kural sayısı 5 kaldı, "Fotoğraflar" kuralı aktif ve 6 uzantısı aynı.

## S4: Hedefte aynı adlı dosya olması
- **Başlangıç:** `C:\Ornek\Senaryo4\Fotograflar\tatil.jpg` önceden var (içeriği "eski foto").
- **Adımlar:** Klasörü tara, uygula.
- **Beklenen:** Eski dosyanın üzerine yazılmaz, yenisine numara eklenir.
- **Gerçekleşen:** Yeni dosya `tatil (1).jpg` adıyla taşındı, eski `tatil.jpg` içeriği aynı kaldı.
- **Veritabanı:** Hedef yol `...\Fotograflar\tatil (1).jpg`, durum `Basarili`.

## S5: Geri alma ve ikinci kez deneme
- **Başlangıç:** S1'de düzenlenen klasör.
- **Adımlar:** **Son işlemi geri al**, **Evet**. Sonra aynı işlemi yeniden geri almayı dene.
- **Beklenen:** Dosyalar eski yerine döner, ikinci geri alma mümkün olmaz.
- **Gerçekleşen:** 7 dosya aynı ad, içerik ve tarihle eski yerine döndü. Ana ekrandaki ve geçmişteki geri alma düğmeleri kapandı. Servisin ikinci isteği reddettiği `GeriAl_DosyalariEskiYerineKoyar_IkinciKezReddedilir` testiyle doğrulandı.
- **Veritabanı:** Tarama ve 7 dosya kaydı `GeriAlindi`.

## S6: Önizlemeden sonra silinen dosya
- **Başlangıç:** `C:\Ornek\Senaryo6` tarandı, 7 dosya listelendi.
- **Adımlar:** `odev.docx` dosyasını klasörden sil, **Uygula**, **Evet**.
- **Beklenen:** Silinen dosyanın nedeni gösterilir, diğerleri taşınır.
- **Gerçekleşen:** 6 dosya taşındı, "odev.docx: Dosya artık yerinde yok." uyarısı çıktı.
- **Veritabanı:** Tarama `KismenUygulandi`, 6 kayıt `Basarili`, 1 kayıt nedeniyle birlikte `Basarisiz`.

## S7: Kuralı olan kategoriyi pasife alma
- **Başlangıç:** "Fotoğraf" kategorisini "Fotoğraflar" kuralı kullanıyor.
- **Adımlar:** **Kategoriler** ekranında "Fotoğraf"ı seç, **Pasife al**.
- **Beklenen:** Reddedilir, hangi kuralın engellediği yazılır.
- **Gerçekleşen:** "'Fotoğraf' kategorisini 'Fotoğraflar' kuralı kullanıyor. Önce o kuralı pasife alın veya değiştirin." uyarısı çıktı.
- **Veritabanı:** Kategori aktif kaldı.

## S8: Eklenen kuralın kalıcı olması
- **Başlangıç:** 5 kural.
- **Adımlar:** "Ses dosyalari" adıyla `mp3, wav` uzantılı bir karantina kuralı ekle, programı kapatıp aç, kuralı ara.
- **Beklenen:** Kural listede durur.
- **Gerçekleşen:** Program yeniden açıldığında kural `.mp3, .wav` uzantılarıyla ve aktif olarak bulundu.
- **Veritabanı:** Kural ve iki uzantısı kayıtlı.

## Bölüm sunucusunda deneme
**Tarih:** 31 Aralık 2026. **Ortam:** Bölümün MySQL sunucusu (8.0.46), üniversite VPN'i üzerinden.
Kodda değişiklik yapılmadı, yalnızca `appsettings.Local.json` içindeki bağlantı değişti. Tablolar aynı betiklerle boş veritabanına kuruldu.

| Adım | Beklenen | Gerçekleşen | Sunucudaki kayıt |
|---|---|---|---|
| Klasörü tara ve uygula | 7 dosya taşınır | 7 dosya taşındı | Tarama `Uygulandi`, 7 kayıt `Basarili` |
| Programı kapat, aç, geçmişten geri al | Dosyalar eski yerine döner | 7 dosya aynı içerikle döndü | Tarama ve 7 kayıt `GeriAlindi` |
| Kuralı olan "Fotoğraf" kategorisini pasife al | Reddedilir | Uyarı çıktı | Kategori aktif kaldı |

## Temiz kurulumda bulunan hata
README'de `Test` bağlantısı tanımlı değilse MySQL testlerinin atlanacağı yazıyordu, ama 8 test hata veriyordu.
Düzeltildikten sonra aynı kurulumda 74 test geçti, 7 MySQL testi atlandı. `Test` bağlantısı tanımlıyken 81 testin tamamı geçiyor.
