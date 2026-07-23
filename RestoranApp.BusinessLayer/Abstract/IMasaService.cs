using RestoranApp.EntityLayer.Entities;

namespace RestoranApp.BusinessLayer.Abstract
{
    public interface IMasaService
    {
        List<Masa> GetAll();

        void Update(Masa masa);

        void Add(Masa masa);

        void Delete(Masa masa);
    }
}
