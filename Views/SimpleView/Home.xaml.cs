using ControlzEx.Theming;
using CorpPortal.Utilities;
using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CorpPortal
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class Home : MetroWindow
    {

        public Home()
        {
            InitializeComponent();
            LoadCookie.loadCookie(this);
        }

        private void TasksMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new TasksView();
        }

        private void DocumentsMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new DocumentsView();
        }

        private void EmployeesMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new EmployeesView();
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new Profile();
        }

        private void Messenger_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new Messenger();
            // MainContent.Content = new TestMessenger();
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new Settings(this);
        }

        private void Design_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new Design();
        }

        private void CreateTask_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new CreateTask();
        }

        private void DownloadDocument_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new LoadDocument();
        }

        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = new AddEmployee();
        }

        
    }
}
