-- ============================================================================
-- VERİTABANI II - STAJ TAKİP SİSTEMİ KURULUM VE UYGULAMA SCRIPTİ
-- Veritabanı Adı : StajTakipDB
-- Açıklama       : Boş bir SQL Server sunucusunda baştan sona hatasız
--                  çalışacak şekilde hazırlanmıştır.
-- ============================================================================

-- ============================================================================
-- GÖREV 1: VERİTABANI VE TABLO TASARIMI
-- ============================================================================

-- Veritabanı zaten varsa temiz kurulum için kaldırıp yeniden oluşturmak isterseniz
-- aşağıdaki 3 satırın yorum işaretini kaldırabilirsiniz.
-- USE master;
-- GO
-- DROP DATABASE IF EXISTS StajTakipDB;
-- GO

CREATE DATABASE StajTakipDB;
GO

USE StajTakipDB;
GO

-- 1. Bölümler tablosu
CREATE TABLE Bolumler (
    BolumID INT IDENTITY(1,1) PRIMARY KEY,
    BolumAdi NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- 2. Danışmanlar tablosu (Bolumler tablosuna bağlı)
CREATE TABLE Danismanlar (
    DanismanID INT IDENTITY(1,1) PRIMARY KEY,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    BolumID INT NOT NULL FOREIGN KEY REFERENCES Bolumler(BolumID),
    Eposta NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- 3. Öğrenciler tablosu (Bolumler tablosuna bağlı)
CREATE TABLE Ogrenciler (
    OgrenciID INT IDENTITY(1,1) PRIMARY KEY,
    OgrenciNo CHAR(10) NOT NULL UNIQUE,
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    BolumID INT NOT NULL FOREIGN KEY REFERENCES Bolumler(BolumID),
    KayitTarihi DATE NOT NULL DEFAULT GETDATE()
);
GO

-- 4. Firmalar tablosu
CREATE TABLE Firmalar (
    FirmaID INT IDENTITY(1,1) PRIMARY KEY,
    FirmaAdi NVARCHAR(100) NOT NULL,
    Sehir NVARCHAR(50) NOT NULL,
    Kontenjan INT NOT NULL DEFAULT 0 CHECK (Kontenjan >= 0),
    AktifMi BIT NOT NULL DEFAULT 1
);
GO

-- 5. Stajlar tablosu (Ogrenciler, Firmalar ve Danismanlar tablolarına bağlı)
CREATE TABLE Stajlar (
    StajID INT IDENTITY(1,1) PRIMARY KEY,
    OgrenciID INT NOT NULL FOREIGN KEY REFERENCES Ogrenciler(OgrenciID),
    FirmaID INT NOT NULL FOREIGN KEY REFERENCES Firmalar(FirmaID),
    DanismanID INT NOT NULL FOREIGN KEY REFERENCES Danismanlar(DanismanID),
    BaslangicTarihi DATE NOT NULL,
    BitisTarihi DATE NOT NULL,
    Durum NVARCHAR(20) NOT NULL DEFAULT N'Başvuruldu',
    BasvuruTarihi DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Staj kuralı 1: Staj süresi en az 28 gün olmalıdır
ALTER TABLE Stajlar
ADD CONSTRAINT CK_Stajlar_Sure
CHECK (DATEDIFF(DAY, BaslangicTarihi, BitisTarihi) >= 28);
GO

-- Staj kuralı 2: Durum yalnızca dört izinli değerden birini alabilir
ALTER TABLE Stajlar
ADD CONSTRAINT CK_Stajlar_Durum
CHECK (Durum IN (
    N'Başvuruldu',
    N'Onaylandı',
    N'Reddedildi',
    N'Tamamlandı'
));
GO

-- Staj kuralı 3: Bir öğrencinin aynı anda yalnızca bir aktif stajı olabilir
-- (Aktif staj = Başvuruldu veya Onaylandı)
CREATE UNIQUE INDEX UX_Stajlar_AktifOgrenci
ON Stajlar(OgrenciID)
WHERE Durum IN (N'Başvuruldu', N'Onaylandı');
GO

-- 6. Staj Günlükleri tablosu (Stajlar tablosuna bağlı)
-- Aynı stajda aynı güne iki günlük girilmesini UQ_StajGunlukleri_Staj_Tarih engeller
CREATE TABLE StajGunlukleri (
    GunlukID INT IDENTITY(1,1) PRIMARY KEY,
    StajID INT NOT NULL FOREIGN KEY REFERENCES Stajlar(StajID),
    Tarih DATE NOT NULL,
    Aciklama NVARCHAR(500) NOT NULL,
    DanismanOnayi BIT NOT NULL DEFAULT 0,
    CONSTRAINT UQ_StajGunlukleri_Staj_Tarih UNIQUE (StajID, Tarih)
);
GO

-- ============================================================================
-- GÖREV 2: ÖRNEK VERİ GİRİŞİ
-- ============================================================================

-- Bölümler (en az 4 bölüm)
INSERT INTO Bolumler (BolumAdi)
VALUES
    (N'Bilgisayar Mühendisliği'),
    (N'Elektrik Elektronik Mühendisliği'),
    (N'Makine Mühendisliği'),
    (N'İşletme');
GO

-- Danışmanlar (en az 4 danışman; İşletme bölümünün danışmanı yok)
INSERT INTO Danismanlar (Ad, Soyad, BolumID, Eposta)
VALUES
    (N'Ahmet',  N'Yılmaz', 1, N'ahmet.yilmaz@universite.edu.tr'),
    (N'Mehmet', N'Demir',  1, N'mehmet.demir@universite.edu.tr'),
    (N'Ayşe',   N'Kaya',   2, N'ayse.kaya@universite.edu.tr'),
    (N'Fatma',  N'Çelik',  3, N'fatma.celik@universite.edu.tr');
GO

-- Öğrenciler (7 öğrenci; 6 numaralı Deniz Koç'un bölümünde danışman yok ve hiç stajı yok)
INSERT INTO Ogrenciler (OgrenciNo, Ad, Soyad, BolumID)
VALUES
    ('2024000001', N'Burak',  N'Öztürk', 1),
    ('2024000002', N'Zeynep', N'Arslan', 2),
    ('2024000003', N'Emre',   N'Şahin',  3),
    ('2024000004', N'Elif',   N'Yıldız', 1),
    ('2024000005', N'Mert',   N'Aydın',  2),
    ('2024000006', N'Deniz',  N'Koç',    4),
    ('2024000007', N'Selin',  N'Kaya',   2);
GO

-- Firmalar (en az 5 firma; kontenjanlar 1-4 arasında)
INSERT INTO Firmalar (FirmaAdi, Sehir, Kontenjan, AktifMi)
VALUES
    (N'Tekno Yazılım A.Ş.',  N'İstanbul', 3, 1),
    (N'ABC Elektronik',      N'Ankara',   2, 1),
    (N'İnovasyon Teknoloji', N'İzmir',    4, 1),
    (N'Makine Sanayi Ltd.',  N'Bursa',    1, 1),
    (N'Bilgi Sistemleri A.Ş.', N'Mersin', 3, 1);
GO

-- Stajlar (4 durumun her birinden en az 1 kayıt; 6 numaralı öğrencinin stajı yok)
INSERT INTO Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum)
VALUES
    (1, 1, 1, '2026-01-05', '2026-02-10', N'Başvuruldu'),
    (2, 2, 3, '2026-01-10', '2026-02-15', N'Onaylandı'),
    (3, 3, 4, '2026-02-01', '2026-03-10', N'Reddedildi'),
    (4, 4, 2, '2026-01-15', '2026-02-20', N'Tamamlandı'),
    (5, 5, 3, '2026-02-05', '2026-03-15', N'Başvuruldu'),
    (7, 2, 3, '2026-01-12', '2026-02-18', N'Onaylandı');
GO

-- Aktif stajlar (Başvuruldu ve Onaylandı) kadar ilgili firmaların kontenjanını düşür
UPDATE Firmalar SET Kontenjan = Kontenjan - 1 WHERE FirmaID IN (1, 5);
UPDATE Firmalar SET Kontenjan = Kontenjan - 2 WHERE FirmaID = 2;
GO

-- Staj günlükleri (en az 4 kayıt, en az 1 tanesi onaylı)
INSERT INTO StajGunlukleri (StajID, Tarih, Aciklama, DanismanOnayi)
VALUES
    (1, '2026-01-05', N'İşletmenin veritabanı yapısı incelendi.', 1),
    (1, '2026-01-06', N'SQL tabloları ve ilişkileri oluşturuldu.', 0),
    (2, '2026-01-10', N'Elektronik devre tasarımları incelendi.', 1),
    (5, '2026-02-05', N'Yazılım geliştirme süreçleri gözlemlendi.', 0);
GO

-- Görev 2 - Hata Kontrolleri (Script'in kesilmemesi için TRY...CATCH içinde)
PRINT N'--- GÖREV 2: KISITLAMA TESTLERİ ---';

-- Test 1: 28 günden kısa staj süresi (CK_Stajlar_Sure hatası beklenir)
BEGIN TRY
    INSERT INTO Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum)
    VALUES (6, 1, 1, '2026-04-01', '2026-04-20', N'Başvuruldu');
END TRY
BEGIN CATCH
    PRINT N'Test 1 (28 günden kısa) beklenen hata: ' + ERROR_MESSAGE();
END CATCH;

-- Test 2: Geçersiz durum değeri (CK_Stajlar_Durum hatası beklenir)
BEGIN TRY
    INSERT INTO Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum)
    VALUES (6, 1, 1, '2026-04-01', '2026-05-10', N'Beklemede');
END TRY
BEGIN CATCH
    PRINT N'Test 2 (Geçersiz durum) beklenen hata: ' + ERROR_MESSAGE();
END CATCH;

-- Test 3: Aynı öğrencide ikinci aktif staj (UX_Stajlar_AktifOgrenci hatası beklenir)
BEGIN TRY
    INSERT INTO Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum)
    VALUES (1, 3, 1, '2026-04-01', '2026-05-10', N'Onaylandı');
END TRY
BEGIN CATCH
    PRINT N'Test 3 (Çift aktif staj) beklenen hata: ' + ERROR_MESSAGE();
END CATCH;
GO

-- ============================================================================
-- GÖREV 3: T-SQL SORGULAMA İŞLEMLERİ
-- ============================================================================

-- 3.1 Tüm stajların ayrıntısı; başlangıç tarihine göre sıralı
SELECT
    O.OgrenciNo,
    O.Ad + ' ' + O.Soyad AS OgrenciAdSoyad,
    F.FirmaAdi,
    D.Ad + ' ' + D.Soyad AS DanismanAdSoyad,
    S.BaslangicTarihi,
    S.BitisTarihi,
    DATEDIFF(DAY, S.BaslangicTarihi, S.BitisTarihi) AS SureGun,
    S.Durum
FROM Stajlar AS S
INNER JOIN Ogrenciler O ON O.OgrenciID = S.OgrenciID
INNER JOIN Firmalar F ON F.FirmaID = S.FirmaID
INNER JOIN Danismanlar D ON D.DanismanID = S.DanismanID
ORDER BY S.BaslangicTarihi;
GO

-- 3.2 Bölümlere göre toplam staj sayısı ve onaylı staj sayısı (stajı olmayan bölüm 0 ile görünür)
SELECT
    B.BolumAdi,
    COUNT(S.StajID) AS ToplamStaj,
    COUNT(CASE WHEN S.Durum = N'Onaylandı' THEN 1 END) AS OnayliStaj
FROM Bolumler AS B
LEFT JOIN Ogrenciler AS O ON O.BolumID = B.BolumID
LEFT JOIN Stajlar AS S ON S.OgrenciID = O.OgrenciID
GROUP BY B.BolumAdi;
GO

-- 3.3 En az 2 aktif stajyeri olan firmalar
SELECT
    F.FirmaAdi,
    F.Sehir,
    F.Kontenjan - COUNT(S.StajID) AS KalanKontenjan,
    COUNT(S.StajID) AS AktifStajyer
FROM Firmalar AS F
INNER JOIN Stajlar S ON S.FirmaID = F.FirmaID AND S.Durum = N'Onaylandı'
GROUP BY F.FirmaAdi, F.Sehir, F.Kontenjan
HAVING COUNT(S.StajID) >= 2;
GO

-- 3.4 Hiç staj kaydı olmayan öğrenciler (NOT EXISTS)
SELECT
    O.OgrenciNo,
    O.Ad,
    O.Soyad
FROM Ogrenciler O
WHERE NOT EXISTS (
    SELECT 1
    FROM Stajlar S
    WHERE S.OgrenciID = O.OgrenciID
);
GO

-- 3.5 Durumu Onaylandı olan stajlar için öğrenci ad-soyad ve bitişine kaç gün kaldığı
SELECT
    O.Ad + ' ' + O.Soyad AS OgrenciAdSoyad,
    DATEDIFF(DAY, GETDATE(), S.BitisTarihi) AS KalanGun
FROM Ogrenciler O
INNER JOIN Stajlar S ON S.OgrenciID = O.OgrenciID
WHERE S.Durum = N'Onaylandı';
GO

-- ============================================================================
-- GÖREV 4: VIEW VE FONKSİYON
-- ============================================================================

-- 4.1 Aktif stajları (Başvuruldu veya Onaylandı) listeleyen View
CREATE VIEW vw_AktifStajlar
AS
SELECT
    S.StajID,
    O.OgrenciNo,
    O.Ad + ' ' + O.Soyad AS OgrenciAdSoyad,
    B.BolumAdi,
    F.FirmaAdi,
    F.Sehir,
    D.Ad + ' ' + D.Soyad AS DanismanAdSoyad,
    S.BaslangicTarihi,
    S.BitisTarihi,
    S.Durum
FROM Stajlar S
INNER JOIN Ogrenciler O ON O.OgrenciID = S.OgrenciID
INNER JOIN Firmalar F ON F.FirmaID = S.FirmaID
INNER JOIN Bolumler B ON B.BolumID = O.BolumID
INNER JOIN Danismanlar D ON D.DanismanID = S.DanismanID
WHERE S.Durum IN (N'Başvuruldu', N'Onaylandı');
GO

-- View testi
SELECT * FROM vw_AktifStajlar;
GO

-- 4.2 Öğrencinin tüm staj geçmişini döndüren tablo fonksiyonu
CREATE FUNCTION fn_OgrenciStajGecmisi
(
    @OgrenciID INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        S.StajID,
        F.FirmaAdi,
        S.BaslangicTarihi,
        S.BitisTarihi,
        S.Durum
    FROM Stajlar S
    INNER JOIN Firmalar F ON F.FirmaID = S.FirmaID
    WHERE S.OgrenciID = @OgrenciID
);
GO

-- Fonksiyon testleri (en az iki farklı öğrenci için)
SELECT * FROM dbo.fn_OgrenciStajGecmisi(1);
SELECT * FROM dbo.fn_OgrenciStajGecmisi(2);
GO

-- ============================================================================
-- GÖREV 5: STORED PROCEDURE VE İŞ KURALLARI
-- ============================================================================

-- 5.1 Yeni staj başvurusu oluşturan prosedür
CREATE PROCEDURE sp_StajBasvurusuOlustur
    @OgrenciID INT,
    @FirmaID INT,
    @DanismanID INT,
    @BaslangicTarihi DATE,
    @BitisTarihi DATE,
    @YeniStajID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        -- 1. Kontrol: Staj süresi en az 28 gün olmalıdır
        IF @BaslangicTarihi IS NULL OR @BitisTarihi IS NULL OR DATEDIFF(DAY, @BaslangicTarihi, @BitisTarihi) < 28
        BEGIN
            THROW 50015, N'Hata: Staj süresi en az 28 gün olmalıdır!', 1;
        END

        -- 2. Kontrol: Öğrenci veya danışman bulunamadı ya da bölümleri farklı mı?
        DECLARE @OgrenciBolumID INT;
        DECLARE @DanismanBolumID INT;

        SELECT @OgrenciBolumID = BolumID FROM Ogrenciler WHERE OgrenciID = @OgrenciID;
        SELECT @DanismanBolumID = BolumID FROM Danismanlar WHERE DanismanID = @DanismanID;

        IF @OgrenciBolumID IS NULL OR @DanismanBolumID IS NULL OR @OgrenciBolumID <> @DanismanBolumID
        BEGIN
            THROW 50010, N'Hata: Öğrenci veya danışman geçersiz ya da bölümleri uyuşmuyor!', 1;
        END

        -- Kayıt ekleme ve kontenjan düşürme işlemlerini tek transaction olarak başlat
        BEGIN TRANSACTION;

        -- Eşzamanlı başvurulara karşı satır kilidi (UPDLOCK, HOLDLOCK)
        DECLARE @AktifMi BIT;
        DECLARE @Kontenjan INT;

        SELECT
            @AktifMi = AktifMi,
            @Kontenjan = Kontenjan
        FROM Firmalar WITH (UPDLOCK, HOLDLOCK)
        WHERE FirmaID = @FirmaID;

        -- 3. Kontrol: Firma bulunamadı mı?
        IF @AktifMi IS NULL
        BEGIN
            THROW 50011, N'Hata: Firma bulunamadı!', 1;
        END

        -- 4. Kontrol: Firma yeni başvuru almıyor mu?
        IF @AktifMi = 0
        BEGIN
            THROW 50012, N'Hata: Firma yeni başvuru kabul etmiyor!', 1;
        END

        -- 5. Kontrol: Firmanın kontenjanı 0 veya altında mı?
        IF @Kontenjan <= 0
        BEGIN
            THROW 50013, N'Hata: Firmanın kontenjanı dolmuştur!', 1;
        END

        -- 6. Kontrol: Öğrencinin zaten aktif bir stajı var mı?
        IF EXISTS (
            SELECT 1
            FROM Stajlar WITH (UPDLOCK, HOLDLOCK)
            WHERE OgrenciID = @OgrenciID
              AND Durum IN (N'Başvuruldu', N'Onaylandı')
        )
        BEGIN
            THROW 50014, N'Hata: Öğrencinin zaten aktif bir stajı var!', 1;
        END

        -- Tüm kontroller geçti: Staj kaydını ekle
        INSERT INTO Stajlar (OgrenciID, FirmaID, DanismanID, BaslangicTarihi, BitisTarihi, Durum)
        VALUES (@OgrenciID, @FirmaID, @DanismanID, @BaslangicTarihi, @BitisTarihi, N'Başvuruldu');

        -- Oluşan StajID değerini OUTPUT parametresine ata
        SET @YeniStajID = SCOPE_IDENTITY();

        -- İlgili firmanın kontenjanını 1 azalt
        UPDATE Firmalar
        SET Kontenjan = Kontenjan - 1
        WHERE FirmaID = @FirmaID;

        COMMIT TRANSACTION;

        PRINT N'Staj başvurusu başarıyla oluşturuldu.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        -- Hatayı yutmadan çağıran tarafa yeniden fırlat
        THROW;
    END CATCH
END;
GO

-- 5.2 Staj durumunu güncelleyen ve gerekirse kontenjanı iade eden prosedür
CREATE PROCEDURE sp_StajDurumGuncelle
    @StajID INT,
    @YeniDurum NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @MevcutDurum NVARCHAR(20);
        DECLARE @FirmaID INT;

        SELECT
            @MevcutDurum = Durum,
            @FirmaID = FirmaID
        FROM Stajlar WITH (UPDLOCK, HOLDLOCK)
        WHERE StajID = @StajID;

        -- Staj kaydı var mı?
        IF @MevcutDurum IS NULL
        BEGIN
            THROW 50020, N'Hata: Staj kaydı bulunamadı!', 1;
        END

        -- İzinli durum geçişleri: Başvuruldu -> Onaylandı/Reddedildi, Onaylandı -> Tamamlandı
        IF NOT (
            (@MevcutDurum = N'Başvuruldu' AND @YeniDurum IN (N'Onaylandı', N'Reddedildi')) OR
            (@MevcutDurum = N'Onaylandı'  AND @YeniDurum = N'Tamamlandı')
        )
        BEGIN
            THROW 50021, N'Hata: Bu durum geçişine izin verilmiyor!', 1;
        END

        UPDATE Stajlar
        SET Durum = @YeniDurum
        WHERE StajID = @StajID;

        -- Yer boşalıyorsa firmanın kontenjanını 1 artır
        IF @YeniDurum IN (N'Reddedildi', N'Tamamlandı')
        BEGIN
            UPDATE Firmalar
            SET Kontenjan = Kontenjan + 1
            WHERE FirmaID = @FirmaID;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO

-- 5.3 Stajları duruma göre filtreleyip listeleyen prosedür
CREATE PROCEDURE sp_StajListele
    @Durum NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        S.StajID,
        O.OgrenciNo,
        O.Ad + ' ' + O.Soyad AS OgrenciAdSoyad,
        F.FirmaAdi,
        D.Ad + ' ' + D.Soyad AS DanismanAdSoyad,
        S.BaslangicTarihi,
        S.BitisTarihi,
        S.Durum
    FROM Stajlar S
    INNER JOIN Ogrenciler O ON O.OgrenciID = S.OgrenciID
    INNER JOIN Danismanlar D ON D.DanismanID = S.DanismanID
    INNER JOIN Firmalar F ON F.FirmaID = S.FirmaID
    WHERE @Durum IS NULL OR S.Durum = @Durum;
END;
GO

-- ============================================================================
-- GÖREV 6: TRIGGER VE LOG TABLOSU
-- ============================================================================

-- Staj durum değişikliklerinin tutulacağı log tablosu
CREATE TABLE StajLog (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    StajID INT FOREIGN KEY REFERENCES Stajlar(StajID),
    EskiDurum NVARCHAR(20),
    YeniDurum NVARCHAR(20),
    DegisimZamani DATETIME NOT NULL DEFAULT GETDATE(),
    Kullanici NVARCHAR(100) NOT NULL DEFAULT SUSER_SNAME()
);
GO

-- Stajlar tablosunda Durum değiştiğinde otomatik log atan trigger
-- (Çok satırlı UPDATE işlemlerinde doğru çalışır, durumu değişmeyenleri loglamaz)
CREATE TRIGGER trg_Stajlar_DurumLog
ON Stajlar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO StajLog (StajID, EskiDurum, YeniDurum)
    SELECT
        i.StajID,
        d.Durum AS EskiDurum,
        i.Durum AS YeniDurum
    FROM inserted AS i
    INNER JOIN deleted AS d ON d.StajID = i.StajID
    WHERE d.Durum <> i.Durum;
END;
GO

-- ============================================================================
-- GÖREV 5 & 6 TEST SENARYOLARI
-- ============================================================================

-- Trigger testi: En az iki farklı durum değişikliği yap ve logları görüntüle
EXEC sp_StajDurumGuncelle @StajID = 1, @YeniDurum = N'Onaylandı';
EXEC sp_StajDurumGuncelle @StajID = 1, @YeniDurum = N'Tamamlandı';
SELECT * FROM StajLog ORDER BY DegisimZamani DESC;
GO

-- sp_StajBasvurusuOlustur testleri (Script'in kesilmemesi için hatalar TRY...CATCH içinde)
PRINT N'--- GÖREV 5: STORED PROCEDURE TESTLERİ ---';

-- 1. Başarılı başvuru (OUTPUT değerini SELECT ile göster)
-- Not: 1 numaralı öğrencinin stajı yukarıda Tamamlandı olduğu için artık yeni başvuru yapabilir.
DECLARE @OlusanID INT;
EXEC sp_StajBasvurusuOlustur
    @OgrenciID = 1,
    @FirmaID = 1,
    @DanismanID = 1,
    @BaslangicTarihi = '2026-07-01',
    @BitisTarihi = '2026-08-05',
    @YeniStajID = @OlusanID OUTPUT;
SELECT @OlusanID AS YeniOlusanStajID;

-- 2. Aynı öğrencinin ikinci kez başvurması (Hata 50014 beklenir)
BEGIN TRY
    DECLARE @HataID2 INT;
    EXEC sp_StajBasvurusuOlustur
        @OgrenciID = 1,
        @FirmaID = 2,
        @DanismanID = 1,
        @BaslangicTarihi = '2026-07-01',
        @BitisTarihi = '2026-08-05',
        @YeniStajID = @HataID2 OUTPUT;
END TRY
BEGIN CATCH
    PRINT N'Senaryo 2 beklenen hata (' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N'): ' + ERROR_MESSAGE();
END CATCH;

-- 3. Danışmanın öğrenciyle farklı bölümden olması (Hata 50010 beklenir)
BEGIN TRY
    DECLARE @HataID3 INT;
    EXEC sp_StajBasvurusuOlustur
        @OgrenciID = 5,
        @FirmaID = 2,
        @DanismanID = 1,
        @BaslangicTarihi = '2026-07-01',
        @BitisTarihi = '2026-08-05',
        @YeniStajID = @HataID3 OUTPUT;
END TRY
BEGIN CATCH
    PRINT N'Senaryo 3 beklenen hata (' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N'): ' + ERROR_MESSAGE();
END CATCH;

-- 4. 28 günden kısa staj süresi (Hata 50015 beklenir)
BEGIN TRY
    DECLARE @HataID4 INT;
    EXEC sp_StajBasvurusuOlustur
        @OgrenciID = 5,
        @FirmaID = 2,
        @DanismanID = 3,
        @BaslangicTarihi = '2026-07-01',
        @BitisTarihi = '2026-07-15',
        @YeniStajID = @HataID4 OUTPUT;
END TRY
BEGIN CATCH
    PRINT N'Senaryo 4 beklenen hata (' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N'): ' + ERROR_MESSAGE();
END CATCH;

-- 5. Kontenjanı dolu bir firmaya başvuru (Hata 50013 beklenir)
-- (Test için geçici olarak 4 numaralı firmanın kontenjanını 0 yapıp dener, sonra eski haline getirir)
DECLARE @EskiKontenjan INT;
SELECT @EskiKontenjan = Kontenjan FROM Firmalar WHERE FirmaID = 4;
UPDATE Firmalar SET Kontenjan = 0 WHERE FirmaID = 4;

BEGIN TRY
    DECLARE @HataID5 INT;
    EXEC sp_StajBasvurusuOlustur
        @OgrenciID = 4,
        @FirmaID = 4,
        @DanismanID = 2,
        @BaslangicTarihi = '2026-07-01',
        @BitisTarihi = '2026-08-05',
        @YeniStajID = @HataID5 OUTPUT;
END TRY
BEGIN CATCH
    PRINT N'Senaryo 5 beklenen hata (' + CAST(ERROR_NUMBER() AS NVARCHAR(10)) + N'): ' + ERROR_MESSAGE();
END CATCH;

UPDATE Firmalar SET Kontenjan = @EskiKontenjan WHERE FirmaID = 4;
GO

-- Son durum kontrolü
SELECT * FROM Stajlar;
SELECT * FROM Firmalar;
SELECT * FROM StajLog ORDER BY DegisimZamani DESC;
GO