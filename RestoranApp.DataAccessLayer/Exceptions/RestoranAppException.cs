using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.DataAccessLayer.Exceptions
{
    public class RestoranAppException : Exception
    {
        public RestoranAppException(string message)
            : base(message) { }

        public RestoranAppException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
