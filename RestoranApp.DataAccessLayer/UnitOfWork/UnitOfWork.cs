using RestoranApp.DataAccessLayer.Context;
using RestoranApp.DataAccessLayer.Repositories.Abstract;
using RestoranApp.DataAccessLayer.Repositories.Concrete;
using RestoranApp.EntityLayer.Entities;

namespace RestoranApp.DataAccessLayer.UnitOfWork
{
    public class UnitOfWork
    {
        private readonly AppDbContext context;

        public UnitOfWork()
        {
            context = new AppDbContext();
        }

        public Repository<Bolum> BolumRepository => new(context);

        private IKullaniciRepository? _LoginkullaniciRepository;

        public IKullaniciRepository LoginKullaniciRepository
        {
            get
            {
                if (_LoginkullaniciRepository == null)
                {
                    _LoginkullaniciRepository =
                        new KullaniciRepository(context);
                }

                return _LoginkullaniciRepository;
            }
        }

        private IRepository<Kategori>? _kategoriRepository;
        public IRepository<Kategori> KategoriRepository
        {
            get
            {
                if (_kategoriRepository == null)
                    _kategoriRepository = new Repository<Kategori>(context);
                return _kategoriRepository;
            }
        }

        private IUrunRepository? _urunRepository;
        public IUrunRepository UrunRepository
        {
            get
            {
                if (_urunRepository == null)
                    _urunRepository = new UrunRepository(context);

                return _urunRepository;
            }
        }

        private IRepository<Masa>? _masaRepository;
        public IRepository<Masa> MasaRepository
        {
            get
            {
                if (_masaRepository == null)
                    _masaRepository = new Repository<Masa>(context);

                return _masaRepository;
            }
        }

        private IRepository<Kullanici>? _kullaniciRepository;
        public IRepository<Kullanici> KullaniciRepository
        {
            get
            {
                if (_kullaniciRepository == null)
                    _kullaniciRepository = new Repository<Kullanici>(context);

                return _kullaniciRepository;
            }
        }

        private IAdisyonRepository? _adisyonRepository;
        public IAdisyonRepository AdisyonRepository
        {
            get
            {
                if (_adisyonRepository == null)
                    _adisyonRepository = new AdisyonRepository(context);

                return _adisyonRepository;
            }
        }

        private IRepository<AdisyonDetay>? _adisyonDetayRepository;
        public IRepository<AdisyonDetay> AdisyonDetayRepository
        {
            get
            {
                if (_adisyonDetayRepository == null)
                    _adisyonDetayRepository = new Repository<AdisyonDetay>(context);

                return _adisyonDetayRepository;
            }
        }


        public int SaveChanges()
        {
            return context.SaveChanges();
        }
    }
}
