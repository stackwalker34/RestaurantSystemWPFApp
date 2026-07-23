using RestoranApp.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.BusinessLayer.Abstract
{
    public interface IKullaniciServis
    {
        Kullanici? Login(string kullaniciAdi, string sifre);

        List<Kullanici> GetAll();

        void Add(Kullanici kullanici);

        void Update(Kullanici kullanici);

        void Delete(Kullanici kullanici);
    }
}
