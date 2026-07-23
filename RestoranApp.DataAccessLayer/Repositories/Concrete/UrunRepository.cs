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
    public class UrunRepository : Repository<Urun>, IUrunRepository
    {
        public UrunRepository(AppDbContext context) : base(context)
        {
            
        }

        public IQueryable<Urun> GetByKategori(int KategoriId)
        {
            return context.Urunler.Where(x=> x.KategoriId == KategoriId);
        }
    }
}
