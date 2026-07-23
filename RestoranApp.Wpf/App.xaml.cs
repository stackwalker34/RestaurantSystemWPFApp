using RestoranApp.EntityLayer.Entities;
using RestoranApp.EntityLayer.Enums;
using RestoranApp.Wpf.Globals;
using RestoranApp.Wpf.Views;
using RestoranApp.Wpf.Views.LoginViews;
using System.Configuration;
using System.Data;
using System.Windows;

namespace RestoranApp.Wpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static Kullanici? CurrentUser
        { get; set; }

        protected override void OnStartup(
            StartupEventArgs e)
        {
            base.OnStartup(e);
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            LoginView loginView = new();

            bool? result = loginView.ShowDialog();

            if (result == true)
            {
                ShutdownMode = ShutdownMode.OnMainWindowClose;
                MainWindow mainWindow = new();

                MainWindow = mainWindow;

                mainWindow.Show();
            }
            else
            {
                Shutdown();
            }
        }


    }

}
