using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using System.Windows.Media;
using System.Windows;

namespace CorpPortal.Utilities
{

    internal class ColorSaver
    {
        static string pathTheme = @"LocalSettings/Theme.txt";
        static string pathWTB = @"LocalSettings/WindowTitleBrush.txt";
        static string pathBC = @"LocalSettings/ButtonColor.txt";

        public static void SaveColor(string colorTheme, string colorWTB, string colorButton, Home home)
        {
            home.Style = (Style)Application.Current.Resources[colorTheme];
            home.WindowTitleBrush = (Brush)new BrushConverter().ConvertFromString(colorWTB);
            Application.Current.Resources["ButtonColor"] = new SolidColorBrush(ColorConvert.ConvertHexToColor(colorButton));
            try
            {
                using (StreamWriter writer = new StreamWriter(new FileStream(pathTheme, FileMode.Create)))
                {
                    writer.WriteLine(colorTheme);
                }
                using (StreamWriter writer = new StreamWriter(new FileStream(pathWTB, FileMode.Create)))
                {
                    writer.WriteLine(colorWTB);
                }
                using (StreamWriter writer = new StreamWriter(new FileStream(pathBC, FileMode.Create)))
                {
                    writer.WriteLine(colorButton);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка Cookie-файлов");
            }
        }
    }
}
