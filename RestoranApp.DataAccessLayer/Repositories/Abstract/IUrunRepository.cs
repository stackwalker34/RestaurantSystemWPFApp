using RestoranApp.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.DataAccessLayer.Repositories.Abstract
{
    public interface IUrunRepository : IRepository<Urun>
    {
        IQueryable<Urun> GetByKategori(int KategoriId);
    }
}
