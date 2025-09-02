
using PersonelDevamKontrolSistemi.models;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows.Forms;

public class PersonelService
{
    public List<Personel> GetAll()

    {
        

        var list = new List<Personel>();
        



        using var conn = Database.GetConnection();

        var cmd = new SQLiteCommand("SELECT * FROM Personel", conn);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Personel
            {
                ID = reader["ID"] != DBNull.Value ? Convert.ToInt32(reader["ID"]) : 0,
                Ad = reader["Ad"] != DBNull.Value ? reader["Ad"].ToString() : string.Empty,
                Soyad = reader["Soyad"] != DBNull.Value ? reader["Soyad"].ToString() : string.Empty,
                Departman = reader["Departman"] != DBNull.Value ? reader["Departman"].ToString() : string.Empty,
                Gorev = reader["Gorev"] != DBNull.Value ? reader["Gorev"].ToString() : string.Empty,
                Durum = reader["Durum"] != DBNull.Value ? Convert.ToBoolean(reader["Durum"]) : false
            });
        }
        

        return list;
    }
}
