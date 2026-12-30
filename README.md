# Masaüstü Temizleyici - Otomatik Dosya Düzenleme Sistemi

Masaüstü veya İndirilenler gibi dolan klasörleri, kullanıcının belirlediği kurallarla düzenleyen Windows masaüstü uygulaması.
Fotoğraf, video ve belgeler kendi klasörlerine toplanır, gereksiz dosyalar ayrılır. İşlemler onaydan sonra yapılır ve geri alınabilir.

**Ders:** IYZ2209 Nesne Yönelimli Programlama, 2026-2027 Güz
**Grup:** G27 (Berat Zahid Karataş, Muhammed Ünlü)
**Proje panosu:** [G27 Masaüstü Temizleyici](https://github.com/users/beratkaratas253-max/projects/1)
**Durum:** v1.0. Tarama, düzenleme, geri alma, kural, kategori, karantina ve geçmiş ekranları çalışıyor.

## Teknolojiler
- C#, .NET 10, Windows Forms
- MySQL 8.4 (en az 8.0.16)
- MySqlConnector 3.1.0, testlerde xUnit 2.9.3

## Belgeler
- [Tasarım](docs/Tasarim.md)
- [Proje raporu](docs/Proje_Raporu.pdf)
- [Kullanım senaryoları ve sonuçları](docs/Senaryolar.md)
- [İş paketleri](docs/Is_Paketleri.md)

## Kurulum
1. .NET 10 SDK ve MySQL Server kurun. Projeyi Visual Studio ile açacaksanız 2026 sürümü gerekir.
2. MySQL'de boş bir veritabanı oluşturun:
   ```sql
   CREATE DATABASE masaustu_temizleyici CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci;
   ```
3. Bu veritabanı seçiliyken sırayla `database/01_tablolar.sql` ve `database/02_ornek_veri.sql` betiklerini çalıştırın.
4. `src/MasaustuTemizleyici.UI/appsettings.example.json` dosyasını aynı klasöre `appsettings.Local.json` adıyla kopyalayın.
   `Server`, `Port`, `Database`, `User ID` ve `Password` değerlerini doldurun. Bölüm sunucusuna kampüs dışından bağlanırken önce üniversitenin VPN'ini açın. Bu dosya Git'e girmez.
5. Programı başlatın:
   ```
   dotnet run --project src/MasaustuTemizleyici.UI
   ```

## Kullanım
1. **Seç...** ile düzenlenecek klasörü seçin, **Tara**'ya basın.
2. Listeyi inceleyin, istemediğiniz dosyanın işaretini kaldırın.
3. **Uygula**'ya basıp onaylayın. Dosyalar seçilen klasörün içindeki kategori klasörlerine taşınır.
4. Vazgeçerseniz **Son işlemi geri al** dosyaları eski yerine koyar. Program kapatılıp açılsa da çalışır.
5. Üstteki menüden **Kurallar** ve **Kategoriler** ekranlarını açıp kendi düzeninizi kurabilirsiniz.
   Kayıtlar yok edilmez, pasife alınır.
6. **Karantina** ekranında gereksiz dosyaları seçip Geri Dönüşüm Kutusu'na gönderin. Program hiçbir dosyayı kalıcı silmez.
7. **Geçmiş** ekranında eski işlemleri tarih, durum ve uzantıya göre süzün, dosya ayrıntılarını görün veya geri alın.

Denemek için sahte dosyalarla örnek bir klasör hazırlanabilir:
```
powershell -ExecutionPolicy Bypass -File tools/OrnekKlasorOlustur.ps1
```

## Testler
`dotnet test` komutuyla çalışır. MySQL testleri, `appsettings.Local.json` içindeki `ConnectionStrings` bölümünde
adı `_test` ile biten bir veritabanına giden `Test` bağlantısı varsa çalışır, yoksa atlanır.
Bu veritabanının tabloları her çalıştırmada baştan kurulur.
