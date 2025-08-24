using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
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
using System.IO.IsolatedStorage;
using System.IO;
using System.Web.UI;
using CorpPortal.Utilities;
using System.Web.UI.WebControls;
using CorpPortal.ViewModels;

namespace CorpPortal
{
    public partial class MainWindow : MetroWindow
    {

        public MainWindow()
        {
            InitializeComponent();

            LoadCookie.loadCookie(this);
            CloseWindow();
        }

        void CloseWindow()
        {
            var viewModel = new AuthViewModel();
            viewModel.CloseAction = () => this.Close();
            DataContext = viewModel;
        }

    }
}
