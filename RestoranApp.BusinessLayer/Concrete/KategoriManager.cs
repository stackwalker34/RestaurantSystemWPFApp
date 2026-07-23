using RestoranApp.BusinessLayer.Abstract;
using RestoranApp.DataAccessLayer.UnitOfWork;
using RestoranApp.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.BusinessLayer.Concrete
{
    public class KategoriManager : IKategoriService
    {
        private readonly UnitOfWork unitOfWork;

        public KategoriManager()
        {
            unitOfWork = new UnitOfWork();
        }

        public List<Kategori> GetAll()
        {
            return unitOfWork.KategoriRepository
                .GetAll()
                .ToList();
        }

        public void Add(Kategori kategori)
        {
            unitOfWork.KategoriRepository.Insert(kategori);

            unitOfWork.SaveChanges();
        }

        public void Update(Kategori kategori)
        {
            unitOfWork.KategoriRepository.Update(kategori);

            unitOfWork.SaveChanges();
        }

        public void Delete(Kategori kategori)
        {
            unitOfWork.KategoriRepository.Delete(kategori);

            unitOfWork.SaveChanges();
        }
    }
}
