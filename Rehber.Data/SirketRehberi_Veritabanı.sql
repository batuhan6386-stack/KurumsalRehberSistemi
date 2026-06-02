USE master;
GO
ALTER DATABASE SirketRehberiDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO
DROP DATABASE SirketRehberiDB;
GO

CREATE DATABASE SirketRehberiDB;
GO

USE SirketRehberiDB;
GO

CREATE TABLE Sehirler (
    SehirID INT PRIMARY KEY IDENTITY(1,1),
    SehirAdi NVARCHAR(50) NOT NULL
);

CREATE TABLE Departmanlar (
    DepartmanID INT PRIMARY KEY IDENTITY(1,1),
    DepartmanAdi NVARCHAR(50) NOT NULL
);

CREATE TABLE Unvanlar (
    UnvanID INT PRIMARY KEY IDENTITY(1,1),
    UnvanAdi NVARCHAR(50) NOT NULL
);

CREATE TABLE Sirketler (
    SirketID INT PRIMARY KEY IDENTITY(1,1),
    SirketAdi NVARCHAR(100) NOT NULL,
    VergiNo NVARCHAR(11) NULL
);

CREATE TABLE Kategoriler (
    KategoriID INT PRIMARY KEY IDENTITY(1,1),
    KategoriAdi NVARCHAR(50) NOT NULL
);

CREATE TABLE Kisiler (
    KisiID INT PRIMARY KEY IDENTITY(1,1),
    Ad NVARCHAR(50) NOT NULL,
    Soyad NVARCHAR(50) NOT NULL,
    TCNo NVARCHAR(11) NOT NULL,
    SirketID INT FOREIGN KEY REFERENCES Sirketler(SirketID),
    DepartmanID INT FOREIGN KEY REFERENCES Departmanlar(DepartmanID),
    UnvanID INT FOREIGN KEY REFERENCES Unvanlar(UnvanID),
    SehirID INT FOREIGN KEY REFERENCES Sehirler(SehirID)
);

CREATE TABLE IletisimBilgileri (
    IletisimID INT PRIMARY KEY IDENTITY(1,1),
    KisiID INT FOREIGN KEY REFERENCES Kisiler(KisiID) ON DELETE CASCADE,
    TelefonNo NVARCHAR(15) NOT NULL,
    Eposta NVARCHAR(100) NULL,
    AdresDetay NVARCHAR(250) NULL
);

CREATE TABLE Gruplar (
    GroupID INT PRIMARY KEY IDENTITY(1,1),
    GrupAdi NVARCHAR(50) NOT NULL,
    Aciklama NVARCHAR(150) NULL
);

CREATE TABLE KisiGruplari (
    KisiID INT FOREIGN KEY REFERENCES Kisiler(KisiID) ON DELETE CASCADE,
    GroupID INT FOREIGN KEY REFERENCES Gruplar(GroupID) ON DELETE CASCADE,
    PRIMARY KEY (KisiID, GroupID)
);

CREATE TABLE IslemLoglari (
    LogID INT PRIMARY KEY IDENTITY(1,1),
    IslemTarihi DATETIME DEFAULT GETDATE(),
    Aciklama NVARCHAR(250) NOT NULL,
    IslemYapanKullanici NVARCHAR(50) DEFAULT 'Sistem'
);
GO

INSERT INTO Sehirler (SehirAdi) VALUES 
('Ankara'), ('Ýstanbul'), ('Ýzmir'), ('Bursa'), ('Antalya'), ('Adana'), ('Konya'), ('Gaziantep'), ('Eskiþehir'), ('Trabzon');

INSERT INTO Departmanlar (DepartmanAdi) VALUES 
('Yazýlým Geliþtirme'), ('Ýnsan Kaynaklarý'), ('Pazarlama'), ('Finans'), ('Satýþ'), ('Bilgi Ýþlem'), ('Lojistik'), ('Hukuk'), ('Ar-Ge'), ('Yönetim');

INSERT INTO Unvanlar (UnvanAdi) VALUES 
('Mühendis'), ('Uzman'), ('Stajyer'), ('Müdür'), ('Direktör'), ('Analist'), ('Asistan'), ('Danýþman'), ('Teknisyen'), ('Baþkan');

INSERT INTO Sirketler (SirketAdi, VergiNo) VALUES 
('Tekno Yazýlým A.Þ.', '12345678901'), ('Alfa Lojistik', '12345678902'), ('Beta Finans', '12345678903'), ('Giga Teknoloji', '12345678904'), ('Doða Enerji', '12345678905'), ('Zirve Ýnþaat', '12345678906'), ('Odaþ Pazarlama', '12345678907'), ('Nova Hukuk', '12345678908'), ('Pusula Ar-Ge', '12345678909'), ('Merkez Holding', '12345678910');

INSERT INTO Kategoriler (KategoriAdi) VALUES 
('Ýþ Dünyasý'), ('Aile'), ('Yakýn Arkadaþlar'), ('Üniversite'), ('Müþteriler'), ('Tedarikçiler'), ('Yöneticiler'), ('Eski Çalýþanlar'), ('Sosyal Kulüp'), ('Diðer');

INSERT INTO Kisiler (Ad, Soyad, TCNo, SirketID, DepartmanID, UnvanID, SehirID) VALUES 
('Ahmet', 'Yýlmaz', '11111111111', 1, 1, 1, 1),
('Mehmet', 'Kaya', '22222222222', 2, 2, 2, 2),
('Ayþe', 'Demir', '33333333333', 3, 3, 3, 3),
('Fatma', 'Çelik', '44444444444', 4, 4, 4, 4),
('Ali', 'Þahin', '55555555555', 5, 5, 5, 5),
('Veli', 'Yýldýz', '66666666666', 6, 6, 6, 6),
('Zeynep', 'Öztürk', '77777777777', 7, 7, 7, 7),
('Murat', 'Aydýn', '88888888888', 8, 8, 8, 8),
('Aslý', 'Arslan', '99999999999', 9, 9, 9, 9),
('Can', 'Bulut', '10101010101', 10, 10, 10, 10);

INSERT INTO IletisimBilgileri (KisiID, TelefonNo, Eposta, AdresDetay) VALUES 
(1, '05551112233', 'ahmet@mail.com', 'Kýzýlay/Ankara'),
(2, '05552223344', 'mehmet@mail.com', 'Kadýköy/Ýstanbul'),
(3, '05553334455', 'ayse@mail.com', 'Bornova/Ýzmir'),
(4, '05554445566', 'fatma@mail.com', 'Nilüfer/Bursa'),
(5, '05555556677', 'ali@mail.com', 'Muratpaþa/Antalya'),
(6, '05556667788', 'veli@mail.com', 'Seyhan/Adana'),
(7, '05557778899', 'zeynep@mail.com', 'Selçuklu/Konya'),
(8, '05558889900', 'murat@mail.com', 'Þahinbey/Gaziantep'),
(9, '05559990011', 'asli@mail.com', 'Odunpazarý/Eskiþehir'),
(10, '05550001122', 'can@mail.com', 'Ortahisar/Trabzon');

INSERT INTO Gruplar (GrupAdi, Aciklama) VALUES 
('Yapay Zeka Ekibi', 'AI Projesi geliþtirenler'), ('ÝK Duyuru', 'Tüm þirket personeli duyuru grubu'), ('Satýþ Hedefleri', 'Aylýk kota takip grubu'), ('Yýlsonu Bütçe', 'Finans ekibi planlama grubu'), ('Hukuk Kurulu', 'Sözleþme inceleme grubu'), ('Lojistik Operasyon', 'Sevkiyat takip sorumlularý'), ('Sosyal Sorumluluk', 'Gönüllü faaliyet ekibi'), ('Tiyatro Kulübü', 'Þirket tiyatro topluluðu'), ('Ar-Ge Ýnovasyon', 'Yeni fikirler tartýþma grubu'), ('Yönetim Kurulu', 'Stratejik kararlar grubu');

INSERT INTO KisiGruplari (KisiID, GroupID) VALUES 
(1, 1), (2, 2), (3, 3), (4, 4), (5, 5), (6, 6), (7, 7), (8, 8), (9, 9), (10, 10);

INSERT INTO IslemLoglari (Aciklama) VALUES 
('Sistem baþarýyla kuruldu.'), ('Ýlk þehir verileri yüklendi.'), ('Departman tanýmlamalarý yapýldý.'), ('Unvanlar veritabanýna iþlendi.'), ('Þirket kayýtlarý aktarýldý.'), ('Kategori listesi oluþturuldu.'), ('Örnek rehber kiþileri eklendi.'), ('Ýletiþim datalarý senkronize edildi.'), ('Özel çalýþma gruplarý tanýmlandý.'), ('Ýliþkisel haritalama tamamlandý.');
GO