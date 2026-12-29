# İş Paketleri

Durum: **taslak**. Muhammed'in onayı alınmadan kesinleşmez. Her satır bir GitHub issue'su olur.
Herkes kendi paketinin ekranını, kuralını ve veri erişimini birlikte geliştirir; kendi hesabıyla commit ve PR açar, diğeri inceler.

| No | Paket | Sorumlu | Hedef | Kabul ölçütü | Bağlı olduğu |
|---|---|---|---|---|---|
| 1 | Depo, pano, README taslağı ve `.gitignore` | Berat | 30 Aralık Çarşamba, sabah | İki üye de push yapabiliyor, pano dört sütunlu ve herkese açık | - |
| 2 | Beş projeli çözüm, durumlar ve ortak arayüzler | Berat | 30 Aralık Çarşamba, öğleden sonra | Çözüm hatasız derleniyor, katman başvuruları tasarıma uygun | 1 |
| 3 | MySQL şema ve örnek veri betikleri | Muhammed | 30 Aralık Çarşamba, öğleden sonra | Boş veritabanında hatasız çalışıyor, kişisel bilgi içermiyor | 1 |
| 4 | Kural sınıfları (`UzantiKurali`, `BoyutKurali`, `YasKurali`) | Muhammed | 30 Aralık Çarşamba, akşam | Her tür eşleşen ve eşleşmeyen dosyayla test edildi | 2 |
| 5 | Klasör tarama ve önizleme ekranı (K1, K8) | Berat | 30 Aralık Çarşamba, akşam | Yasak klasör reddediliyor, gizli dosya ve kısayol listelenmiyor | 2 |
| 6 | Kategori yönetimi: ekran, servis, MySQL (K6) | Muhammed | 31 Aralık Perşembe | Ekle, güncelle, pasife al çalışıyor; kuralı olan kategori korunuyor | 3 |
| 7 | Onaylama ve dosyaları uygulama (K2, K4, K7) | Berat | 31 Aralık Perşembe | Aynı ad üzerine yazmıyor, onaysız uygulama reddediliyor | 5 |
| 8 | Kural yönetimi: ekran, servis, MySQL (K5) | Muhammed | 1 Ocak Cuma | Aynı uzantı ikinci kez eklenemiyor, arama çalışıyor | 4, 6 |
| 9 | Taramaları MySQL'e kaydetme ve geri alma (K3) | Berat | 1 Ocak Cuma | Kapat-aç sonrası kayıt duruyor, ikinci geri alma reddediliyor | 3, 7 |
| 10 | Karantina ekranı ve Geri Dönüşüm Kutusu | Berat | 2 Ocak Cumartesi, öğlen | Boşaltılan dosya Geri Dönüşüm Kutusu'nda görünüyor | 9 |
| 11 | Geçmiş ekranı ve filtreler | Muhammed | 2 Ocak Cumartesi, öğlen | Tarih, durum ve uzantı filtresi doğru sonuç veriyor | 9 |
| 12 | Senaryolar: S1, S2, S4, S5, S6 | Berat | 2 Ocak Cumartesi | Gerçekleşen sonuç ve veritabanı durumu yazıldı | 10 |
| 13 | Senaryolar: S3, S7, S8, README tamamlama ve temiz kurulum denemesi | Muhammed | 2 Ocak Cumartesi | README adımlarıyla sıfırdan kuruldu | 8, 11 |
| 14 | Rapor ve şemalar | İkisi, kendi bölümünü yazar | 2 Ocak Cumartesi, akşam | `docs/Proje_Raporu.pdf` depoda, yapay zekâ kullanımı belirtildi | 12, 13 |
| 15 | Tanıtım videosu, `v1.0-final` etiketi, UKEY PDF'i | Berat | 3 Ocak Pazar, **10.00** | Video en fazla 90 sn ve 25 MB; hepsi gizli pencerede açılıyor | 14 |

Son teslim 3 Ocak Pazar 12.00; iki saatlik pay sorun çıkarsa diye bırakıldı.
"Haftalık ilerleme" adlı ayrı bir issue açılır, her akşam kısa durum yazılır.

**Süre yetmezse çıkarma sırası:** önce `BoyutKurali`, sonra karantina ekranındaki listeleme. Geri alma, MySQL ve sekiz senaryo çıkarılmaz.
**Sunucu bilgisi gelmezse:** ekranlar ve servisler bellekteki örnek kayıtlarla ilerler; 3, 6, 8 ve 9 yerel MySQL ile tamamlanır.
