using RestoranApp.EntityLayer.Entities;

namespace RestoranApp.BusinessLayer.Abstract
{
    public interface IAdisyonService
    {
        List<Adisyon> GetAktifAdisyonlar();
        List<Adisyon> GetRaporlar();


        void AddAdisyon(Adisyon adisyon);
        Adisyon? GetByMasaId(int masaId);
        void Update(Adisyon adisyon);
    }
}
