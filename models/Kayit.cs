using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersonelDevamKontrolSistemi.models
{
    public class Kayit
    {
        public int ID { get; set; }
        public int PersonelID { get; set; }
        public DateTime Tarih { get; set; }
        public TimeSpan GirisSaat { get; set; }
        public TimeSpan? CikisSaat { get; set; }

        public double CalismaSaati => (CikisSaat.HasValue ? CikisSaat.Value - GirisSaat : TimeSpan.Zero).TotalHours;
    }
}
