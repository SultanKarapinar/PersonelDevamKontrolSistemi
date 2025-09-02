using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonelDevamKontrolSistemi.models
{
    public class GunlukKayit
    {
        public int PersonelID { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Departman { get; set; }
        public DateTime Tarih { get; set; }
        public TimeSpan GirisSaat { get; set; }
        public TimeSpan? CikisSaat { get; set; }
    }
}
