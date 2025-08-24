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

namespace CorpPortal
{
    
    public partial class Profile : UserControl
    {
        public static string UserId { get; set; }
        public static string UserName { get; set; }
        public static string UserPhone { get; set; }
        public static string UserMail { get; set; }
        public static string UserPosition { get; set; }
        public static string UserDepartment { get; set; }

        public Profile()
        {
            InitializeComponent();
        }

    }
}
