using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using CorpPortal.Utilities;
using MahApps.Metro.Controls;

namespace CorpPortal
{
    
    public partial class Settings : UserControl
    {
        Home Home { get; set; }

        public Settings(Home home)
        {
            InitializeComponent();
            Home = home;
        }

        private void ColorBlue(object sender, RoutedEventArgs e)
        {
            ColorSaver.SaveColor("WindowColorBlue", "#5294ff", "#5294ff", Home);
        }
        private void ColorRed(object sender, RoutedEventArgs e)
        {
            ColorSaver.SaveColor("WindowColorRed", "#fd5e53", "#ff6666", Home);
        }
        private void ColorGreen(object sender, RoutedEventArgs e)
        {
            ColorSaver.SaveColor("WindowColorGreen", "#4cbb17", "#99ff99", Home);
        }
        private void ColorYellow(object sender, RoutedEventArgs e)
        {
            ColorSaver.SaveColor("WindowColorYellow", "#fbec5d", "#ffde5a", Home);
        }

        

    }
}

