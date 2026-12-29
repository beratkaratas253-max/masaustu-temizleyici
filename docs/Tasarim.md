# Masaüstü Temizleyici: Tasarım

G27 | IYZ2209 | Berat Zahid Karataş, Muhammed Ünlü | Durum: uygulandı

## 1. Amaç
Masaüstü veya İndirilenler klasörü dolan bilgisayar kullanıcısı, dosyalarını kendi belirlediği kurallarla düzenler.
Fotoğraf, video ve belgeler kendi klasörlerine toplanır, gereksiz dosyalar ayrılır. Hiçbir dosya onaysız yerinden oynamaz ve yapılan işlem geri alınabilir.

**Kapsam dışı:** arka planda sürekli izleme, alt klasörleri tarama, kopya fotoğraf bulma, bulut, kullanıcı girişi.

## 2. Değerlendirilen yaklaşımlar
| Yaklaşım | Artısı | Eksisi |
|---|---|---|
| **A. Kural + önizleme + onay + geri alma (seçilen)** | Gerçek bir iş süreci, güvenli, NYP kavramlarına doğal ihtiyaç doğuruyor | Daha çok durum yönetimi |
| B. Klasörü izleyip dosyayı anında taşıma | Kullanıcı hiçbir şey yapmaz | Onay yok, hata riski yüksek, sunumda göstermesi zor |
| C. Tek düğmeyle türe göre ayırma | Çok kısa sürer | İş kuralı ve veritabanı ihtiyacı zayıf, puanı düşürür |

## 3. Ana iş süreci
```mermaid
stateDiagram-v2
    [*] --> Onizleme: klasör tarandı
    Onizleme --> [*]: vazgeç (kayıt oluşmaz)
    Onizleme --> Onaylandi: kullanıcı onayladı
    Onaylandi --> Uygulandi: bütün dosyalar işlendi
    Onaylandi --> KismenUygulandi: bazı dosyalar işlenemedi
    Uygulandi --> GeriAlindi
    KismenUygulandi --> GeriAlindi
```
1. Kullanıcı klasör seçer. Yalnızca o klasördeki dosyalar okunur, alt klasörlere girilmez.
2. Her dosyaya, öncelik sırasındaki ilk eşleşen etkin kural uygulanır. Eşleşmeyen dosyaya dokunulmaz.
3. Önizleme listesi çıkar. Kullanıcı istemediği dosyanın işaretini kaldırır.
4. Onaydan sonra dosyalar taşınır, her sonuç veritabanına yazılır.
5. Geçmiş ekranından işlem geri alınabilir.

**Gereksiz dosyalar** önce seçilen klasördeki `_Karantina` klasörüne taşınır; buradan geri alınabilir. Kullanıcı karantinayı boşaltınca Windows Geri Dönüşüm Kutusu'na gider. Uygulama hiçbir dosyayı kalıcı silmez.

## 4. İş kuralları
| No | Kural | Sorumlu sınıf |
|---|---|---|
| K1 | Sürücü kökü, Windows, Program Files, AppData ve kullanıcı ana klasörü taranamaz | `KlasorGuvenligi` |
| K2 | Yalnızca `Onizleme` durumundaki tarama onaylanır, yalnızca onaylanan tarama uygulanır | `Tarama` |
| K3 | Bir tarama yalnızca bir kez geri alınır | `Tarama` |
| K4 | Hedefte aynı adlı dosya varsa üzerine yazılmaz, `foto (1).jpg` adı verilir | `DuzenlemeServisi` |
| K5 | Bir uzantı aynı anda yalnızca bir etkin uzantı kuralında bulunur | `KuralServisi` |
| K6 | Etkin kuralı olan kategori pasife alınamaz | `KategoriServisi` |
| K7 | Önizlemeden sonra silinen veya değişen dosya işlenmez, nedeni kaydedilir; diğerleri devam eder | `DuzenlemeServisi` |
| K8 | Gizli dosyalar, sistem dosyaları ve kısayollar (`.lnk`, `.url`) hiç listelenmez | `TaramaServisi` |

Dosya sistemi ile veritabanı tek işlem (transaction) içinde olamaz. Dosya taşındıktan sonra veritabanı kaydı başarısız olursa dosya eski yerine döndürülür ve kullanıcı uyarılır. Bilinen sınır: program tam taşıma anında zorla kapatılırsa o tek dosyanın kaydı `Bekliyor` kalabilir.

## 5. Katmanlar
| Proje | İçerik | Başvurduğu |
|---|---|---|
| `MasaustuTemizleyici.Entities` | Varlıklar, durumlar, depo ve dosya sistemi arayüzleri | yok |
| `MasaustuTemizleyici.BLL` | Servisler ve iş kuralları | Entities |
| `MasaustuTemizleyici.DAL` | Parametreli MySQL sorguları, gerçek dosya işlemleri | Entities |
| `MasaustuTemizleyici.UI` | Windows Forms ekranları, nesnelerin birbirine bağlanması | hepsi |
| `MasaustuTemizleyici.Tests` | İş kurallarının otomatik testleri | Entities, BLL |

Örnek akış: `AnaForm` → `DuzenlemeServisi.Uygula()` → `IDosyaSistemi` ve `ITaramaDeposu` → MySQL → sonuç forma döner.

## 6. Sınıflar
```mermaid
classDiagram
    class DuzenlemeKurali {
        <<abstract>>
        +Ad
        +Oncelik
        +Aktif
        +Islem
        +Eslesir(dosya, simdi)* bool
        +PasifeAl()
    }
    class UzantiKurali { +Eslesir() bool }
    class BoyutKurali { +EnAzBayt +Eslesir() bool }
    class YasKurali { +EnAzGun +Eslesir() bool }
    class Kategori { +Ad +KlasorAdi +Aktif }
    class Tarama {
        +KlasorYolu
        +Durum
        +Onayla()
        +Tamamla()
        +GeriAl()
    }
    class DosyaIslemi { +KaynakYol +HedefYol +Durum +HataMesaji }
    class IDosyaSistemi { <<interface>> }
    class ITaramaDeposu { <<interface>> }
    class IKuralDeposu { <<interface>> }
    class IKategoriDeposu { <<interface>> }
    DuzenlemeKurali <|-- UzantiKurali
    DuzenlemeKurali <|-- BoyutKurali
    DuzenlemeKurali <|-- YasKurali
    Kategori "1" --> "*" DuzenlemeKurali
    Tarama "1" *-- "*" DosyaIslemi
    DuzenlemeKurali "1" --> "*" DosyaIslemi
    DuzenlemeServisi --> IDosyaSistemi
    DuzenlemeServisi --> ITaramaDeposu
    TaramaServisi --> IKuralDeposu
    KuralServisi --> IKuralDeposu
    KategoriServisi --> IKategoriDeposu
    KarantinaServisi --> IDosyaSistemi
    KarantinaServisi --> ITaramaDeposu
    GecmisServisi --> ITaramaDeposu
```
| Kavram | Neden burada gerekli? |
|---|---|
| Kapsülleme | `Tarama.Durum` dışarıdan değiştirilemez (`private set`). Yalnızca `Onayla()`, `GeriAl()` gibi metotlar geçerli geçişi yapar |
| Kalıtım | Bütün kuralların adı, önceliği ve işlemi ortak; eşleşme biçimi farklı |
| Çok biçimlilik | `TaramaServisi` kuralın türünü bilmeden `kural.Eslesir(dosya, simdi)` çağırır. Yeni kural türü eklemek servisi değiştirmez |
| Arayüz | `IDosyaSistemi` sayesinde testler gerçek dosyalara dokunmaz; depo arayüzleri sayesinde sunucu bilgisi gelene kadar bellekteki örnek kayıtlarla çalışılır |

Boyut ve yaş kuralları isteğe bağlı olarak uzantıyla sınırlanır. Örnek: "30 günden eski `.exe` ve `.msi` dosyalarını karantinaya al".

## 7. Veri modeli (MySQL)
```mermaid
erDiagram
    kategoriler ||--o{ kurallar : "hedef klasör"
    kurallar ||--o{ kural_uzantilari : içerir
    kurallar ||--o{ dosya_islemleri : uygulanır
    taramalar ||--|{ dosya_islemleri : içerir
    kategoriler { int id PK
      varchar ad UK
      varchar klasor_adi
      bool aktif }
    kurallar { int id PK
      int kategori_id FK "karantinada boş"
      varchar ad
      enum tur "Uzanti, Boyut, Yas"
      enum islem "Tasi, Karantina"
      bigint esik_deger "bayt veya gün"
      int oncelik
      bool aktif }
    kural_uzantilari { int kural_id PK
      varchar uzanti PK }
    taramalar { int id PK
      varchar klasor_yolu
      datetime tarih
      enum durum }
    dosya_islemleri { int id PK
      int tarama_id FK
      int kural_id FK
      enum islem
      varchar kaynak_yol
      varchar hedef_yol
      bigint boyut_bayt
      datetime son_degisiklik
      enum durum
      varchar hata_mesaji }
```
Kurallar ve kategoriler silinmez, pasife alınır; böylece geçmiş kayıtları bozulmaz. Bir kural değiştirilince yeni sürümü eklenir, eski sürümü pasif olarak saklanır; geçmişteki işlem hangi kuralla yapıldıysa onu gösterir. Eşleşen dosya yoksa tarama kaydedilmez.

## 8. Ekranlar
```
+------------------------------------------------------------------+
| Masaüstü Temizleyici   [Kurallar] [Kategoriler] [Geçmiş] [Karantina] |
| Klasör: C:\Ornek\Masaustu                  [Seç...]  [Tara]       |
|------------------------------------------------------------------|
| [x] tatil.jpg      2,1 MB   Taşı       Fotoğraflar   Fotoğraf kuralı |
| [x] dogumgunu.mp4  84 MB    Taşı       Videolar      Video kuralı    |
| [ ] kurulum.exe    60 MB    Karantina  _Karantina    Eski kurulumlar |
|------------------------------------------------------------------|
| 2 dosya seçili, 86,1 MB                     [Vazgeç]  [Uygula]    |
+------------------------------------------------------------------+
```
- **Kurallar / Kategoriler:** listele, ekle, güncelle, pasife al, ara
- **Geçmiş:** tarih, durum ve uzantıya göre filtrele; ayrıntıyı gör; geri al
- **Karantina:** bekleyen dosyaları gör, Geri Dönüşüm Kutusu'na gönder

## 9. Denenecek senaryolar
Sonuçlar: [Senaryolar.md](Senaryolar.md)

| No | Senaryo | Beklenen |
|---|---|---|
| S1 | Fotoğraf ve video içeren klasörü tarayıp uygula | Dosyalar doğru klasörlere gider, geçmişte görünür |
| S2 | `C:\Windows` klasörünü seç | Uyarı çıkar, tarama başlamaz (K1) |
| S3 | `.jpg` için ikinci etkin uzantı kuralı ekle | Reddedilir, ilk kural değişmez (K5) |
| S4 | Hedefte aynı adlı dosya varken uygula | İkisi de korunur, yenisine `(1)` eklenir (K4) |
| S5 | Uygulanan taramayı geri al, sonra tekrar dene | İlki başarılı, ikincisi reddedilir (K3) |
| S6 | Önizlemeden sonra bir dosyayı elle sil, uygula | O dosya başarısız, diğerleri taşınır (K7) |
| S7 | Etkin kuralı olan kategoriyi pasife al | Reddedilir (K6) |
| S8 | Kural ekle, uygulamayı kapatıp aç | Kural listede durur (kalıcılık) |

## 10. Teknik kararlar
- .NET 10 (`net10.0-windows`), Windows Forms, `MySqlConnector`, testlerde xUnit.
- .NET 10 projesini açmak için Visual Studio 2026 gerekir. Derste Visual Studio 2022 kullanılıyorsa hedef sürüm kodlamadan önce .NET 8 yapılır.
- Bağlantı bilgisi `appsettings.Local.json` dosyasından okunur ve depoya girmez. Depoda değerleri boş `appsettings.example.json` bulunur.
- Dosya yolları kullanıcı adını içerebilir. Sunumda, videoda ve örnek veride yalnızca `C:\Ornek\Masaustu` kullanılır.
