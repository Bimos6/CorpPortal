using ControlzEx.Theming;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using System.Windows.Media;
using System.Windows;
using System.IO;
using MahApps.Metro.Controls;

namespace CorpPortal.Utilities
{
    class LoadCookie
    {

        static string pathTheme = @"LocalSettings/Theme.txt";
        static string pathWTB = @"LocalSettings/WindowTitleBrush.txt";
        static string pathBC = @"LocalSettings/ButtonColor.txt";
        static string theme = "";
        static string WTB = "";
        static string colorButton = "";

        public static void loadCookie(MetroWindow home)
        {
            try
            {
                theme = File.ReadAllText(pathTheme);
                WTB = File.ReadAllText(pathWTB);
                colorButton = File.ReadAllText(pathBC);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка Cookie-файлов");
            }

            Application.Current.Resources["ButtonColor"] = new SolidColorBrush(ColorConvert.ConvertHexToColor(colorButton.Trim()));
            home.Style = (Style)Application.Current.Resources[theme.Trim()];
            home.WindowTitleBrush = (Brush)new BrushConverter().ConvertFromString(WTB);
        }
    }
}
