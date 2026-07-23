using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YunusMustafaToy.RestoranApp.EntityLayer.Base;

namespace RestoranApp.EntityLayer.Entities
{
    public class Urun : BaseEntity
    {
        public string? UrunAdi { get; set; }

        [Column(TypeName = "money")]
        public decimal Fiyat { get; set; }

        public int StokAdet { get; set; }

        public string? ResimYolu { get; set; }

        public int KategoriId { get; set; }

        [ForeignKey("KategoriId")]
        public Kategori? Kategori { get; set; }

        public ICollection<AdisyonDetay>? AdisyonDetaylar { get; set; }
    }
}
