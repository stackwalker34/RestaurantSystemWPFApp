using RestoranApp.EntityLayer.Entities;
using RestoranApp.EntityLayer.Enums;
using RestoranApp.Wpf.Commands;
using RestoranApp.Wpf.Globals;
using RestoranApp.Wpf.ViewModels.Base;
using RestoranApp.Wpf.Views.DashboardViews;
using RestoranApp.Wpf.Views.AdisyonViews;
using RestoranApp.Wpf.Views.KategoriViews;
using RestoranApp.Wpf.Views.MasaViews;
using RestoranApp.Wpf.Views.UrunViews;
using RestoranApp.Wpf.Views.KullaniciViews;
using RestoranApp.Wpf.Views.RaporViews;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using RestoranApp.Wpf.Services;

namespace RestoranApp.Wpf.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        private UserControl? _currentView;

        public UserControl? CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        private bool _isMudur;

        public bool IsMudur
        {
            get => _isMudur;
            set => SetProperty(ref _isMudur, value);
        }

        public string CurrentUserName => AppSession.CurrentUser?.AdSoyad ?? "Kullanıcı";
        public string CurrentUserRole => AppSession.CurrentUser?.Rol == KullaniciRol.Mudur ? "Müdür" : "Kasiyer";

        public ICommand MasaViewCommand { get; set; }
        public ICommand UrunViewCommand { get; set; }
        public ICommand KategoriViewCommand { get; set; }
        public ICommand DashboardViewCommand { get; set; }
        public ICommand KullaniciViewCommand { get; set; }
        public ICommand RaporViewCommand { get; set; }
        public ICommand ToggleThemeCommand { get; set; }
        public ICommand ProfilMenuToggleCommand { get; set; }

        public MainViewModel()
        {
            MasaViewCommand = new RelayCommand(OpenMasaView);
            KategoriViewCommand = new RelayCommand(OpenKategoriView);
            UrunViewCommand = new RelayCommand(OpenUrunView);
            DashboardViewCommand = new RelayCommand(OpenDashboardView);
            ProfilMenuToggleCommand = new RelayCommand(_ => IsProfilMenuAcik = !IsProfilMenuAcik);
            RaporViewCommand = new RelayCommand(OpenRaporView);
            CurrentView = new DashboardView();
            KullaniciViewCommand = new RelayCommand(OpenKullaniciView);
            ToggleThemeCommand = new RelayCommand(ToggleTheme);
            NavigationService.Navigate = ChangeView;

            CheckUserRole();

        }

        public void KullaniciYenile()
        {
            OnPropertyChanged(nameof(CurrentUserName));
            OnPropertyChanged(nameof(CurrentUserRole));
            IsMudur = AppSession.CurrentUser?.Rol == KullaniciRol.Mudur;
        }


        private void ToggleTheme(object? obj)
        {
            ThemeService.ToggleTheme();
        }

        private void OpenRaporView(object? obj)
        {
            if (AppSession.CurrentUser?.Rol
                != KullaniciRol.Mudur)
                return;

            CurrentView = new RaporView();
        }

        private void OpenKullaniciView(object? obj)
        {
            if (AppSession.CurrentUser?.Rol != KullaniciRol.Mudur)
                return;

            CurrentView = new KullaniciListView();
        }

        private void OpenDashboardView(object? obj)
        {
            CurrentView = new DashboardView();
        }

        private void ChangeView(UserControl userControl)
        {
            CurrentView = userControl;
        }

        public void OpenAdisyon(Masa masa)
        {
            AppSession.SelectedMasa = masa;

            CurrentView = new AdisyonView();
        }

        private void OpenMasaView(object? obj)
        {
            CurrentView = new MasaListView();
        }

        private void OpenKategoriView(object? obj)
        {
            CurrentView = new KategoriListView();
        }

        private void OpenUrunView(object? obj)
        {
            CurrentView = new UrunListView();
        }

        private bool _isProfilMenuAcik;
        public bool IsProfilMenuAcik
        {
            get => _isProfilMenuAcik;
            set => SetProperty(ref _isProfilMenuAcik, value);
        }

        private void CheckUserRole()
        {
            if (AppSession.CurrentUser?.Rol == KullaniciRol.Mudur)
                IsMudur = true;
        }
    }
}
