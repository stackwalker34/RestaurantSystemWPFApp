using RestoranApp.BusinessLayer.Concrete;
using RestoranApp.DataAccessLayer.Exceptions;
using RestoranApp.EntityLayer.Entities;
using RestoranApp.Wpf.Commands;
using RestoranApp.Wpf.Globals;
using RestoranApp.Wpf.ViewModels.Base;
using System.Windows.Input;

namespace RestoranApp.Wpf.ViewModels.LoginViewModels
{
    public class LoginViewModel : ObservableObject
    {
        private readonly KullaniciManager kullaniciManager;
        public ICommand LoginCommand { get; set; }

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

        public LoginViewModel()
        {
            kullaniciManager = new KullaniciManager();
            LoginCommand = new RelayCommand(Login);
        }

        private void Login(object? obj)
        {
            // ── Doğrulama ─────────────────────────────────
            if (string.IsNullOrWhiteSpace(KullaniciAdi))
                throw new DogrulamaException("Kullanıcı adı boş bırakılamaz.");

            if (string.IsNullOrWhiteSpace(Sifre))
                throw new DogrulamaException("Şifre boş bırakılamaz.");

            // ── Kimlik doğrulama ──────────────────────────
            Kullanici? kullanici = kullaniciManager.Login(KullaniciAdi, Sifre);

            if (kullanici == null)
                throw new KayitBulunamadiException("Kullanıcı adı veya şifre hatalı.");

            AppSession.CurrentUser = kullanici;
        }
    }
}