using PersonelDevamKontrolSistemi;
using System;
using System.Data.SQLite;
using System.Windows.Forms;

class Program
{
    [STAThread] // Windows Forms için gerekli
    static void Main()
    {
        string connectionString = "Data Source=pdks.db;Version=3;";

        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new anasayfa()); // Basit boþ form açýlýr
    }
}
