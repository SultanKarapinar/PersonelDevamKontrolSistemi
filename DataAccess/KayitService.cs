
using PersonelDevamKontrolSistemi.models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;

public  class KayitService
{
    public List<GunlukKayit> GunlukCalisma(int personelID, DateTime gun)
    {
        var list = new List<GunlukKayit>();
        using var conn = Database.GetConnection();

        var cmd = new SQLiteCommand(@"
        SELECT k.PersonelID, p.Ad, p.Soyad, p.Departman,
               k.Tarih, k.GirisSaat, k.CikisSaat
        FROM Kayit k
        INNER JOIN Personel p ON k.PersonelID = p.ID
        WHERE k.PersonelID=@pid AND DATE(k.Tarih) = DATE(@gun)", conn);

        cmd.Parameters.AddWithValue("@pid", personelID);
        cmd.Parameters.AddWithValue("@gun", gun.ToString("yyyy-MM-dd"));

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new GunlukKayit
            {
                PersonelID = Convert.ToInt32(reader["PersonelID"]),
                Ad = reader["Ad"].ToString(),
                Soyad = reader["Soyad"].ToString(),
                Departman = reader["Departman"].ToString(),
                Tarih = Convert.ToDateTime(reader["Tarih"]),
                GirisSaat = TimeSpan.Parse(reader["GirisSaat"].ToString().Replace(".", ":")),
                CikisSaat = reader["CikisSaat"] != DBNull.Value
                            ? TimeSpan.Parse(reader["CikisSaat"].ToString().Replace(".", ":"))
                            : (TimeSpan?)null
            });
        }

        return list;
    }

    public double ToplamCalisma(int personelID, DateTime bas, DateTime bit)
    {
        double toplam = 0;
        using var conn = Database.GetConnection();
        var cmd = new SQLiteCommand(@"
            SELECT GirisSaat, CikisSaat FROM Kayit
            WHERE PersonelID=@pid AND Tarih BETWEEN @bas AND @bit", conn);

        cmd.Parameters.AddWithValue("@pid", personelID);
        cmd.Parameters.AddWithValue("@bas", bas.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@bit", bit.ToString("yyyy-MM-dd"));

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            var giris = TimeSpan.Parse(reader["GirisSaat"].ToString().Replace(".", ":"));
            var cikis = reader["CikisSaat"] != DBNull.Value ? TimeSpan.Parse(reader["CikisSaat"].ToString().Replace(".", ":")) : TimeSpan.Zero;
            toplam += (cikis - giris).TotalHours;
        }
        return toplam;
    }

    public List<DateTime> Devamsizlik(int personelID, DateTime bas, DateTime bit)
    {
        var devamsizGunler = new List<DateTime>();
        using var conn = Database.GetConnection();

        for (var date = bas.Date; date <= bit.Date; date = date.AddDays(1))
        {
            var cmd = new SQLiteCommand(@"
                SELECT COUNT(*) FROM Kayit
                WHERE PersonelID=@pid AND Tarih=@gun", conn);

            cmd.Parameters.AddWithValue("@pid", personelID);
            cmd.Parameters.AddWithValue("@gun", date.ToString("yyyy-MM-dd"));

            long count = (long)cmd.ExecuteScalar();
            if (count == 0) devamsizGunler.Add(date);
        }

        return devamsizGunler;
    }

    public Dictionary<string, double> DepartmanCalisma(DateTime bas, DateTime bit)
    {
        var result = new Dictionary<string, double>();
        using var conn = Database.GetConnection();
        var cmd = new SQLiteCommand(@"
            SELECT p.Departman, k.GirisSaat, k.CikisSaat
            FROM Kayit k
            INNER JOIN Personel p ON k.PersonelID = p.ID
            WHERE k.Tarih BETWEEN @bas AND @bit", conn);

        cmd.Parameters.AddWithValue("@bas", bas.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@bit", bit.ToString("yyyy-MM-dd"));

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            string departman = reader["Departman"].ToString();
            var giris = TimeSpan.Parse(reader["GirisSaat"].ToString().Replace(".", ":"));
            var cikis = reader["CikisSaat"] != DBNull.Value ? TimeSpan.Parse(reader["CikisSaat"].ToString().Replace(".", ":")) : TimeSpan.Zero;
            double saat = (cikis - giris).TotalHours;

            if (!result.ContainsKey(departman)) result[departman] = 0;
            result[departman] += saat;
        }

        return result;
    }
}

