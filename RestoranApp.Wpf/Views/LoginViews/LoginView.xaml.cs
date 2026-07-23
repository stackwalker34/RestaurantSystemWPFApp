using RestoranApp.DataAccessLayer.Exceptions;
using RestoranApp.Wpf.Globals;
using RestoranApp.Wpf.ViewModels.LoginViewModels;
using System.Windows;
using System.Windows.Input;

namespace RestoranApp.Wpf.Views.LoginViews
{
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();
            DataContext = new LoginViewModel();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                TryLogin();
        }

        private void GirisYapButton_Click(object sender, RoutedEventArgs e)
        {
            TryLogin();
        }

        private void TryLogin()
        {
            HataMesaji.Visibility = Visibility.Collapsed;

            try
            {
                var vm = (LoginViewModel)DataContext;
                vm.Sifre = SifreBox.Password;
                vm.LoginCommand.Execute(null);

                // Başarılı giriş
                if (AppSession.CurrentUser != null)
                {
                    DialogResult = true;
                }
            }
            catch (DogrulamaException ex)
            {
                // Boş alan hatası
                GosterHata(ex.Message);
                SifreBox.Focus();
            }
            catch (KayitBulunamadiException ex)
            {
                // Yanlış bilgi hatası
                GosterHata(ex.Message);
                SifreBox.Clear();
                SifreBox.Focus();
            }
            catch (RestoranAppException ex)
            {
                GosterHata(ex.Message);
            }
        }

        private void GosterHata(string mesaj)
        {
            HataMesaji.Text = mesaj;
            HataMesaji.Visibility = Visibility.Visible;
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}