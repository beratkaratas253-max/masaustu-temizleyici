-- Masaüstü Temizleyici: başlangıç kategorileri ve kuralları. Kişisel bilgi içermez.
-- 01_tablolar.sql dosyasından sonra, boş tablolarda bir kez çalıştırın.

SET NAMES utf8mb4;
START TRANSACTION;

INSERT INTO kategoriler (id, ad, klasor_adi) VALUES
    (1, 'Fotoğraf', 'Fotograflar'),
    (2, 'Video', 'Videolar'),
    (3, 'Belge', 'Belgeler');

INSERT INTO kurallar (id, kategori_id, ad, tur, islem, esik_deger, oncelik) VALUES
    (1, NULL, 'Yarım kalan ve geçici dosyalar', 'Uzanti', 'Karantina', NULL, 1),
    (2, NULL, '30 günden eski kurulumlar', 'Yas', 'Karantina', 30, 2),
    (3, 1, 'Fotoğraflar', 'Uzanti', 'Tasi', NULL, 3),
    (4, 2, 'Videolar', 'Uzanti', 'Tasi', NULL, 4),
    (5, 3, 'Belgeler', 'Uzanti', 'Tasi', NULL, 5);

INSERT INTO kural_uzantilari (kural_id, uzanti) VALUES
    (1, '.tmp'), (1, '.crdownload'),
    (2, '.exe'), (2, '.msi'),
    (3, '.jpg'), (3, '.jpeg'), (3, '.png'), (3, '.gif'), (3, '.webp'), (3, '.heic'),
    (4, '.mp4'), (4, '.mov'), (4, '.mkv'), (4, '.avi'),
    (5, '.pdf'), (5, '.docx'), (5, '.xlsx'), (5, '.pptx'), (5, '.txt');

COMMIT;
