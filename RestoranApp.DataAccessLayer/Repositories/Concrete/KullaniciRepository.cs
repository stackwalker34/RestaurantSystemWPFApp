using Microsoft.EntityFrameworkCore;
using RestoranApp.DataAccessLayer.Context;
using RestoranApp.DataAccessLayer.Repositories.Abstract;
using RestoranApp.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.DataAccessLayer.Repositories.Concrete
{
    public class KullaniciRepository : Repository<Kullanici>, IKullaniciRepository
    {
        public KullaniciRepository(AppDbContext context) : base(context)
        {
        }

        
        

        public Kullanici? Login(string kullaniciAdi, string sifre)
        {
            var hepsi = context.Set<Kullanici>().AsNoTracking().ToList();
            return hepsi.FirstOrDefault(x =>
                x.KullaniciAdi != null &&
                x.Sifre != null &&
                x.KullaniciAdi.Trim().ToLower() == kullaniciAdi.Trim().ToLower() &&
                x.Sifre.Trim() == sifre.Trim()
            );
        }
    }
}
