using RestoranApp.BusinessLayer.Concrete;
using RestoranApp.DataAccessLayer.Exceptions;
using RestoranApp.EntityLayer.Entities;
using RestoranApp.Wpf.Commands;
using RestoranApp.Wpf.Services;
using RestoranApp.Wpf.ViewModels.Base;
using System.Collections.ObjectModel;

namespace RestoranApp.Wpf.ViewModels.KategoriViewModels
{
    public class KategoriListViewModel
        : BaseListViewModel<Kategori>
    {
        private readonly KategoriManager kategoriManager;

        private string? _kategoriAdi;

        public string? KategoriAdi
        {
            get => _kategoriAdi;
            set => SetProperty(ref _kategoriAdi, value);
        }

        public KategoriListViewModel()
        {
            kategoriManager = new KategoriManager();

            RefreshCommand = new RelayCommand(Refresh);

            InsertCommand = new RelayCommand(Insert);

            UpdateCommand = new RelayCommand(Update);

            DeleteCommand = new RelayCommand(Delete);

            LoadData();
        }

        private void LoadData()
        {
            Items = new ObservableCollection<Kategori>(
                kategoriManager.GetAll());
        }

        private void Refresh(object? obj)
        {
            LoadData();
        }

        private void Insert(object? obj)
        {
            if (string.IsNullOrWhiteSpace(KategoriAdi))
                throw new DogrulamaException("Kategori adı boş bırakılamaz.");

            Kategori kategori = new()
            {
                KategoriAdi = KategoriAdi
            };

            kategoriManager.Add(kategori);

            SnackbarService.Show("Kategori eklendi");

            LoadData();

            KategoriAdi = string.Empty;
        }

        public new Kategori? SelectedItem
        {
            get => base.SelectedItem;
            set
            {
                base.SelectedItem = value;
                if (value != null)
                    KategoriAdi = value.KategoriAdi;
            }
        }

        private void Update(object? obj)
        {
            if (SelectedItem == null)
                return;

            kategoriManager.Update(SelectedItem);

            LoadData();
        }

        private void Delete(object? obj)
        {
            if (SelectedItem == null)
                return;

            kategoriManager.Delete(SelectedItem);

            LoadData();
        }
    }
}
