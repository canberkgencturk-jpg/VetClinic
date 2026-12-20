using Microsoft.Data.Sqlite;

namespace VetClinic.Data;

public static class KullaniciDb
{
    // Kullanıcı adı, şifre ve rol doğruysa true döner
    public static bool GirisKontrol(string kullaniciAdi, string sifre, string rol)
    {
        using var con = DatabaseHelper.BaglantiAc();
        using var cmd = new SqliteCommand(
            "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @k AND Sifre = @s AND Rol = @r", con);
        cmd.Parameters.AddWithValue("@k", kullaniciAdi);
        cmd.Parameters.AddWithValue("@s", sifre);
        cmd.Parameters.AddWithValue("@r", rol);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }
}
