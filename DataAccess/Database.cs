using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
internal static class Database
{
    private static string connectionString = @"Data Source=C:\staj_projesi\pdks.db;Version=3;";

    public static SQLiteConnection GetConnection()
    {
        var conn = new SQLiteConnection(connectionString);
        conn.Open();
        return conn;
    }
}
