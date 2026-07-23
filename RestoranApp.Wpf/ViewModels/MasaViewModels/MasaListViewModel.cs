using RestoranApp.BusinessLayer.Concrete;
using RestoranApp.DataAccessLayer.Exceptions;
using RestoranApp.EntityLayer.Entities;
using RestoranApp.EntityLayer.Enums;
using RestoranApp.Wpf.Commands;
using RestoranApp.Wpf.Globals;
using RestoranApp.Wpf.Helpers;
using RestoranApp.Wpf.Services;
using RestoranApp.Wpf.ViewModels.Base;
using RestoranApp.Wpf.Views.AdisyonViews;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace RestoranApp.Wpf.ViewModels.MasaViewModels
{
    public class BolumFloorItem
    {
        public int Id { get; set; }
        public string? BolumAdi { get; set; }
        public string Renk { get; set; } = "#1565C0";
        public ObservableCollection<Masa> Masalar { get; set; } = new();
    }

    public class MasaListViewModel : BaseListViewModel<Masa>
    {
        private readonly MasaManager masaManager;
        private readonly BolumManager bolumManager;

        private static readonly string[] BolumRenkleri =
        {
            "#1565C0", "#2E7D32", "#6A1B9A", "#E65100",
            "#00838F", "#AD1457", "#558B2F", "#4527A0"
        };
        private int _renkIndex = 0;

        public ObservableCollection<BolumFloorItem> Bolumler { get; set; } = new();
        public ObservableCollection<Bolum> BolumListesi { get; set; } = new();

        private string? _masaAdi;
        public string? MasaAdi
        {
            get => _masaAdi;
            set => SetProperty(ref _masaAdi, value);
        }

        private Bolum? _selectedBolum;
        public Bolum? SelectedBolum
        {
            get => _selectedBolum;
            set => SetProperty(ref _selectedBolum, value);
        }

        private string? _selectedMasaInfo;
        public string? SelectedMasaInfo
        {
            get => _selectedMasaInfo;
            set => SetProperty(ref _selectedMasaInfo, value);
        }

        private string? _bolumAdi;
        public string? BolumAdi
        {
            get => _bolumAdi;
            set => SetProperty(ref _bolumAdi, value);
        }

        private Bolum? _selectedBolumForEdit;
        public Bolum? SelectedBolumForEdit
        {
            get => _selectedBolumForEdit;
            set
            {
                SetProperty(ref _selectedBolumForEdit, value);
                if (value != null) BolumAdi = value.BolumAdi;
            }
        }

        public ICommand OpenAdisyonCommand { get; set; }
        public ICommand SelectMasaCommand { get; set; }
        public ICommand UpdateCommand { get; set; }
        public ICommand BolumInsertCommand { get; set; }
        public ICommand BolumUpdateCommand { get; set; }
        public ICommand BolumDeleteCommand { get; set; }

        public MasaListViewModel()
        {
            masaManager = new MasaManager();
            bolumManager = new BolumManager();

            RefreshCommand = new RelayCommand(Refresh);
            InsertCommand = new RelayCommand(obj => ExceptionHandler.Run(() => Insert(obj)));
            UpdateCommand = new RelayCommand(obj => ExceptionHandler.Run(() => Update(obj)));
            DeleteCommand = new RelayCommand(obj => ExceptionHandler.Run(() => Delete(obj)));
            OpenAdisyonCommand = new RelayCommand(OpenAdisyon);
            SelectMasaCommand = new RelayCommand(SelectMasa);
            BolumInsertCommand = new RelayCommand(obj => ExceptionHandler.Run(() => BolumInsert(obj)));
            BolumUpdateCommand = new RelayCommand(obj => ExceptionHandler.Run(() => BolumUpdate(obj)));
            BolumDeleteCommand = new RelayCommand(obj => ExceptionHandler.Run(() => BolumDelete(obj)));

            _ = LoadDataAsync();
        }

        // ── Yetki kontrolü ───────────────────────────────
        private static void MudurGerekli(string islemAdi)
        {
            if (AppSession.CurrentUser?.Rol != KullaniciRol.Mudur)
                throw new YetkiException(
                    $"'{islemAdi}' işlemi sadece Müdür tarafından yapılabilir.");
        }

        // ── Veri yükleme ─────────────────────────────────
        private async Task LoadDataAsync()
        {
            var masalar = await Task.Run(() => masaManager.GetAll());
            var bolumler = await Task.Run(() => bolumManager.GetAll());

            Items = new ObservableCollection<Masa>(masalar);

            BolumListesi = new ObservableCollection<Bolum>(bolumler);
            OnPropertyChanged(nameof(BolumListesi));

            var floorItems = bolumler
                .Select(b => new BolumFloorItem
                {
                    Id = b.Id,
                    BolumAdi = b.BolumAdi,
                    Renk = b.Renk,
                    Masalar = new ObservableCollection<Masa>(
                        masalar.Where(m => m.BolumId == b.Id))
                }).ToList();

            var atanamamislar = masalar.Where(m => m.BolumId == null).ToList();
            if (atanamamislar.Any())
            {
                floorItems.Add(new BolumFloorItem
                {
                    Id = -1,
                    BolumAdi = "Atanmamış",
                    Renk = "#757575",
                    Masalar = new ObservableCollection<Masa>(atanamamislar)
                });
            }

            Bolumler = new ObservableCollection<BolumFloorItem>(floorItems);
            OnPropertyChanged(nameof(Bolumler));

            _renkIndex = bolumler.Count % BolumRenkleri.Length;
        }

        private void Refresh(object? obj) => _ = LoadDataAsync();

        // ── Masa seç ─────────────────────────────────────
        private void SelectMasa(object? obj)
        {
            if (obj is not Masa masa) return;
            SelectedItem = masa;
            MasaAdi = masa.MasaAdi;
            SelectedBolum = BolumListesi.FirstOrDefault(b => b.Id == masa.BolumId);
            SelectedMasaInfo = $"Düzenleniyor: {masa.MasaAdi}";
        }

        // ── Adisyon aç (tüm roller) ───────────────────────
        private void OpenAdisyon(object? obj)
        {
            if (obj is not Masa masa) return;
            AppSession.SelectedMasa = masa;
            NavigationService.Navigate?.Invoke(new AdisyonView());
        }

        // ── Masa CRUD (sadece Müdür) ──────────────────────
        private void Insert(object? obj)
        {
            MudurGerekli("Masa Ekle");

            if (string.IsNullOrWhiteSpace(MasaAdi))
                throw new DogrulamaException("Masa adı boş bırakılamaz.");

            masaManager.Add(new Masa
            {
                MasaAdi = MasaAdi,
                DoluMu = false,
                BolumId = SelectedBolum?.Id
            });

            SnackbarService.Show("Masa eklendi");
            ClearMasaForm();
            _ = LoadDataAsync();
        }

        private void Update(object? obj)
        {
            MudurGerekli("Masa Güncelle");

            if (SelectedItem == null)
                throw new DogrulamaException("Güncellemek için önce bir masa seçin.");

            if (string.IsNullOrWhiteSpace(MasaAdi))
                throw new DogrulamaException("Masa adı boş bırakılamaz.");

            SelectedItem.MasaAdi = MasaAdi;
            SelectedItem.BolumId = SelectedBolum?.Id;
            masaManager.Update(SelectedItem);
            SnackbarService.Show("Masa güncellendi");
            ClearMasaForm();
            _ = LoadDataAsync();
        }

        private void Delete(object? obj)
        {
            MudurGerekli("Masa Sil");

            Masa? masa = obj as Masa ?? SelectedItem;
            if (masa == null)
                throw new DogrulamaException("Silmek için önce bir masa seçin.");

            masaManager.Delete(masa);
            SnackbarService.Show("Masa silindi");
            ClearMasaForm();
            _ = LoadDataAsync();
        }

        private void ClearMasaForm()
        {
            MasaAdi = string.Empty;
            SelectedBolum = null;
            SelectedMasaInfo = null;
            base.SelectedItem = null;
        }

        // ── Bölüm CRUD (sadece Müdür) ─────────────────────
        private void BolumInsert(object? obj)
        {
            MudurGerekli("Bölüm Ekle");

            if (string.IsNullOrWhiteSpace(BolumAdi))
                throw new DogrulamaException("Bölüm adı boş bırakılamaz.");

            var renk = BolumRenkleri[_renkIndex % BolumRenkleri.Length];
            _renkIndex++;

            bolumManager.Add(new Bolum { BolumAdi = BolumAdi, Renk = renk });
            SnackbarService.Show("Bölüm eklendi");
            BolumAdi = string.Empty;
            _ = LoadDataAsync();
        }

        private void BolumUpdate(object? obj)
        {
            MudurGerekli("Bölüm Güncelle");

            if (SelectedBolumForEdit == null)
                throw new DogrulamaException("Güncellemek için listeden bir bölüm seçin.");

            if (string.IsNullOrWhiteSpace(BolumAdi))
                throw new DogrulamaException("Bölüm adı boş bırakılamaz.");

            SelectedBolumForEdit.BolumAdi = BolumAdi;
            bolumManager.Update(SelectedBolumForEdit);
            SnackbarService.Show("Bölüm güncellendi");
            BolumAdi = string.Empty;
            SelectedBolumForEdit = null;
            _ = LoadDataAsync();
        }

        private void BolumDelete(object? obj)
        {
            MudurGerekli("Bölüm Sil");

            if (SelectedBolumForEdit == null)
                throw new DogrulamaException("Silmek için listeden bir bölüm seçin.");

            // Önce bu bölümdeki masaları bölümsüz yap
            var bolumMasalari = masaManager.GetAll()
                .Where(m => m.BolumId == SelectedBolumForEdit.Id)
                .ToList();

            foreach (var masa in bolumMasalari)
            {
                masa.BolumId = null;
                masaManager.Update(masa);
            }

            // Sonra bölümü sil
            bolumManager.Delete(SelectedBolumForEdit);
            SnackbarService.Show("Bölüm silindi, masalar 'Atanmamış' bölümüne taşındı");
            BolumAdi = string.Empty;
            SelectedBolumForEdit = null;
            _ = LoadDataAsync();
        }
    }
}