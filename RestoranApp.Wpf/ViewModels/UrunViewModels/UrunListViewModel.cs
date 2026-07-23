using Microsoft.Win32;
using RestoranApp.BusinessLayer.Concrete;
using RestoranApp.DataAccessLayer.Exceptions;
using RestoranApp.EntityLayer.Entities;
using RestoranApp.Wpf.Commands;
using RestoranApp.Wpf.Helpers;
using RestoranApp.Wpf.Services;
using RestoranApp.Wpf.ViewModels.Base;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;

namespace RestoranApp.Wpf.ViewModels.UrunViewModels
{
    public class UrunListViewModel : BaseListViewModel<Urun>
    {
        private readonly UrunManager urunManager;
        private readonly KategoriManager kategoriManager;
        private bool _isLoading;

        // "Tümü" için özel sabit kategori
        private static readonly Kategori TumuKategori = new() { Id = -1, KategoriAdi = "Tümü" };

        // Collections
        public ObservableCollection<Kategori> Kategoriler { get; set; } = new();
        public ObservableCollection<Kategori> KategoriFiltreListesi { get; set; } = new();
        public ObservableCollection<Urun> FilteredItems { get; set; } = new();

        // ── Ürün form alanları ──────────────────────────
        private string? _urunAdi;
        public string? UrunAdi
        {
            get => _urunAdi;
            set => SetProperty(ref _urunAdi, value);
        }

        private decimal _fiyat;
        public decimal Fiyat
        {
            get => _fiyat;
            set => SetProperty(ref _fiyat, value);
        }

        private int _stokAdet;
        public int StokAdet
        {
            get => _stokAdet;
            set => SetProperty(ref _stokAdet, value);
        }

        private string? _resimYolu;
        public string? ResimYolu
        {
            get => _resimYolu;
            set => SetProperty(ref _resimYolu, value);
        }

        private Kategori? _selectedKategori;
        public Kategori? SelectedKategori
        {
            get => _selectedKategori;
            set => SetProperty(ref _selectedKategori, value);
        }

        // ── Kategori filtresi ───────────────────────────
        private Kategori? _activeKategoriFilter;
        public Kategori? ActiveKategoriFilter
        {
            get => _activeKategoriFilter;
            set
            {
                SetProperty(ref _activeKategoriFilter, value);
                ApplyFilter();
            }
        }

        // ── Kategori yönetimi ───────────────────────────
        private string? _kategoriAdi;
        public string? KategoriAdi
        {
            get => _kategoriAdi;
            set => SetProperty(ref _kategoriAdi, value);
        }

        private Kategori? _selectedKategoriForEdit;
        public Kategori? SelectedKategoriForEdit
        {
            get => _selectedKategoriForEdit;
            set
            {
                SetProperty(ref _selectedKategoriForEdit, value);
                if (value != null && value.Id != -1)
                    KategoriAdi = value.KategoriAdi;
            }
        }

        // ── SelectedItem override: tıklayınca formu doldur
        public new Urun? SelectedItem
        {
            get => base.SelectedItem;
            set
            {
                base.SelectedItem = value;
                if (value != null) FormDoldur(value);
            }
        }

        // ── Komutlar ────────────────────────────────────
        public ICommand ResimSecCommand { get; set; }
        public ICommand KategoriInsertCommand { get; set; }
        public ICommand KategoriUpdateCommand { get; set; }
        public ICommand KategoriDeleteCommand { get; set; }

        public UrunListViewModel()
        {
            urunManager = new UrunManager();
            kategoriManager = new KategoriManager();

            RefreshCommand = new RelayCommand(Refresh);
            InsertCommand = new RelayCommand(obj => ExceptionHandler.Run(() => Insert(obj)));  
            UpdateCommand = new RelayCommand(obj => ExceptionHandler.Run(() => Update(obj)));
            DeleteCommand = new RelayCommand(obj => ExceptionHandler.Run(() => Delete(obj)));
            ResimSecCommand = new RelayCommand(ResimSec);
            KategoriInsertCommand = new RelayCommand(KategoriInsert);
            KategoriUpdateCommand = new RelayCommand(KategoriUpdate);
            KategoriDeleteCommand = new RelayCommand(KategoriDelete);

            _ = LoadDataAsync();
        }

        // ── Veri yükleme ─────────────────────────────────
        private async Task LoadDataAsync()
        {
          

            var prevFilterId = _activeKategoriFilter?.Id;

            var urunler = await Task.Run(() => urunManager.GetAll());
            var kategoriler = await Task.Run(() => kategoriManager.GetAll());

            Items = new ObservableCollection<Urun>(urunler);

            Kategoriler = new ObservableCollection<Kategori>(kategoriler);
            OnPropertyChanged(nameof(Kategoriler));

            KategoriFiltreListesi = new ObservableCollection<Kategori>(
                new[] { TumuKategori }.Concat(kategoriler));
            OnPropertyChanged(nameof(KategoriFiltreListesi));

            // Filtre konumunu koru
            _activeKategoriFilter = prevFilterId == null || prevFilterId == -1
                ? TumuKategori
                : KategoriFiltreListesi.FirstOrDefault(k => k.Id == prevFilterId) ?? TumuKategori;

            OnPropertyChanged(nameof(ActiveKategoriFilter));
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            if (Items == null) return;

            var filtered = _activeKategoriFilter == null || _activeKategoriFilter.Id == -1
                ? Items
                : Items.Where(x => x.KategoriId == _activeKategoriFilter.Id);

            FilteredItems = new ObservableCollection<Urun>(filtered);
            OnPropertyChanged(nameof(FilteredItems));
        }

        private void Refresh(object? obj) => _ = LoadDataAsync();

        // ── Ürün CRUD ────────────────────────────────────
        private void Insert(object? obj)
        {
            if (string.IsNullOrWhiteSpace(UrunAdi))
                throw new DogrulamaException("Ürün adı boş bırakılamaz.");
            if (Fiyat <= 0)
                throw new DogrulamaException("Fiyat sıfır veya negatif olamaz.");
            if (StokAdet < 0)
                throw new DogrulamaException("Stok adedi negatif olamaz.");
            if (SelectedKategori == null)
                throw new DogrulamaException("Lütfen bir kategori seçin.");

            urunManager.Add(new Urun
            {
                UrunAdi = UrunAdi,
                Fiyat = Fiyat,
                StokAdet = StokAdet,
                KategoriId = SelectedKategori.Id,
                ResimYolu = ResimYolu
            });

            SnackbarService.Show("Ürün eklendi");
            _ = LoadDataAsync();
            Clear();
        }

        private void Update(object? obj)
        {
            if (SelectedItem == null)
                throw new DogrulamaException("Güncellemek için bir ürün seçin.");
            if (string.IsNullOrWhiteSpace(UrunAdi))
                throw new DogrulamaException("Ürün adı boş bırakılamaz.");
            if (Fiyat <= 0)
                throw new DogrulamaException("Fiyat sıfır veya negatif olamaz.");

            SelectedItem.UrunAdi = UrunAdi;
            SelectedItem.Fiyat = Fiyat;
            SelectedItem.StokAdet = StokAdet;
            SelectedItem.ResimYolu = ResimYolu;
            if (SelectedKategori != null)
                SelectedItem.KategoriId = SelectedKategori.Id;

            SelectedItem.Kategori = null; // ← bunu ekle, tracking çakışmasını önler

            urunManager.Update(SelectedItem);
            SnackbarService.Show("Ürün güncellendi");
            _ = LoadDataAsync();
            Clear();
        }

        private void Delete(object? obj)
        {
            if (SelectedItem == null) return;
            urunManager.Delete(SelectedItem);
            SnackbarService.Show("Ürün silindi");
            _ = LoadDataAsync();
            Clear();
        }

        // ── Resim seçme ──────────────────────────────────
        private void ResimSec(object? obj)
        {
            OpenFileDialog dialog = new()
            {
                Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Ürün Resmi Seç"
            };

            if (dialog.ShowDialog() != true) return;

            string imagesDir = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Images");
            Directory.CreateDirectory(imagesDir);

            string fileName = Guid.NewGuid() + Path.GetExtension(dialog.FileName);
            string destPath = Path.Combine(imagesDir, fileName);
            File.Copy(dialog.FileName, destPath, overwrite: true);

            ResimYolu = destPath;
        }

        // ── Kategori CRUD ────────────────────────────────
        private void KategoriInsert(object? obj)
        {
            if (string.IsNullOrWhiteSpace(KategoriAdi)) return;
            kategoriManager.Add(new Kategori { KategoriAdi = KategoriAdi });
            SnackbarService.Show("Kategori eklendi");
            KategoriAdi = string.Empty;
            _ = LoadDataAsync();
        }

        private void KategoriUpdate(object? obj)
        {
            if (SelectedKategoriForEdit == null || SelectedKategoriForEdit.Id == -1) return;
            if (string.IsNullOrWhiteSpace(KategoriAdi)) return;
            SelectedKategoriForEdit.KategoriAdi = KategoriAdi;
            kategoriManager.Update(SelectedKategoriForEdit);
            SnackbarService.Show("Kategori güncellendi");
            _ = LoadDataAsync();
        }

        private void KategoriDelete(object? obj)
        {
            if (SelectedKategoriForEdit == null || SelectedKategoriForEdit.Id == -1) return;
            kategoriManager.Delete(SelectedKategoriForEdit);
            SnackbarService.Show("Kategori silindi");
            SelectedKategoriForEdit = null;
            KategoriAdi = string.Empty;
            _ = LoadDataAsync();
        }

        // ── Yardımcı ─────────────────────────────────────
        private void FormDoldur(Urun u)
        {
            UrunAdi = u.UrunAdi;
            Fiyat = u.Fiyat;
            StokAdet = u.StokAdet;
            ResimYolu = u.ResimYolu;
            SelectedKategori = Kategoriler.FirstOrDefault(k => k.Id == u.KategoriId);
        }

        private void Clear()
        {
            UrunAdi = string.Empty;
            Fiyat = 0;
            StokAdet = 0;
            ResimYolu = null;
            SelectedKategori = null;
            base.SelectedItem = null;
        }
    }
}