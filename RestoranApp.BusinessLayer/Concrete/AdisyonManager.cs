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
    public class AdisyonManager : IAdisyonService
    {
        private readonly UnitOfWork unitOfWork;

        public AdisyonManager()
        {
            unitOfWork = new UnitOfWork();
        }

        public List<Adisyon> GetAktifAdisyonlar()
        {
            return unitOfWork.AdisyonRepository
                .GetAktifAdisyonlar()
                .ToList();
        }

        public void AddAdisyon(Adisyon adisyon)
        {
            unitOfWork.AdisyonRepository.Insert(adisyon);

            unitOfWork.SaveChanges();
        }

        public Adisyon? GetByMasaId(int masaId)
        {
            return unitOfWork.AdisyonRepository
                .GetByMasaId(masaId);
        }

        public void Update(Adisyon adisyon)
        {
            unitOfWork.AdisyonRepository.Update(adisyon);

            unitOfWork.SaveChanges();
        }

        public List<Adisyon> GetRaporlar()
        {
            return unitOfWork.AdisyonRepository
                .GetRaporlar();
        }
    }
}
