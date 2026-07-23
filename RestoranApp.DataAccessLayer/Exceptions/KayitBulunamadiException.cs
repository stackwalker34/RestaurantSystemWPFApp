using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.DataAccessLayer.Exceptions
{
    public class KayitBulunamadiException : RestoranAppException
    {
        public KayitBulunamadiException(string message)
            : base(message) { }

        public KayitBulunamadiException()
            : base("İstenen kayıt bulunamadı.") { }
    }
}
