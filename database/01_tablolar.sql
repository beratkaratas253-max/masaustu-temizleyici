-- Masaüstü Temizleyici: tabloları oluşturur.
-- Boş bir veritabanı seçiliyken bir kez çalıştırın. MySQL 8.0.16 veya üzeri gerekir.

CREATE TABLE kategoriler (
    id          INT AUTO_INCREMENT PRIMARY KEY,
    ad          VARCHAR(100) NOT NULL,
    klasor_adi  VARCHAR(100) NOT NULL,
    aktif       BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT uq_kategori_ad UNIQUE (ad)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_turkish_ci;

CREATE TABLE kurallar (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    kategori_id  INT NULL COMMENT 'Karantina kurallarında boştur',
    ad           VARCHAR(100) NOT NULL,
    tur          ENUM('Uzanti', 'Boyut', 'Yas') NOT NULL,
    islem        ENUM('Tasi', 'Karantina') NOT NULL,
    esik_deger   BIGINT NULL COMMENT 'Boyut kuralında bayt, yaş kuralında gün',
    oncelik      INT NOT NULL COMMENT 'Küçük olan önce denenir',
    aktif        BOOLEAN NOT NULL DEFAULT TRUE,
    CONSTRAINT fk_kural_kategori FOREIGN KEY (kategori_id) REFERENCES kategoriler (id),
    CONSTRAINT ck_kural_hedef CHECK ((islem = 'Tasi') = (kategori_id IS NOT NULL)),
    CONSTRAINT ck_kural_esik CHECK ((tur = 'Uzanti' AND esik_deger IS NULL) OR (tur <> 'Uzanti' AND esik_deger IS NOT NULL AND esik_deger > 0)),
    CONSTRAINT ck_kural_oncelik CHECK (oncelik >= 1)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_turkish_ci;

-- Bir kuralın birden çok uzantısı olabilir.
CREATE TABLE kural_uzantilari (
    kural_id  INT NOT NULL,
    uzanti    VARCHAR(50) CHARACTER SET utf8mb4 COLLATE utf8mb4_bin NOT NULL,
    PRIMARY KEY (kural_id, uzanti),
    CONSTRAINT fk_uzanti_kural FOREIGN KEY (kural_id) REFERENCES kurallar (id)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_turkish_ci;

CREATE TABLE taramalar (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    klasor_yolu  VARCHAR(1000) NOT NULL,
    tarih        DATETIME(6) NOT NULL,
    durum        ENUM('Onizleme', 'Onaylandi', 'Uygulandi', 'KismenUygulandi', 'GeriAlindi', 'IptalEdildi') NOT NULL,
    INDEX ix_tarama_tarih (tarih)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_turkish_ci;

CREATE TABLE dosya_islemleri (
    id              INT AUTO_INCREMENT PRIMARY KEY,
    tarama_id       INT NOT NULL,
    kural_id        INT NOT NULL,
    islem           ENUM('Tasi', 'Karantina') NOT NULL,
    kaynak_yol      VARCHAR(1000) NOT NULL,
    hedef_yol       VARCHAR(1000) NOT NULL,
    boyut_bayt      BIGINT NOT NULL,
    son_degisiklik  DATETIME(6) NOT NULL,
    durum           ENUM('Bekliyor', 'Haric', 'Basarili', 'Basarisiz', 'GeriAlindi', 'CopeGonderildi') NOT NULL,
    hata_mesaji     VARCHAR(1000) NULL,
    CONSTRAINT fk_islem_tarama FOREIGN KEY (tarama_id) REFERENCES taramalar (id),
    CONSTRAINT fk_islem_kural FOREIGN KEY (kural_id) REFERENCES kurallar (id),
    CONSTRAINT ck_islem_boyut CHECK (boyut_bayt >= 0)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_turkish_ci;
