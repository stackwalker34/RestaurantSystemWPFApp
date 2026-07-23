using RestoranApp.BusinessLayer.Concrete;
using RestoranApp.EntityLayer.Entities;
using RestoranApp.Wpf.Commands;
using RestoranApp.Wpf.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace RestoranApp.Wpf.ViewModels.RaporViewModels
{
    // Rapor satırı için display modeli
    public class RaporItem
    {
        public string? MasaAdi { get; set; }
        public string? KullaniciAdSoyad { get; set; }
        public string? OdemeTuru { get; set; }
        public DateTime AcilisTarihi { get; set; }
        public DateTime? KapanisTarihi { get; set; }
        public decimal BrutTutar { get; set; }

        public decimal Kdv => Math.Round(BrutTutar * 0.10m, 2);
        public decimal NetTutar => Math.Round(BrutTutar * 0.90m, 2);

        // Süre (dakika cinsinden)
        public string Sure => KapanisTarihi.HasValue
            ? $"{(int)(KapanisTarihi.Value - AcilisTarihi).TotalMinutes} dk"
            : "-";
    }

    public class RaporViewModel : ObservableObject
    {
        private readonly AdisyonManager adisyonManager;

        private List<RaporItem> _tumRaporlar = new();

        // ── Ana koleksiyon ────────────────────────────────
        private ObservableCollection<RaporItem> _raporlar = new();
        public ObservableCollection<RaporItem> Raporlar
        {
            get => _raporlar;
            set => SetProperty(ref _raporlar, value);
        }

        // ── Finansal özet ─────────────────────────────────
        private decimal _brutCiro;
        public decimal BrutCiro
        {
            get => _brutCiro;
            set => SetProperty(ref _brutCiro, value);
        }

        private decimal _kdv;
        public decimal Kdv
        {
            get => _kdv;
            set => SetProperty(ref _kdv, value);
        }

        private decimal _netKar;
        public decimal NetKar
        {
            get => _netKar;
            set => SetProperty(ref _netKar, value);
        }

        private int _toplamSiparisSayisi;
        public int ToplamSiparisSayisi
        {
            get => _toplamSiparisSayisi;
            set => SetProperty(ref _toplamSiparisSayisi, value);
        }

        private decimal _ortalamaSiparis;
        public decimal OrtalamaSiparis
        {
            get => _ortalamaSiparis;
            set => SetProperty(ref _ortalamaSiparis, value);
        }

        // ── Filtre ───────────────────────────────────────
        private string _selectedFilter = "Bugün";
        public string SelectedFilter
        {
            get => _selectedFilter;
            set
            {
                SetProperty(ref _selectedFilter, value);
                ApplyFilter();
            }
        }

        public List<string> FilterOptions { get; } =
            new() { "Bugün", "Bu Hafta", "Bu Ay", "Tümü" };

        // ── Ödeme türü dağılımı ───────────────────────────
        private string _nakitToplam = "0 ₺";
        public string NakitToplam
        {
            get => _nakitToplam;
            set => SetProperty(ref _nakitToplam, value);
        }

        private string _kartToplam = "0 ₺";
        public string KartToplam
        {
            get => _kartToplam;
            set => SetProperty(ref _kartToplam, value);
        }

        private string _diger = "0 ₺";
        public string DigerToplam
        {
            get => _diger;
            set => SetProperty(ref _diger, value);
        }

        // ── Komutlar ─────────────────────────────────────
        public ICommand RefreshCommand { get; set; }

        public RaporViewModel()
        {
            adisyonManager = new AdisyonManager();
            RefreshCommand = new RelayCommand(_ => _ = LoadAsync());
            _ = LoadAsync();
        }

        private async Task LoadAsync()
        {
            var adisyonlar = await Task.Run(() => adisyonManager.GetRaporlar());

            _tumRaporlar = adisyonlar.Select(a => new RaporItem
            {
                MasaAdi = a.Masa?.MasaAdi,
                KullaniciAdSoyad = a.Kullanici?.AdSoyad,
                OdemeTuru = a.OdemeTuru ?? "Belirtilmemiş",
                AcilisTarihi = a.AcilisTarihi,
                KapanisTarihi = a.KapanisTarihi,
                BrutTutar = a.AdisyonDetaylar?
                    .Sum(d => d.Adet * d.BirimFiyat) ?? 0
            }).ToList();

            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var bugun = DateTime.Today;

            IEnumerable<RaporItem> filtered = SelectedFilter switch
            {
                "Bugün" => _tumRaporlar.Where(r =>
                    (r.KapanisTarihi ?? r.AcilisTarihi).Date == bugun),
                "Bu Hafta" => _tumRaporlar.Where(r =>
                    (r.KapanisTarihi ?? r.AcilisTarihi).Date >= bugun.AddDays(-(int)bugun.DayOfWeek + 1)),
                "Bu Ay" => _tumRaporlar.Where(r =>
                    (r.KapanisTarihi ?? r.AcilisTarihi).Year == bugun.Year &&
                    (r.KapanisTarihi ?? r.AcilisTarihi).Month == bugun.Month),
                _ => _tumRaporlar
            };

            var liste = filtered.OrderByDescending(r => r.KapanisTarihi).ToList();

            Raporlar = new ObservableCollection<RaporItem>(liste);

            // ── Finansal hesaplar ─────────────────────────
            BrutCiro = liste.Sum(r => r.BrutTutar);
            Kdv = Math.Round(BrutCiro * 0.10m, 2);
            NetKar = Math.Round(BrutCiro - Kdv, 2);
            ToplamSiparisSayisi = liste.Count;
            OrtalamaSiparis = liste.Count > 0
                ? Math.Round(BrutCiro / liste.Count, 2) : 0;

            // ── Ödeme türü dağılımı ───────────────────────
            NakitToplam = $"{liste.Where(r => r.OdemeTuru == "Nakit").Sum(r => r.BrutTutar):N2} ₺";
            KartToplam = $"{liste.Where(r => r.OdemeTuru == "Kredi Kartı").Sum(r => r.BrutTutar):N2} ₺";
            DigerToplam = $"{liste.Where(r => r.OdemeTuru != "Nakit" && r.OdemeTuru != "Kredi Kartı").Sum(r => r.BrutTutar):N2} ₺";
        }
    }
}