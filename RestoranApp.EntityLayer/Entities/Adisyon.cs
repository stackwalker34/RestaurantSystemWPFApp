using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YunusMustafaToy.RestoranApp.EntityLayer.Base;

namespace RestoranApp.EntityLayer.Entities
{
    public class Adisyon : BaseEntity
    {
        public DateTime AcilisTarihi { get; set; }

        public DateTime? KapanisTarihi { get; set; }

        public string? OdemeTuru { get; set; }

        public bool AktifMi { get; set; }

        public int MasaId { get; set; }

        [ForeignKey("MasaId")]
        public Masa? Masa { get; set; }

        public int KullaniciId { get; set; }

        [ForeignKey("KullaniciId")]
        public Kullanici? Kullanici { get; set; }

        public ICollection<AdisyonDetay>? AdisyonDetaylar { get; set; }

    }
}
