using RestoranApp.DataAccessLayer.Context;
using RestoranApp.DataAccessLayer.Repositories.Abstract;
using RestoranApp.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.DataAccessLayer.Repositories.Concrete
{
    public class AdisyonRepository : Repository<Adisyon>, IAdisyonRepository
    {
        public AdisyonRepository(AppDbContext context) : base(context)
        {

        }

        public IQueryable<Adisyon> GetAktifAdisyonlar()
        {
            return context.Adisyonlar.Where(x => x.AktifMi);
        }

        public Adisyon? GetByMasaId(int masaId)
        {
            return context.Adisyonlar
                .Include(x => x.AdisyonDetaylar)!
                .ThenInclude(x => x.Urun)
                .FirstOrDefault(x =>
                    x.MasaId == masaId &&
                    x.AktifMi);
        }

        public List<Adisyon> GetRaporlar()
        {
            return context.Adisyonlar
                .Include(x => x.Masa)
                .Include(x => x.Kullanici)
                .Include(x => x.AdisyonDetaylar)!
                .ThenInclude(x => x.Urun)
                .Where(x => !x.AktifMi)
                .OrderByDescending(x => x.AcilisTarihi)
                .ToList();
        }
    }
}
