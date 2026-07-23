using RestoranApp.Wpf.Globals;
using RestoranApp.Wpf.Services;
using RestoranApp.Wpf.ViewModels;
using RestoranApp.Wpf.Views.LoginViews;
using System.Windows;
using System.Windows.Input;

namespace RestoranApp.Wpf.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainSnackbar.MessageQueue = SnackbarService.MessageQueue;
            DataContext = new MainViewModel();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                ToggleMaximize();
            }
            else
            {
                DragMove();
            }
        }

        // Küçült
        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        // Büyüt / Geri al
        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        {
            ToggleMaximize();
        }

        private void ToggleMaximize()
        {
            WindowState = WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
        }

        // Uygulamayı kapat (sadece uygulamayı kapatır)
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        // Çıkış yap butonu — onay ister
        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Uygulamayı kapatmak istediğinize emin misiniz?",
                "Çıkış",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void Maximize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void KullaniciDegistirButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = (MainViewModel)DataContext;
            vm.IsProfilMenuAcik = false;

            var loginView = new LoginView();
            AppSession.CurrentUser = null;

            if (loginView.ShowDialog() == true)
            {
                // Yeni kullanıcı girdi — UI'ı güncelle
                vm.KullaniciYenile();

                // Dashboard'a dön
                vm.DashboardViewCommand.Execute(null);
            }
            else
            {
                // İptal edildi — uygulamayı kapat
                Application.Current.Shutdown();
            }
        }
    }
}
