using Microsoft.Data.Sqlite;
using VetClinic.Domain;

namespace VetClinic.Data;

public class RandevuDb
{
    private readonly HayvanDb _hayvanlar = new();
    private readonly SahipDb _sahipler = new();

    // Aynı tarih ve saatte başka randevu var mı? (güncellemede kendisi sayılmasın diye haricId verilir)
    public bool CakismaVarMi(DateTime tarihSaat, int haricRandevuId = 0)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            "SELECT COUNT(*) FROM Randevular WHERE TarihSaat = @t AND RandevuID <> @id", con);
        cmd.Parameters.AddWithValue("@t", DatabaseHelper.TarihYaz(tarihSaat));
        cmd.Parameters.AddWithValue("@id", haricRandevuId);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    // Çakışma varsa InvalidOperationException fırlatır, formda try-catch ile yakalanır.
    public void Add(Randevu randevu)
    {
        Dogrula(randevu);
        if (CakismaVarMi(randevu.TarihSaat))
            throw new InvalidOperationException("Seçilen tarih ve saatte başka bir randevu var.");

        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            "INSERT INTO Randevular (HayvanID, SahipID, TarihSaat) VALUES (@h, @s, @t)", con);
        Doldur(cmd, randevu);
        cmd.ExecuteNonQuery();

        using var son = new SqliteCommand("SELECT last_insert_rowid()", con);
        randevu.Id = Convert.ToInt32(son.ExecuteScalar());
    }

    public void Update(Randevu randevu)
    {
        Dogrula(randevu);
        if (CakismaVarMi(randevu.TarihSaat, randevu.Id))
            throw new InvalidOperationException("Seçilen tarih ve saatte başka bir randevu var.");

        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            "UPDATE Randevular SET HayvanID = @h, SahipID = @s, TarihSaat = @t WHERE RandevuID = @id", con);
        Doldur(cmd, randevu);
        cmd.Parameters.AddWithValue("@id", randevu.Id);
        cmd.ExecuteNonQuery();
    }

    // Randevu iptali = kaydı silmek
    public void Remove(int id)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand("DELETE FROM Randevular WHERE RandevuID = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }

    public Randevu? FindById(int id) => Liste("WHERE RandevuID = @p", id).FirstOrDefault();

    public List<Randevu> FindAll() => Liste("", null);

    public List<Randevu> HayvanaGore(int hayvanId) => Liste("WHERE HayvanID = @p", hayvanId);

    private List<Randevu> Liste(string where, int? parametre)
    {
        var satirlar = new List<(int Id, int HayvanId, int SahipId, string Tarih)>();
        using (var con = DatabaseHelper.BaglantiAc())
        using (var cmd = new SqliteCommand(
            $"SELECT RandevuID, HayvanID, SahipID, TarihSaat FROM Randevular {where} ORDER BY TarihSaat", con))
        {
            if (parametre != null) cmd.Parameters.AddWithValue("@p", parametre.Value);
            using var oku = cmd.ExecuteReader();
            while (oku.Read())
                satirlar.Add((oku.GetInt32(0), oku.GetInt32(1), oku.GetInt32(2), oku.GetString(3)));
        }

        var sonuc = new List<Randevu>();
        foreach (var s in satirlar)
        {
            var hayvan = _hayvanlar.FindById(s.HayvanId);
            var sahip = _sahipler.FindById(s.SahipId);
            if (hayvan == null || sahip == null) continue;
            sonuc.Add(new Randevu
            {
                Id = s.Id,
                Hayvan = hayvan,
                Sahip = sahip,
                TarihSaat = DatabaseHelper.TarihOku(s.Tarih)
            });
        }
        return sonuc;
    }

    private static void Dogrula(Randevu r)
    {
        if (r.Hayvan is null || r.Hayvan.PatientId <= 0)
            throw new ArgumentException("Randevu için kayıtlı bir hayvan seçilmeli.");
        if (r.Sahip is null || r.Sahip.OwnerId <= 0)
            throw new ArgumentException("Randevu için kayıtlı bir hayvan sahibi seçilmeli.");
    }

    private static void Doldur(SqliteCommand cmd, Randevu r)
    {
        cmd.Parameters.AddWithValue("@h", r.Hayvan.PatientId);
        cmd.Parameters.AddWithValue("@s", r.Sahip.OwnerId);
        cmd.Parameters.AddWithValue("@t", DatabaseHelper.TarihYaz(r.TarihSaat));
    }
}
