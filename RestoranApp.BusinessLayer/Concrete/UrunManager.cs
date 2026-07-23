using Microsoft.EntityFrameworkCore;
using RestoranApp.BusinessLayer.Abstract;
using RestoranApp.DataAccessLayer.UnitOfWork;
using RestoranApp.EntityLayer.Entities;

namespace RestoranApp.BusinessLayer.Concrete
{
    public class UrunManager : IUrunService
    {
        private readonly UnitOfWork unitOfWork;

        public UrunManager()
        {
            unitOfWork = new UnitOfWork();
        }

        public List<Urun> GetAll()
        {
            return unitOfWork.UrunRepository.GetAll()
       .AsNoTracking()
       .Include(x => x.Kategori)   // ← bunu ekle
       .Select(x => new Urun
       {
           Id = x.Id,
           UrunAdi = x.UrunAdi,
           Fiyat = x.Fiyat,
           StokAdet = x.StokAdet,
           ResimYolu = x.ResimYolu,
           KategoriId = x.KategoriId,
           Kategori = x.Kategori
       })
       .ToList();
        }

        public List<Urun> GetByKategori(int kategoriId)
        {
            return unitOfWork.UrunRepository
                .GetByKategori(kategoriId)
                .ToList();
        }

        public void Add(Urun urun)
        {
            unitOfWork.UrunRepository.Insert(urun);

            unitOfWork.SaveChanges();
        }

        public void Update(Urun urun)
        {
            unitOfWork.UrunRepository.Update(urun);

            unitOfWork.SaveChanges();
        }

        public void Delete(Urun urun)
        {
            unitOfWork.UrunRepository.Delete(urun);

            unitOfWork.SaveChanges();
        }
    }
}
