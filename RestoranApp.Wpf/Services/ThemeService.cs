using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestoranApp.Wpf.Services
{
    public static class ThemeService
    {
        public static bool IsDark { get; private set; }

        public static void ToggleTheme()
        {
            var paletteHelper =
                new PaletteHelper();

            Theme theme =
                paletteHelper.GetTheme();

            IsDark = !IsDark;

            theme.SetBaseTheme(
                IsDark
                ? BaseTheme.Dark
                : BaseTheme.Light);

            paletteHelper.SetTheme(theme);
        }
    }
}
