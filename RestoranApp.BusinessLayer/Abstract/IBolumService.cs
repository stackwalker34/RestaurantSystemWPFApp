using RestoranApp.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.BusinessLayer.Abstract
{
    public interface IBolumService
    {
        List<Bolum> GetAll();
        void Add(Bolum bolum);
        void Update(Bolum bolum);
        void Delete(Bolum bolum);
    }
}
