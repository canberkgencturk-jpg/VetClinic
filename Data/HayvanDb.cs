using System.Text.Json;
using Microsoft.Data.Sqlite;
using VetClinic.Animals;

namespace VetClinic.Data;

// Repository<Animal> ile aynı metot isimleri: Add, Remove, FindById, FindAll, Update.
// Hayvanın sahibi Hayvanlar.SahipID sütununda tutulur.
public class HayvanDb
{
    public void Add(Animal hayvan, int? sahipId = null)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = con.CreateCommand();
        bool idVar = hayvan.PatientId > 0;

        cmd.CommandText = idVar
            ? "INSERT INTO Hayvanlar (HayvanID, SahipID, Ad, Tur, Veri) VALUES (@id, @sahip, @ad, @tur, @veri)"
            : "INSERT INTO Hayvanlar (SahipID, Ad, Tur, Veri) VALUES (@sahip, @ad, @tur, @veri)";
        if (idVar) cmd.Parameters.AddWithValue("@id", hayvan.PatientId);
        cmd.Parameters.AddWithValue("@sahip", sahipId.HasValue ? sahipId.Value : DBNull.Value);
        cmd.Parameters.AddWithValue("@ad", hayvan.Name);
        cmd.Parameters.AddWithValue("@tur", hayvan.GetType().FullName!);
        cmd.Parameters.AddWithValue("@veri", Serialize(hayvan));
        cmd.ExecuteNonQuery();

        if (!idVar)
        {
            using var son = new SqliteCommand("SELECT last_insert_rowid()", con);
            hayvan.PatientId = Convert.ToInt32(son.ExecuteScalar());
        }
    }

    // Sahip (SahipID) değiştirilmez, sadece ad, tür ve bilgiler güncellenir
    public void Update(Animal hayvan)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            "UPDATE Hayvanlar SET Ad = @ad, Tur = @tur, Veri = @veri WHERE HayvanID = @id", con);
        cmd.Parameters.AddWithValue("@id", hayvan.PatientId);
        cmd.Parameters.AddWithValue("@ad", hayvan.Name);
        cmd.Parameters.AddWithValue("@tur", hayvan.GetType().FullName!);
        cmd.Parameters.AddWithValue("@veri", Serialize(hayvan));
        cmd.ExecuteNonQuery();
    }

    public void Remove(int id)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand("DELETE FROM Hayvanlar WHERE HayvanID = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public Animal? FindById(int id)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            "SELECT HayvanID, Tur, Veri FROM Hayvanlar WHERE HayvanID = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? Oku(r) : null;
    }

    public List<Animal> FindAll() =>
        Liste("SELECT HayvanID, Tur, Veri FROM Hayvanlar ORDER BY HayvanID", null);

    // İsme göre arama (LIKE)
    public List<Animal> Ara(string ifade) =>
        Liste("SELECT HayvanID, Tur, Veri FROM Hayvanlar WHERE Ad LIKE @ara ORDER BY HayvanID", "%" + ifade + "%");

    // Bir sahibin hayvanları
    public List<Animal> SahibinHayvanlari(int sahipId) =>
        Liste("SELECT HayvanID, Tur, Veri FROM Hayvanlar WHERE SahipID = @ara ORDER BY HayvanID", sahipId);

    // HayvanID -> sahibin adı (hayvan listesinde "Sahibi" sütunu için)
    public Dictionary<int, string> SahipAdlari()
    {
        var sonuc = new Dictionary<int, string>();
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            @"SELECT h.HayvanID, s.AdSoyad
              FROM Hayvanlar h
              INNER JOIN HayvanSahipleri s ON s.SahipID = h.SahipID", con);
        using var r = cmd.ExecuteReader();
        while (r.Read()) sonuc[r.GetInt32(0)] = r.GetString(1);
        return sonuc;
    }

    private static List<Animal> Liste(string sql, object? parametre)
    {
        var sonuc = new List<Animal>();
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(sql, con);
        if (parametre != null) cmd.Parameters.AddWithValue("@ara", parametre);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var h = Oku(r);
            if (h != null) sonuc.Add(h);
        }
        return sonuc;
    }

    private static string Serialize(Animal h) => JsonSerializer.Serialize(h, h.GetType());

    private static Animal? Oku(SqliteDataReader r)
    {
        var tur = typeof(Animal).Assembly.GetType(r.GetString(1));
        if (tur == null || !typeof(Animal).IsAssignableFrom(tur) || tur.IsAbstract) return null;

        var hayvan = JsonSerializer.Deserialize(r.GetString(2), tur) as Animal;
        if (hayvan != null) hayvan.PatientId = r.GetInt32(0);
        return hayvan;
    }
}
