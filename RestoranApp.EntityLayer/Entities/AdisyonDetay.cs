using System.ComponentModel.DataAnnotations.Schema;
using YunusMustafaToy.RestoranApp.EntityLayer.Base;

namespace RestoranApp.EntityLayer.Entities
{
    public class AdisyonDetay : BaseEntity
    {
        public int Adet { get; set; }

        [Column(TypeName = "money")]
        public decimal BirimFiyat { get; set; }

        [NotMapped]
        public decimal Toplam => Adet * BirimFiyat;

        public int AdisyonId { get; set; }

        [ForeignKey("AdisyonId")]
        public Adisyon? Adisyon { get; set; }

        public int UrunId { get; set; }

        [ForeignKey("UrunId")]
        public Urun? Urun { get; set; }
    }
}
