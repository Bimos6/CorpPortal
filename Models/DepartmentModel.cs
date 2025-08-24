using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CorpPortal.Models
{
    public class DepartmentModel : INotifyPropertyChanged
    {
        private int department_id;
        private string department_name;
        private string department_phone;

        public int Department_ID
        {
            get { return department_id; }
            set
            {
                department_id = value;
                OnPropertyChanged("Department_ID");
            }
        }
        public string Department_Name
        {
            get { return department_name; }
            set
            {
                department_name = value;
                OnPropertyChanged("Department_Name");
            }
        }
        public string Department_Phone
        {
            get { return department_phone; }
            set
            {
                department_phone = value;
                OnPropertyChanged("Department_Phone");
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
