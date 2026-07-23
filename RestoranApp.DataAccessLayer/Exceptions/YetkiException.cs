using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.DataAccessLayer.Exceptions
{
    public class YetkiException : RestoranAppException
    {
        public YetkiException(string message)
            : base(message) { }

        // Varsayılan mesaj
        public YetkiException()
            : base("Bu işlem için yetkiniz bulunmamaktadır.") { }
    }
}
