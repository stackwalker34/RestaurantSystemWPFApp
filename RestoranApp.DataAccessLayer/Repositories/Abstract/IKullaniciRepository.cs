using RestoranApp.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.DataAccessLayer.Repositories.Abstract
{
    public interface IKullaniciRepository : IRepository<Kullanici>
    {
        Kullanici? Login(
            string kullaniciAdi,
            string sifre);
    }
}
