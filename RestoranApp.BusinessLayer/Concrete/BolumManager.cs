using Microsoft.EntityFrameworkCore;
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
    public class BolumManager : IBolumService
    {
        private readonly UnitOfWork unitOfWork;

        public BolumManager()
        {
            unitOfWork = new UnitOfWork();
        }

        public List<Bolum> GetAll()
        {
            return unitOfWork.BolumRepository
                .GetAll()
                .AsNoTracking()
                .Select(x => new Bolum
                {
                    Id = x.Id,
                    BolumAdi = x.BolumAdi,
                    Renk = x.Renk
                })
                .ToList();
        }

        public void Add(Bolum bolum)
        {
            unitOfWork.BolumRepository.Insert(bolum);
            unitOfWork.SaveChanges();
        }

        public void Update(Bolum bolum)
        {
            unitOfWork.BolumRepository.Update(bolum);
            unitOfWork.SaveChanges();
        }

        public void Delete(Bolum bolum)
        {
            unitOfWork.BolumRepository.Delete(bolum);
            unitOfWork.SaveChanges();
        }
    }
}
