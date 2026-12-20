using Microsoft.Data.Sqlite;
using VetClinic.Animals;
using VetClinic.Domain;

namespace VetClinic.Data;

// Asilar tablosu aşı çeşitlerini (ad, üretici) tutar.
// Hangi hayvana hangi aşının ne zaman yapıldığı HayvanAsilari tablosundadır.
public class AsiDb
{
    public void Add(Asi asi)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand("INSERT INTO Asilar (Ad, Uretici) VALUES (@ad, @uretici)", con);
        cmd.Parameters.AddWithValue("@ad", asi.Ad);
        cmd.Parameters.AddWithValue("@uretici", asi.Uretici);
        cmd.ExecuteNonQuery();

        using var son = new SqliteCommand("SELECT last_insert_rowid()", con);
        asi.Id = Convert.ToInt32(son.ExecuteScalar());
    }

    public void Update(Asi asi)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand("UPDATE Asilar SET Ad = @ad, Uretici = @uretici WHERE AsiID = @id", con);
        cmd.Parameters.AddWithValue("@ad", asi.Ad);
        cmd.Parameters.AddWithValue("@uretici", asi.Uretici);
        cmd.Parameters.AddWithValue("@id", asi.Id);
        cmd.ExecuteNonQuery();
    }

    public void Remove(int id)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand("DELETE FROM Asilar WHERE AsiID = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public Asi? FindById(int id)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand("SELECT AsiID, Ad, Uretici FROM Asilar WHERE AsiID = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? Oku(r) : null;
    }

    public List<Asi> FindAll()
    {
        var sonuc = new List<Asi>();
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand("SELECT AsiID, Ad, Uretici FROM Asilar ORDER BY Ad", con);
        using var r = cmd.ExecuteReader();
        while (r.Read()) sonuc.Add(Oku(r));
        return sonuc;
    }

    // Bir hayvana aşı yapıldığını kaydeder
    public void AsiYap(Animal hayvan, Asi asi, DateTime tarih)
    {
        if (hayvan is null || hayvan.PatientId <= 0)
            throw new ArgumentException("Kayıtlı bir hayvan seçilmeli.");
        if (asi is null || asi.Id <= 0)
            throw new ArgumentException("Kayıtlı bir aşı seçilmeli.");

        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            "INSERT INTO HayvanAsilari (HayvanID, AsiID, Tarih) VALUES (@h, @a, @t)", con);
        cmd.Parameters.AddWithValue("@h", hayvan.PatientId);
        cmd.Parameters.AddWithValue("@a", asi.Id);
        cmd.Parameters.AddWithValue("@t", DatabaseHelper.TarihYaz(tarih));
        cmd.ExecuteNonQuery();
    }

    // Bir hayvanın aşı geçmişi (en yeni en üstte)
    public List<(Asi Asi, DateTime Tarih)> HayvaninAsilari(int hayvanId)
    {
        var sonuc = new List<(Asi, DateTime)>();
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            @"SELECT a.AsiID, a.Ad, a.Uretici, ha.Tarih
              FROM HayvanAsilari ha
              INNER JOIN Asilar a ON a.AsiID = ha.AsiID
              WHERE ha.HayvanID = @h
              ORDER BY ha.Tarih DESC", con);
        cmd.Parameters.AddWithValue("@h", hayvanId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            sonuc.Add((Oku(r), DatabaseHelper.TarihOku(r.GetString(3))));
        return sonuc;
    }

    private static Asi Oku(SqliteDataReader r) => new()
    {
        Id = r.GetInt32(0),
        Ad = r.GetString(1),
        Uretici = r.IsDBNull(2) ? "" : r.GetString(2)
    };
}
