using RestoranApp.BusinessLayer.Concrete;
using RestoranApp.EntityLayer.Entities;
using RestoranApp.Wpf.Commands;
using RestoranApp.Wpf.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace RestoranApp.Wpf.ViewModels.DashboardViewModels
{
    // Bugünkü sipariş özeti için display modeli
    public class SiparisOzet
    {
        public string? MasaAdi { get; set; }
        public string? KullaniciAdSoyad { get; set; }
        public string? OdemeTuru { get; set; }
        public DateTime? KapanisTarihi { get; set; }
        public decimal ToplamTutar { get; set; }
    }

    public class DashboardViewModel : ObservableObject
    {
        private readonly MasaManager masaManager;
        private readonly UrunManager urunManager;
        private readonly AdisyonManager adisyonManager;

        // ── Stat sayıları ────────────────────────────────
        private int _aktifMasaSayisi;
        public int AktifMasaSayisi
        {
            get => _aktifMasaSayisi;
            set => SetProperty(ref _aktifMasaSayisi, value);
        }

        private int _urunSayisi;
        public int UrunSayisi
        {
            get => _urunSayisi;
            set => SetProperty(ref _urunSayisi, value);
        }

        private int _bugunkuSiparisSayisi;
        public int BugunkuSiparisSayisi
        {
            get => _bugunkuSiparisSayisi;
            set => SetProperty(ref _bugunkuSiparisSayisi, value);
        }

        private string _gunlukCiro = "0 ₺";
        public string GunlukCiro
        {
            get => _gunlukCiro;
            set => SetProperty(ref _gunlukCiro, value);
        }

        private string _enCokSatanUrun = "-";
        public string EnCokSatanUrun
        {
            get => _enCokSatanUrun;
            set => SetProperty(ref _enCokSatanUrun, value);
        }

        private int _kritikStokSayisi;
        public int KritikStokSayisi
        {
            get => _kritikStokSayisi;
            set => SetProperty(ref _kritikStokSayisi, value);
        }

        // ── Detail panel ─────────────────────────────────
        private string? _activeDetailType;
        public string? ActiveDetailType
        {
            get => _activeDetailType;
            set
            {
                SetProperty(ref _activeDetailType, value);
                OnPropertyChanged(nameof(IsDetailVisible));
                OnPropertyChanged(nameof(ShowAktifMasaPanel));
                OnPropertyChanged(nameof(ShowUrunPanel));
                OnPropertyChanged(nameof(ShowSiparisPanel));
                OnPropertyChanged(nameof(ShowKritikStokPanel));
            }
        }

        public bool IsDetailVisible => ActiveDetailType != null;
        public bool ShowAktifMasaPanel => ActiveDetailType == "AktifMasalar";
        public bool ShowUrunPanel => ActiveDetailType == "Urunler";
        public bool ShowSiparisPanel => ActiveDetailType == "Siparisler";
        public bool ShowKritikStokPanel => ActiveDetailType == "KritikStok";

        private string _detailTitle = "";
        public string DetailTitle
        {
            get => _detailTitle;
            set => SetProperty(ref _detailTitle, value);
        }

        // ── Detail collections ───────────────────────────
        public ObservableCollection<Masa> AktifMasaListesi { get; set; } = new();
        public ObservableCollection<Urun> UrunListesi { get; set; } = new();
        public ObservableCollection<SiparisOzet> SiparisListesi { get; set; } = new();
        public ObservableCollection<Urun> KritikStokListesi { get; set; } = new();

        // ── Komutlar ─────────────────────────────────────
        public ICommand ShowAktifMasalarCommand { get; set; }
        public ICommand ShowUrunlerCommand { get; set; }
        public ICommand ShowSiparislerCommand { get; set; }
        public ICommand ShowKritikStokCommand { get; set; }
        public ICommand CloseDetailCommand { get; set; }
        public ICommand RefreshCommand { get; set; }

        public DashboardViewModel()
        {
            masaManager = new MasaManager();
            urunManager = new UrunManager();
            adisyonManager = new AdisyonManager();

            ShowAktifMasalarCommand = new RelayCommand(_ => OpenPanel("AktifMasalar", "Aktif Masalar"));
            ShowUrunlerCommand = new RelayCommand(_ => OpenPanel("Urunler", "Ürün Listesi"));
            ShowSiparislerCommand = new RelayCommand(_ => OpenPanel("Siparisler", "Bugünkü Siparişler"));
            ShowKritikStokCommand = new RelayCommand(_ => OpenPanel("KritikStok", "Kritik Stok Ürünleri"));
            CloseDetailCommand = new RelayCommand(_ => ActiveDetailType = null);
            RefreshCommand = new RelayCommand(_ => _ = LoadAsync());

            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var masalar = await Task.Run(() => masaManager.GetAll());
            var urunler = await Task.Run(() => urunManager.GetAll());
            var raporlar = await Task.Run(() => adisyonManager.GetRaporlar());

            // ── Stat hesapları ────────────────────────────
            AktifMasaSayisi = masalar.Count(m => m.DoluMu);
            UrunSayisi = urunler.Count;

            var bugun = raporlar
                .Where(a => (a.KapanisTarihi ?? a.AcilisTarihi).Date == DateTime.Today)
                .ToList();

            BugunkuSiparisSayisi = bugun.Count;

            decimal ciro = bugun
                .Sum(a => a.AdisyonDetaylar?
                    .Sum(d => d.Adet * d.BirimFiyat) ?? 0);
            GunlukCiro = $"{ciro:N2} ₺";

            EnCokSatanUrun = raporlar
                .SelectMany(a => a.AdisyonDetaylar ?? Enumerable.Empty<AdisyonDetay>())
                .GroupBy(d => d.Urun?.UrunAdi ?? "?")
                .OrderByDescending(g => g.Sum(d => d.Adet))
                .FirstOrDefault()?.Key ?? "-";

            KritikStokSayisi = urunler.Count(u => u.StokAdet <= 5);

            // ── Detail koleksiyonları ─────────────────────
            AktifMasaListesi = new ObservableCollection<Masa>(
                masalar.Where(m => m.DoluMu));
            OnPropertyChanged(nameof(AktifMasaListesi));

            UrunListesi = new ObservableCollection<Urun>(urunler);
            OnPropertyChanged(nameof(UrunListesi));

            SiparisListesi = new ObservableCollection<SiparisOzet>(
                bugun.Select(a => new SiparisOzet
                {
                    MasaAdi = a.Masa?.MasaAdi,
                    KullaniciAdSoyad = a.Kullanici?.AdSoyad,
                    OdemeTuru = a.OdemeTuru,
                    KapanisTarihi = a.KapanisTarihi,
                    ToplamTutar = a.AdisyonDetaylar?
                        .Sum(d => d.Adet * d.BirimFiyat) ?? 0
                }));
            OnPropertyChanged(nameof(SiparisListesi));

            KritikStokListesi = new ObservableCollection<Urun>(
                urunler.Where(u => u.StokAdet <= 5)
                       .OrderBy(u => u.StokAdet));
            OnPropertyChanged(nameof(KritikStokListesi));
        }

        private void OpenPanel(string panelType, string title)
        {
            DetailTitle = title;
            ActiveDetailType = panelType;
        }
    }
}