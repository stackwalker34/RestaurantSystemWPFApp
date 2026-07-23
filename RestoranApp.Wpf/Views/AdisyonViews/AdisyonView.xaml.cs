using RestoranApp.Wpf.ViewModels.AdisyonViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace RestoranApp.Wpf.Views.AdisyonViews
{
    /// <summary>
    /// Interaction logic for AdisyonView.xaml
    /// </summary>
    public partial class AdisyonView : UserControl
    {
        public AdisyonView()
        {
            InitializeComponent();
            DataContext = new AdisyonViewModel();
        }
    }
}
