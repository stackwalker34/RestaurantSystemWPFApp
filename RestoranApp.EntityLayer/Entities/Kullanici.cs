using RestoranApp.EntityLayer.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YunusMustafaToy.RestoranApp.EntityLayer.Base;

namespace RestoranApp.EntityLayer.Entities
{
    [Table("Kullanicilar")]
    public class Kullanici : BaseEntity
    {
        public string? AdSoyad { get; set; }

        public string? KullaniciAdi{ get; set; }

        public string? Sifre { get; set; }

        public KullaniciRol Rol { get; set; }

        public ICollection<Adisyon>? Adisyonlar { get; set; }
    }
}
