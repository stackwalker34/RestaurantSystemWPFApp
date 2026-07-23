using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.DataAccessLayer.Exceptions
{
    public class DogrulamaException : RestoranAppException
    {
        public DogrulamaException(string message)
            : base(message) { }
    }
}
