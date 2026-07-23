using RestoranApp.Wpf.ViewModels.MasaViewModels;
using System.Windows.Controls;

namespace RestoranApp.Wpf.Views.MasaViews
{
    /// <summary>
    /// Interaction logic for MasaListView.xaml
    /// </summary>
    public partial class MasaListView : UserControl
    {
        public MasaListView()
        {
            InitializeComponent();
            DataContext = new MasaListViewModel();
        }
    }
}
