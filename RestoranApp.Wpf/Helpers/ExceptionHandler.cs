using RestoranApp.DataAccessLayer.Exceptions;
using RestoranApp.Wpf.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.Wpf.Helpers
{
    public static class ExceptionHandler
    {
   
        /// Verilen aksiyonu çalıştırır ve uygulama exception'larını
        /// kullanıcıya anlaşılır biçimde gösterir.
        
        public static void Run(Action action)
        {
            try
            {
                action();
            }
            catch (YetkiException ex)
            {
                SnackbarService.Show($"⛔ Yetki Hatası: {ex.Message}");
            }
            catch (DogrulamaException ex)
            {
                SnackbarService.Show($"⚠ Doğrulama Hatası: {ex.Message}");
            }
            catch (KayitBulunamadiException ex)
            {
                SnackbarService.Show($"🔍 {ex.Message}");
            }
            catch (StokException ex)
            {
                SnackbarService.Show($"📦 Stok Hatası: {ex.Message}");
            }
            catch (RestoranAppException ex)
            {
                SnackbarService.Show($"Hata: {ex.Message}");
            }
        }

        /// Login ekranı için: exception mesajını string olarak döner.
        /// Snackbar yerine UI'da göstermek için kullanılır.
      
        public static string? RunForLogin(Action action)
        {
            try
            {
                action();
                return null; // hata yok
            }
            catch (RestoranAppException ex)
            {
                return ex.Message;
            }
        }
    }
}
