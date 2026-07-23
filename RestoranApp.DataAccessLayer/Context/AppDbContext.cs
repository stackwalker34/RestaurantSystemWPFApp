using Microsoft.EntityFrameworkCore;
using RestoranApp.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.DataAccessLayer.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<Masa> Masalar { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Adisyon> Adisyonlar { get; set; }
        public DbSet<AdisyonDetay> AdisyonDetaylar { get; set; }
        public DbSet<Bolum> Bolumler { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            optionsBuilder.UseSqlServer("Server=(LocalDB)\\MSSQLLocalDB; Database=RestoranAppDb; Trusted_Connection=True;");
        }
    }
}
