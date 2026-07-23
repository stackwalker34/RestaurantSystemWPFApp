using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YunusMustafaToy.RestoranApp.EntityLayer.Base;

namespace RestoranApp.EntityLayer.Entities
{
    public class Masa : BaseEntity
    {
        public string? MasaAdi { get; set; }

        public bool DoluMu { get; set; }

        public int? BolumId { get; set; }
        [ForeignKey("BolumId")]
        public Bolum? Bolum { get; set; }

        public ICollection<Adisyon>? Adisyonlar { get; set; }
    }
}
