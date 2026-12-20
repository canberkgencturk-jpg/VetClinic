using Microsoft.Data.Sqlite;
using VetClinic.Domain;

namespace VetClinic.Data;

public class MuayeneDb
{
    private readonly HayvanDb _hayvanlar = new();
    private readonly SahipDb _sahipler = new();

    public void Add(Muayene muayene)
    {
        Dogrula(muayene);
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            "INSERT INTO MuayeneGecmisi (HayvanID, SahipID, TarihSaat, Hastalik, Tedavi) VALUES (@h, @s, @t, @hast, @ted)", con);
        Doldur(cmd, muayene);
        cmd.ExecuteNonQuery();

        using var son = new SqliteCommand("SELECT last_insert_rowid()", con);
        muayene.Id = Convert.ToInt32(son.ExecuteScalar());
    }

    public void Update(Muayene muayene)
    {
        Dogrula(muayene);
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            "UPDATE MuayeneGecmisi SET HayvanID = @h, SahipID = @s, TarihSaat = @t, Hastalik = @hast, Tedavi = @ted WHERE MuayeneID = @id", con);
        Doldur(cmd, muayene);
        cmd.Parameters.AddWithValue("@id", muayene.Id);
        cmd.ExecuteNonQuery();
    }

    public void Remove(int id)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand("DELETE FROM MuayeneGecmisi WHERE MuayeneID = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public Muayene? FindById(int id) => Liste("WHERE MuayeneID = @p", id).FirstOrDefault();

    public List<Muayene> FindAll() => Liste("", null);

    // Bir hayvanın muayene geçmişi
    public List<Muayene> HayvanaGore(int hayvanId) => Liste("WHERE HayvanID = @p", hayvanId);

    private List<Muayene> Liste(string where, int? parametre)
    {
        var satirlar = new List<(int Id, int HayvanId, int SahipId, string Tarih, string Hastalik, string Tedavi)>();
        using (var con = DatabaseHelper.BaglantiAc())
        using (var cmd = new SqliteCommand(
            $"SELECT MuayeneID, HayvanID, SahipID, TarihSaat, Hastalik, Tedavi FROM MuayeneGecmisi {where} ORDER BY TarihSaat DESC", con))
        {
            if (parametre != null) cmd.Parameters.AddWithValue("@p", parametre.Value);
            using var oku = cmd.ExecuteReader();
            while (oku.Read())
                satirlar.Add((oku.GetInt32(0), oku.GetInt32(1), oku.GetInt32(2), oku.GetString(3),
                              oku.IsDBNull(4) ? "" : oku.GetString(4),
                              oku.IsDBNull(5) ? "" : oku.GetString(5)));
        }

        var sonuc = new List<Muayene>();
        foreach (var s in satirlar)
        {
            var hayvan = _hayvanlar.FindById(s.HayvanId);
            var sahip = _sahipler.FindById(s.SahipId);
            if (hayvan == null || sahip == null) continue;
            sonuc.Add(new Muayene
            {
                Id = s.Id,
                Hayvan = hayvan,
                Sahip = sahip,
                TarihSaat = DatabaseHelper.TarihOku(s.Tarih),
                Hastalik = s.Hastalik,
                Treatment = s.Tedavi
            });
        }
        return sonuc;
    }

    private static void Dogrula(Muayene m)
    {
        if (m.Hayvan is null || m.Hayvan.PatientId <= 0)
            throw new ArgumentException("Muayene için kayıtlı bir hayvan seçilmeli.");
        if (m.Sahip is null || m.Sahip.OwnerId <= 0)
            throw new ArgumentException("Muayene için kayıtlı bir hayvan sahibi seçilmeli.");
    }

    private static void Doldur(SqliteCommand cmd, Muayene m)
    {
        cmd.Parameters.AddWithValue("@h", m.Hayvan.PatientId);
        cmd.Parameters.AddWithValue("@s", m.Sahip.OwnerId);
        cmd.Parameters.AddWithValue("@t", DatabaseHelper.TarihYaz(m.TarihSaat));
        cmd.Parameters.AddWithValue("@hast", m.Hastalik);
        cmd.Parameters.AddWithValue("@ted", m.Treatment);
    }
}
