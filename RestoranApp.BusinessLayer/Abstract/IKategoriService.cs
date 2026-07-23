using RestoranApp.EntityLayer.Entities;

namespace RestoranApp.BusinessLayer.Abstract
{
    public interface IKategoriService
    {
        List<Kategori> GetAll();

        void Add(Kategori kategori);

        void Update(Kategori kategori);

        void Delete(Kategori kategori);
    }
}
