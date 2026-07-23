using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.Wpf.Models
{
    public class RaporModel
    {
        public string? MasaAdi { get; set; }

        public string? KullaniciAdi { get; set; }

        public DateTime Tarih { get; set; }

        public decimal ToplamTutar { get; set; }
    }
}
