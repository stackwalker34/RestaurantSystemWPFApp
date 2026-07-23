using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YunusMustafaToy.RestoranApp.EntityLayer.Base;

namespace RestoranApp.EntityLayer.Entities
{
    public class Bolum : BaseEntity
    {
        [Required]
        public string? BolumAdi { get; set; }

        
        public string Renk { get; set; } = "#1565C0";

        public ICollection<Masa>? Masalar { get; set; }
    }
}
