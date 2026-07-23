using Microsoft.EntityFrameworkCore;
using RestoranApp.BusinessLayer.Abstract;
using RestoranApp.DataAccessLayer.UnitOfWork;
using RestoranApp.EntityLayer.Entities;

namespace RestoranApp.BusinessLayer.Concrete
{
    public class MasaManager : IMasaService
    {
        private readonly UnitOfWork unitOfWork;

        public MasaManager()
        {
            unitOfWork = new UnitOfWork();
        }

        public List<Masa> GetAll()
        {
            return unitOfWork.MasaRepository
                .GetAll()
                .AsNoTracking()
                .Select(x => new Masa { Id = x.Id, MasaAdi = x.MasaAdi, DoluMu = x.DoluMu, BolumId = x.BolumId })
                .ToList();
        }

        public void Update(Masa masa)
        {
            unitOfWork.MasaRepository.Update(masa);
            unitOfWork.SaveChanges();
        }

        public void Add(Masa masa)
        {
            unitOfWork.MasaRepository.Insert(masa);
            unitOfWork.SaveChanges();
        }

        public void Delete(Masa masa)
        {
            unitOfWork.MasaRepository.Delete(masa);
            unitOfWork.SaveChanges();
        }
    }
}
