using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.DataAccessLayer.Exceptions
{
    public class StokException : RestoranAppException
    {
        public string? UrunAdi { get; }

        public StokException(string message)
            : base(message) { }

        public StokException(string urunAdi, int mevcutStok)
            : base(mevcutStok == 0
                ? $"'{urunAdi}' ürünü stokta tükenmiştir."
                : $"'{urunAdi}' için yeterli stok yok. Mevcut: {mevcutStok}")
        {
            UrunAdi = urunAdi;
        }
    }
}
