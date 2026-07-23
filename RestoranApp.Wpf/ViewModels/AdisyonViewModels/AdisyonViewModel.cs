using RestoranApp.BusinessLayer.Concrete;
using RestoranApp.DataAccessLayer.Exceptions;
using RestoranApp.EntityLayer.Entities;
using RestoranApp.EntityLayer.Enums;
using RestoranApp.Wpf.Commands;
using RestoranApp.Wpf.Globals;
using RestoranApp.Wpf.Helpers;
using RestoranApp.Wpf.Services;
using RestoranApp.Wpf.ViewModels.Base;
using RestoranApp.Wpf.Views.MasaViews;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace RestoranApp.Wpf.ViewModels.AdisyonViewModels
{
    public class AdisyonViewModel : ObservableObject
    {
        private readonly UrunManager urunManager;
        private readonly AdisyonManager adisyonManager;
        private readonly MasaManager masaManager;
        private readonly KategoriManager kategoriManager;

        private Adisyon? aktifAdisyon;

        // "Tümü" için sabit kategori
        private static readonly Kategori TumuKategori =
            new() { Id = -1, KategoriAdi = "Tümü" };

        // ── Collections ──────────────────────────────────
        public ObservableCollection<Urun> Urunler { get; set; } = new();
        public ObservableCollection<Kategori> KategoriFiltreListesi { get; set; } = new();

        // ── Masa ─────────────────────────────────────────
        private Masa? _masa;
        public Masa? Masa
        {
            get => _masa;
            set => SetProperty(ref _masa, value);
        }

        // ── Sepet ─────────────────────────────────────────
        private ObservableCollection<AdisyonDetay> _sepet = new();
        public ObservableCollection<AdisyonDetay> Sepet
        {
            get => _sepet;
            set => SetProperty(ref _sepet, value);
        }

        private decimal _toplamTutar;
        public decimal ToplamTutar
        {
            get => _toplamTutar;
            set => SetProperty(ref _toplamTutar, value);
        }

        // ── Kategori filtresi ─────────────────────────────
        private Kategori? _selectedKategori;
        public Kategori? SelectedKategori
        {
            get => _selectedKategori;
            set
            {
                SetProperty(ref _selectedKategori, value);
                Filtrele();
            }
        }

        private string? _aramaMetni;
        public string? AramaMetni
        {
            get => _aramaMetni;
            set
            {
                SetProperty(ref _aramaMetni, value);
                Filtrele();
            }
        }

        // ── Ödeme paneli ──────────────────────────────────
        private bool _odemePaneliAcik;
        public bool OdemePaneliAcik
        {
            get => _odemePaneliAcik;
            set => SetProperty(ref _odemePaneliAcik, value);
        }

        // ── Komutlar ──────────────────────────────────────
        public ICommand UrunEkleCommand { get; set; }
        public ICommand AdetArtirCommand { get; set; }
        public ICommand AdetAzaltCommand { get; set; }
        public ICommand SiparisKaydetCommand { get; set; }
        public ICommand HesapAlCommand { get; set; }
        public ICommand OdemeTuruSecCommand { get; set; }
        public ICommand OdemeIptalCommand { get; set; }

        public AdisyonViewModel()
        {
            urunManager = new UrunManager();
            adisyonManager = new AdisyonManager();
            masaManager = new MasaManager();
            kategoriManager = new KategoriManager();

            Masa = AppSession.SelectedMasa;

            UrunEkleCommand = new RelayCommand(obj => ExceptionHandler.Run(() => UrunEkle(obj)));
            SiparisKaydetCommand = new RelayCommand(obj => ExceptionHandler.Run(() => SiparisKaydet(obj)));
            HesapAlCommand = new RelayCommand(obj => ExceptionHandler.Run(() => HesapAl(obj)));
            AdetAzaltCommand = new RelayCommand(AdetAzalt);
            AdetArtirCommand = new RelayCommand(AdetArtir);
            SiparisKaydetCommand = new RelayCommand(SiparisKaydet);
            OdemeTuruSecCommand = new RelayCommand(OdemeTuruSec);
            OdemeIptalCommand = new RelayCommand(_ => OdemePaneliAcik = false);

            LoadKategoriler();
            LoadAdisyon();
            Filtrele();
        }

        // ── Yükleme ───────────────────────────────────────
        private void LoadKategoriler()
        {
            var kategoriler = kategoriManager.GetAll();

            KategoriFiltreListesi = new ObservableCollection<Kategori>(
                new[] { TumuKategori }.Concat(kategoriler));

            OnPropertyChanged(nameof(KategoriFiltreListesi));

            // Varsayılan: Tümü
            _selectedKategori = TumuKategori;
            OnPropertyChanged(nameof(SelectedKategori));
        }

        private void LoadAdisyon()
        {
            if (Masa == null) return;

            aktifAdisyon = adisyonManager.GetByMasaId(Masa.Id);

            if (aktifAdisyon == null) return;

            Sepet = new ObservableCollection<AdisyonDetay>(
                aktifAdisyon.AdisyonDetaylar!);

            Hesapla();
        }

        // ── Filtreleme ────────────────────────────────────
        private void Filtrele()
        {
            List<Urun> urunler;

            bool tumuSecili = _selectedKategori == null
                || _selectedKategori.Id == -1;

            if (tumuSecili)
                urunler = urunManager.GetAll();
            else
                urunler = urunManager.GetByKategori(_selectedKategori!.Id);

            if (!string.IsNullOrWhiteSpace(AramaMetni))
            {
                urunler = urunler
                    .Where(x => x.UrunAdi!
                        .ToLower()
                        .Contains(AramaMetni.ToLower()))
                    .ToList();
            }

            Urunler = new ObservableCollection<Urun>(urunler);
            OnPropertyChanged(nameof(Urunler));
        }

        // ── Sepet işlemleri ───────────────────────────────
        private void UrunEkle(object? obj)
        {
            if (obj is not Urun urun) return;

            if (urun.StokAdet <= 0)
                throw new StokException(urun.UrunAdi ?? "Ürün", urun.StokAdet);

            var mevcut = Sepet.FirstOrDefault(x => x.UrunId == urun.Id);

            if (mevcut != null)
            {
                mevcut.Adet++;
            }
            else
            {
                Sepet.Add(new AdisyonDetay
                {
                    UrunId = urun.Id,
                    Urun = urun,
                    Adet = 1,
                    BirimFiyat = urun.Fiyat
                });
            }

            SepetYenile();
        }

        private void AdetArtir(object? obj)
        {
            if (obj is not AdisyonDetay detay) return;
            detay.Adet++;
            SepetYenile();
        }

        private void AdetAzalt(object? obj)
        {
            if (obj is not AdisyonDetay detay) return;

            if (detay.Adet <= 1)
                Sepet.Remove(detay);
            else
                detay.Adet--;

            SepetYenile();
        }

        private void SepetYenile()
        {
            Sepet = new ObservableCollection<AdisyonDetay>(Sepet);
            Hesapla();
        }

        private void Hesapla()
        {
            ToplamTutar = Sepet.Sum(x => x.Adet * x.BirimFiyat);
        }

        // ── Sipariş kaydet ────────────────────────────────
        private void SiparisKaydet(object? obj)
        {
            if (Masa == null || Sepet.Count == 0) return;
            if (aktifAdisyon == null)
            {
                // ✅ Navigation property'siz temiz nesneler oluştur
                var sepetTemiz = Sepet.Select(x => new AdisyonDetay
                {
                    UrunId = x.UrunId,
                    Adet = x.Adet,
                    BirimFiyat = x.BirimFiyat
                }).ToList();

                var yeniAdisyon = new Adisyon
                {
                    AcilisTarihi = DateTime.Now,
                    AktifMi = true,
                    MasaId = Masa.Id,
                    KullaniciId = AppSession.CurrentUser!.Id,
                    AdisyonDetaylar = sepetTemiz  // ← temiz liste
                };

                adisyonManager.AddAdisyon(yeniAdisyon);
                aktifAdisyon = yeniAdisyon;
            }
            else
            {
                var sepetTemiz = Sepet.Select(x => new AdisyonDetay
                {
                    Id = x.Id,  // güncelleme için Id gerekli
                    UrunId = x.UrunId,
                    Adet = x.Adet,
                    BirimFiyat = x.BirimFiyat,
                    AdisyonId = aktifAdisyon.Id
                }).ToList();

                aktifAdisyon.AdisyonDetaylar = sepetTemiz;
                adisyonManager.Update(aktifAdisyon);
            }


            Masa.DoluMu = true;
            masaManager.Update(Masa);

            SnackbarService.Show("Sipariş kaydedildi");
        }

        // ── Hesap Al → Ödeme panelini aç ─────────────────
        private void HesapAl(object? obj)
        {
            if (!CanHesapAl)
                throw new YetkiException("Hesap kapatma işlemi sadece Kasiyer ve Müdür tarafından yapılabilir.");

            if (aktifAdisyon == null)
                throw new DogrulamaException("Hesap kapatmak için önce siparişi kaydedin.");

            OdemePaneliAcik = true;
        }

        public bool CanHesapAl => AppSession.CurrentUser?.Rol == KullaniciRol.Kasiyer || AppSession.CurrentUser?.Rol == KullaniciRol.Mudur;

        // ── Ödeme türü seç → hesabı kapat ────────────────
        private void OdemeTuruSec(object? obj)
        {
            if (obj is not string odemeTuru) return;

            aktifAdisyon!.AktifMi = false;
            aktifAdisyon.KapanisTarihi = DateTime.Now;
            aktifAdisyon.OdemeTuru = odemeTuru;

            adisyonManager.Update(aktifAdisyon);

            if (Masa != null)
            {
                Masa.DoluMu = false;
                masaManager.Update(Masa);
            }

            OdemePaneliAcik = false;
            Sepet.Clear();
            ToplamTutar = 0;
            aktifAdisyon = null;

            SnackbarService.Show($"Hesap kapatıldı · {odemeTuru}");
            NavigationService.Navigate?.Invoke(new MasaListView());
        }
    }
}