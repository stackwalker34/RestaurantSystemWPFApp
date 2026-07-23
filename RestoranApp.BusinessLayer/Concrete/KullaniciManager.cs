using Microsoft.EntityFrameworkCore;
using RestoranApp.BusinessLayer.Abstract;
using RestoranApp.BusinessLayer.Concrete;
using RestoranApp.DataAccessLayer.UnitOfWork;
using RestoranApp.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.BusinessLayer.Concrete
{
    public class KullaniciManager : IKullaniciServis
    {
        private readonly UnitOfWork unitOfWork;

        public KullaniciManager()
        {
            unitOfWork = new UnitOfWork();
        }

        public Kullanici? Login( string kullaniciAdi, string sifre)
        {
            return unitOfWork
                .LoginKullaniciRepository
                .Login(kullaniciAdi, sifre);
        }

        public List<Kullanici> GetAll()
        {
            return unitOfWork.KullaniciRepository
                .GetAll()
                .AsNoTracking()
                .Select(x => new Kullanici
                {
                    Id = x.Id,
                    AdSoyad = x.AdSoyad,
                    KullaniciAdi = x.KullaniciAdi,
                    Sifre = x.Sifre,
                    Rol = x.Rol
                })
                .ToList();
        }

        public void Add(Kullanici kullanici)
        {
            unitOfWork.KullaniciRepository
                .Insert(kullanici);

            unitOfWork.SaveChanges();
        }

        public void Update(Kullanici kullanici)
        {
            unitOfWork.KullaniciRepository
                .Update(kullanici);

            unitOfWork.SaveChanges();
        }

        public void Delete(Kullanici kullanici)
        {
            unitOfWork.KullaniciRepository
                .Delete(kullanici);

            unitOfWork.SaveChanges();
        }
    }
}
