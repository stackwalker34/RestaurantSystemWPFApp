using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YunusMustafaToy.RestoranApp.EntityLayer.Base;

namespace RestoranApp.EntityLayer.Entities
{
    public class Kategori : BaseEntity
    {
        [Required]
        public string? KategoriAdi { get; set; }

        public ICollection<Urun>? Urunler { get; set; }
    }
}
