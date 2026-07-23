using RestoranApp.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.Wpf.Globals
{
    public static class AppSession
    {
        public static Kullanici? CurrentUser { get; set; }

        public static Masa? SelectedMasa { get; set; }
    }
}
