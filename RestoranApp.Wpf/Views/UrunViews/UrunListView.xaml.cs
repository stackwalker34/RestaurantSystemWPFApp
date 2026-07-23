using RestoranApp.Wpf.ViewModels.UrunViewModels;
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

namespace RestoranApp.Wpf.Views.UrunViews
{
    /// <summary>
    /// Interaction logic for UrunListView.xaml
    /// </summary>
    public partial class UrunListView : UserControl
    {
        public UrunListView()
        {
            InitializeComponent();

            DataContext = new UrunListViewModel();
        }
    }
}
