using RestoranApp.BusinessLayer.Concrete;
using RestoranApp.DataAccessLayer.Exceptions;
using RestoranApp.EntityLayer.Entities;
using RestoranApp.EntityLayer.Enums;
using RestoranApp.Wpf.Commands;
using RestoranApp.Wpf.Globals;
using RestoranApp.Wpf.Helpers;
using RestoranApp.Wpf.Services;
using RestoranApp.Wpf.ViewModels.Base;
using System.Collections.ObjectModel;

namespace RestoranApp.Wpf.ViewModels.KullaniciViewModels
{
    public class KullaniciListViewModel : BaseListViewModel<Kullanici>
    {
        private readonly KullaniciManager kullaniciManager;
        public ObservableCollection<KullaniciRol> Roller { get; set; }

        private string? _adSoyad;
        public string? AdSoyad
        {
            get => _adSoyad;
            set => SetProperty(ref _adSoyad, value);
        }

        private string? _kullaniciAdi;
        public string? KullaniciAdi
        {
            get => _kullaniciAdi;
            set => SetProperty(ref _kullaniciAdi, value);
        }

        private string? _sifre;
        public string? Sifre
        {
            get => _sifre;
            set => SetProperty(ref _sifre, value);
        }

        private KullaniciRol _selectedRol;
        public KullaniciRol SelectedRol
        {
            get => _selectedRol;
            set => SetProperty(ref _selectedRol, value);
        }

        // SelectedItem override — satıra tıklayınca formu doldur
        public new Kullanici? SelectedItem
        {
            get => base.SelectedItem;
            set
            {
                base.SelectedItem = value;
                if (value != null)
                    FormDoldur(value);
                else
                    Temizle();
            }
        }

        public KullaniciListViewModel()
        {
            kullaniciManager = new KullaniciManager();
            Roller = new ObservableCollection<KullaniciRol>(
                Enum.GetValues(typeof(KullaniciRol)).Cast<KullaniciRol>());

            RefreshCommand = new RelayCommand(Refresh);
            InsertCommand = new RelayCommand(obj => ExceptionHandler.Run(() => Insert(obj)));
            UpdateCommand = new RelayCommand(obj => ExceptionHandler.Run(() => Update(obj)));
            DeleteCommand = new RelayCommand(obj => ExceptionHandler.Run(() => Delete(obj)));

            _ = LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            var data = await Task.Run(() => kullaniciManager.GetAll());
            Items = new ObservableCollection<Kullanici>(data);
        }

        private void Refresh(object? obj) => _ = LoadDataAsync();

        private void Insert(object? obj)
        {
            Kullanici kullanici = new()
            {
                AdSoyad = AdSoyad,
                KullaniciAdi = KullaniciAdi,
                Sifre = Sifre,
                Rol = SelectedRol
            };
            kullaniciManager.Add(kullanici);
            SnackbarService.Show("Kullanıcı eklendi");
            _ = LoadDataAsync();
            Temizle();
        }

        private void Update(object? obj)
        {

            if (string.IsNullOrWhiteSpace(AdSoyad))
                throw new DogrulamaException("Ad soyad boş bırakılamaz.");
            if (string.IsNullOrWhiteSpace(KullaniciAdi))
                throw new DogrulamaException("Kullanıcı adı boş bırakılamaz.");
            if (string.IsNullOrWhiteSpace(Sifre))
                throw new DogrulamaException("Şifre boş bırakılamaz.");

            if (SelectedItem == null) return;

            SelectedItem.AdSoyad = AdSoyad;
            SelectedItem.KullaniciAdi = KullaniciAdi;
            SelectedItem.Sifre = Sifre;
            SelectedItem.Rol = SelectedRol;

            kullaniciManager.Update(SelectedItem);
            SnackbarService.Show("Kullanıcı güncellendi");
            _ = LoadDataAsync();
            Temizle();
        }

        private void Delete(object? obj)
        {
            if (SelectedItem == null)
                throw new DogrulamaException("Silmek için listeden bir kullanıcı seçin.");

            if (SelectedItem.Id == AppSession.CurrentUser?.Id)
                throw new YetkiException("Kendi hesabınızı silemezsiniz.");
            kullaniciManager.Delete(SelectedItem);
            SnackbarService.Show("Kullanıcı silindi");
            _ = LoadDataAsync();
            Temizle();
        }

        private void FormDoldur(Kullanici k)
        {
            AdSoyad = k.AdSoyad;
            KullaniciAdi = k.KullaniciAdi;
            Sifre = k.Sifre;
            SelectedRol = k.Rol;
        }

        private void Temizle()
        {
            AdSoyad = string.Empty;
            KullaniciAdi = string.Empty;
            Sifre = string.Empty;
            SelectedRol = default;
        }
    }
}