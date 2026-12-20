using System.Globalization;
using Microsoft.Data.Sqlite;
using VetClinic.Animals.Birds;
using VetClinic.Animals.Mammals;
using VetClinic.Domain;

namespace VetClinic.Data;

public static class DatabaseHelper
{
    // Veritabanı dosyası programın çalıştığı klasörde oluşur (sabit yol yok)
    private static readonly string DbYolu =
        Path.Combine(AppContext.BaseDirectory, "vetclinic.db");

    private const string TarihFormati = "yyyy-MM-dd HH:mm";

    // Tarihler veritabanına hep aynı biçimde yazılır (çakışma kontrolü için önemli)
    public static string TarihYaz(DateTime tarih) =>
        tarih.ToString(TarihFormati, CultureInfo.InvariantCulture);

    public static DateTime TarihOku(string metin) =>
        DateTime.ParseExact(metin, TarihFormati, CultureInfo.InvariantCulture);

    public static SqliteConnection BaglantiAc()
    {
        var con = new SqliteConnection($"Data Source={DbYolu}");
        con.Open();
        using var pragma = new SqliteCommand("PRAGMA foreign_keys = ON;", con);
        pragma.ExecuteNonQuery();
        return con;
    }

    // Program açılırken bir kez çağrılır: tablolar yoksa kurar, varsayılan kullanıcıları ve örnek verileri ekler
    public static void VeritabaniniHazirla()
    {
        using var con = BaglantiAc();

        const string tablolar = @"
CREATE TABLE IF NOT EXISTS Kullanicilar (
    KullaniciID  INTEGER PRIMARY KEY AUTOINCREMENT,
    Ad           TEXT NOT NULL,
    Soyad        TEXT NOT NULL,
    KullaniciAdi TEXT NOT NULL UNIQUE,
    Sifre        TEXT NOT NULL,
    Rol          TEXT NOT NULL CHECK (Rol IN ('Veteriner','Sekreter'))
);

CREATE TABLE IF NOT EXISTS HayvanSahipleri (
    SahipID  INTEGER PRIMARY KEY AUTOINCREMENT,
    AdSoyad  TEXT NOT NULL,
    Telefon  TEXT NOT NULL,
    Email    TEXT,
    Adres    TEXT
);

-- Hayvan türleri çok farklı alanlara sahip olduğu için ortak alanlar sütunda,
-- türe özel alanlar Veri sütununda JSON olarak saklanır.
CREATE TABLE IF NOT EXISTS Hayvanlar (
    HayvanID INTEGER PRIMARY KEY AUTOINCREMENT,
    SahipID  INTEGER NULL,
    Ad       TEXT NOT NULL,
    Tur      TEXT NOT NULL,
    Veri     TEXT NOT NULL,
    FOREIGN KEY (SahipID) REFERENCES HayvanSahipleri(SahipID) ON DELETE CASCADE
);

-- TarihSaat UNIQUE: aynı tarih ve saate iki randevu veritabanı seviyesinde de engellenir.
CREATE TABLE IF NOT EXISTS Randevular (
    RandevuID INTEGER PRIMARY KEY AUTOINCREMENT,
    HayvanID  INTEGER NOT NULL,
    SahipID   INTEGER NOT NULL,
    TarihSaat TEXT NOT NULL UNIQUE,
    FOREIGN KEY (HayvanID) REFERENCES Hayvanlar(HayvanID) ON DELETE CASCADE,
    FOREIGN KEY (SahipID)  REFERENCES HayvanSahipleri(SahipID) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS MuayeneGecmisi (
    MuayeneID INTEGER PRIMARY KEY AUTOINCREMENT,
    HayvanID  INTEGER NOT NULL,
    SahipID   INTEGER NOT NULL,
    TarihSaat TEXT NOT NULL,
    Hastalik  TEXT,
    Tedavi    TEXT,
    FOREIGN KEY (HayvanID) REFERENCES Hayvanlar(HayvanID) ON DELETE CASCADE,
    FOREIGN KEY (SahipID)  REFERENCES HayvanSahipleri(SahipID) ON DELETE CASCADE
);

-- Aşı çeşitleri
CREATE TABLE IF NOT EXISTS Asilar (
    AsiID   INTEGER PRIMARY KEY AUTOINCREMENT,
    Ad      TEXT NOT NULL,
    Uretici TEXT
);

-- Hangi hayvana hangi aşı ne zaman yapıldı
CREATE TABLE IF NOT EXISTS HayvanAsilari (
    KayitID  INTEGER PRIMARY KEY AUTOINCREMENT,
    HayvanID INTEGER NOT NULL,
    AsiID    INTEGER NOT NULL,
    Tarih    TEXT NOT NULL,
    FOREIGN KEY (HayvanID) REFERENCES Hayvanlar(HayvanID) ON DELETE CASCADE,
    FOREIGN KEY (AsiID)    REFERENCES Asilar(AsiID) ON DELETE CASCADE
);";
        using (var cmd = new SqliteCommand(tablolar, con))
            cmd.ExecuteNonQuery();

        // Hoca giriş yapabilsin diye varsayılan kullanıcılar (sadece tablo boşsa)
        using var say = new SqliteCommand("SELECT COUNT(*) FROM Kullanicilar", con);
        if (Convert.ToInt32(say.ExecuteScalar()) == 0)
        {
            const string ekle = @"
INSERT INTO Kullanicilar (Ad, Soyad, KullaniciAdi, Sifre, Rol) VALUES
 ('Ali',  'Veteriner', 'vet',      '1234', 'Veteriner'),
 ('Ayşe', 'Sekreter',  'sekreter', '1234', 'Sekreter');";
            using var cmd = new SqliteCommand(ekle, con);
            cmd.ExecuteNonQuery();
        }

        OrnekVeriEkle();
    }

    // Hoca programı ilk açtığında boş ekran görmesin diye örnek kayıtlar.
    // Sadece hayvan ve sahip tabloları tamamen boşsa eklenir.
    private static void OrnekVeriEkle()
    {
        using (var con = BaglantiAc())
        using (var say = new SqliteCommand(
            "SELECT (SELECT COUNT(*) FROM Hayvanlar) + (SELECT COUNT(*) FROM HayvanSahipleri)", con))
        {
            if (Convert.ToInt32(say.ExecuteScalar()) > 0) return;
        }

        var sahipDb = new SahipDb();
        var mehmet = new Owner { FullName = "Mehmet Yılmaz", Phone = "05321112233", Email = "mehmet@example.com", Address = "Çankaya, Ankara" };
        var zeynep = new Owner { FullName = "Zeynep Kaya", Phone = "05334445566", Email = "zeynep@example.com", Address = "Keçiören, Ankara" };
        var ahmet = new Owner { FullName = "Ahmet Demir", Phone = "05347778899", Email = "ahmet@example.com", Address = "Yenimahalle, Ankara" };
        sahipDb.Add(mehmet);
        sahipDb.Add(zeynep);
        sahipDb.Add(ahmet);

        var hayvanDb = new HayvanDb();
        var karabas = new Dog
        {
            Name = "Karabaş",
            AgeMonths = 36,
            WeightKg = 28.5,
            Gender = "Erkek",
            LastCheckupDate = DateTime.Today.AddMonths(-2),
            Breed = "Kangal",
            HeartwormPreventativeDate = DateTime.Today.AddMonths(-1),
            FurType = "Kısa",
            BodyTempCelsius = 38.5
        };
        var pamuk = new Cat
        {
            Name = "Pamuk",
            AgeMonths = 24,
            WeightKg = 4.2,
            Gender = "Dişi",
            LastCheckupDate = DateTime.Today.AddMonths(-4),
            IsIndoor = true,
            FelvFivStatus = "Negatif",
            FurType = "Uzun",
            BodyTempCelsius = 38.6
        };
        var tosbik = new Rabbit
        {
            Name = "Tosbik",
            AgeMonths = 12,
            WeightKg = 1.8,
            Gender = "Erkek",
            LastCheckupDate = DateTime.Today.AddMonths(-1),
            DentalCheckDate = DateTime.Today.AddMonths(-1),
            FurType = "Kısa",
            BodyTempCelsius = 38.8
        };
        var cino = new Parrot
        {
            Name = "Cino",
            AgeMonths = 48,
            WeightKg = 0.4,
            Gender = "Erkek",
            LastCheckupDate = DateTime.Today.AddMonths(-3),
            BeakTrimDate = DateTime.Today.AddMonths(-6),
            PsittacosisTested = true,
            WingspanCm = 45,
            BeakCondition = "Sağlıklı"
        };
        hayvanDb.Add(karabas, mehmet.OwnerId);
        hayvanDb.Add(pamuk, zeynep.OwnerId);
        hayvanDb.Add(tosbik, ahmet.OwnerId);
        hayvanDb.Add(cino, mehmet.OwnerId);

        // Aşı çeşitleri ve yapılan aşılar
        var asiDb = new AsiDb();
        var kuduz = new Asi { Ad = "Kuduz Aşısı", Uretici = "Zoetis" };
        var karma = new Asi { Ad = "Karma Aşı (DHPP)", Uretici = "MSD Animal Health" };
        var fvrcp = new Asi { Ad = "FVRCP Aşısı", Uretici = "Boehringer Ingelheim" };
        asiDb.Add(kuduz);
        asiDb.Add(karma);
        asiDb.Add(fvrcp);
        asiDb.AsiYap(karabas, kuduz, DateTime.Today.AddMonths(-2));
        asiDb.AsiYap(karabas, karma, DateTime.Today.AddMonths(-2));
        asiDb.AsiYap(pamuk, fvrcp, DateTime.Today.AddMonths(-4));

        // Örnek randevular (yarın ve öbür gün)
        var randevuDb = new RandevuDb();
        randevuDb.Add(new Randevu { Hayvan = karabas, Sahip = mehmet, TarihSaat = DateTime.Today.AddDays(1).AddHours(10) });
        randevuDb.Add(new Randevu { Hayvan = pamuk, Sahip = zeynep, TarihSaat = DateTime.Today.AddDays(1).AddHours(11) });
        randevuDb.Add(new Randevu { Hayvan = tosbik, Sahip = ahmet, TarihSaat = DateTime.Today.AddDays(2).AddHours(14) });

        // Örnek muayene kayıtları
        var muayeneDb = new MuayeneDb();
        muayeneDb.Add(new Muayene
        {
            Hayvan = karabas,
            Sahip = mehmet,
            TarihSaat = DateTime.Today.AddMonths(-2).AddHours(10),
            Hastalik = "Kulak enfeksiyonu",
            Treatment = "Kulak damlası, 7 gün"
        });
        muayeneDb.Add(new Muayene
        {
            Hayvan = pamuk,
            Sahip = zeynep,
            TarihSaat = DateTime.Today.AddMonths(-4).AddHours(15),
            Hastalik = "Sindirim sistemi rahatsızlığı",
            Treatment = "Diyet ve probiyotik"
        });
    }
}
