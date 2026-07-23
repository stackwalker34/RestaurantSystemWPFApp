using RestoranApp.EntityLayer.Entities;

namespace RestoranApp.BusinessLayer.Abstract
{
    public interface IUrunService
    {
        List<Urun> GetAll();

        List<Urun> GetByKategori(int kategoriId);

        void Add(Urun urun);

        void Update(Urun urun);

        void Delete(Urun urun);
    }

}
