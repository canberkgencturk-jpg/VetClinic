using Microsoft.Data.Sqlite;
using VetClinic.Domain;

namespace VetClinic.Data;

public class SahipDb
{
    public void Add(Owner sahip)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            "INSERT INTO HayvanSahipleri (AdSoyad, Telefon, Email, Adres) VALUES (@ad, @tel, @mail, @adres)", con);
        Doldur(cmd, sahip);
        cmd.ExecuteNonQuery();

        using var son = new SqliteCommand("SELECT last_insert_rowid()", con);
        sahip.OwnerId = Convert.ToInt32(son.ExecuteScalar());
    }

    public void Update(Owner sahip)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            "UPDATE HayvanSahipleri SET AdSoyad = @ad, Telefon = @tel, Email = @mail, Adres = @adres WHERE SahipID = @id", con);
        Doldur(cmd, sahip);
        cmd.Parameters.AddWithValue("@id", sahip.OwnerId);
        cmd.ExecuteNonQuery();
    }

    // Sahibi silince ona ait hayvanlar da silinir. Hayvanların randevu, muayene ve aşı kayıtları
    // ile sahibin kendi randevu/muayene kayıtları da (FOREIGN KEY ... ON DELETE CASCADE) silinir.
    public void Remove(int id)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var islem = con.BeginTransaction();

        using (var hayvanlar = new SqliteCommand("DELETE FROM Hayvanlar WHERE SahipID = @id", con, islem))
        {
            hayvanlar.Parameters.AddWithValue("@id", id);
            hayvanlar.ExecuteNonQuery();
        }
        using (var sahip = new SqliteCommand("DELETE FROM HayvanSahipleri WHERE SahipID = @id", con, islem))
        {
            sahip.Parameters.AddWithValue("@id", id);
            sahip.ExecuteNonQuery();
        }

        islem.Commit();
    }

    // Sahibin kayıtlı hayvan sayısı (silme onay mesajında gösterilir)
    public int HayvanSayisi(int id)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand("SELECT COUNT(*) FROM Hayvanlar WHERE SahipID = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public Owner? FindById(int id)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            "SELECT SahipID, AdSoyad, Telefon, Email, Adres FROM HayvanSahipleri WHERE SahipID = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        return r.Read() ? Oku(r) : null;
    }

    public List<Owner> FindAll() => Liste("", null);

    // İsme veya telefona göre arama
    public List<Owner> Ara(string ifade) =>
        Liste("WHERE AdSoyad LIKE @ara OR Telefon LIKE @ara", "%" + ifade + "%");

    private static List<Owner> Liste(string where, string? ara)
    {
        var sonuc = new List<Owner>();
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            $"SELECT SahipID, AdSoyad, Telefon, Email, Adres FROM HayvanSahipleri {where} ORDER BY SahipID", con);
        if (ara != null) cmd.Parameters.AddWithValue("@ara", ara);
        using var r = cmd.ExecuteReader();
        while (r.Read()) sonuc.Add(Oku(r));
        return sonuc;
    }

    private static void Doldur(SqliteCommand cmd, Owner s)
    {
        cmd.Parameters.AddWithValue("@ad", s.FullName);
        cmd.Parameters.AddWithValue("@tel", s.Phone);
        cmd.Parameters.AddWithValue("@mail", s.Email);
        cmd.Parameters.AddWithValue("@adres", s.Address);
    }

    private static Owner Oku(SqliteDataReader r) => new()
    {
        OwnerId = r.GetInt32(0),
        FullName = r.GetString(1),
        Phone = r.GetString(2),
        Email = r.IsDBNull(3) ? "" : r.GetString(3),
        Address = r.IsDBNull(4) ? "" : r.GetString(4)
    };
}
