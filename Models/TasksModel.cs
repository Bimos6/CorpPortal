using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CorpPortal.Models
{
    public class TasksModel : INotifyPropertyChanged
    {
        private string status;
        private int taskid;
        private string taskname;
        private string duedate;
        private string author;
        private string description;


        public int TaskId 
        {
            get { return taskid; }
            set 
            { 
                taskid = value;
                OnPropertyChanged("TaskId");
            }
        }
        public string TaskName
        {
            get
            {
                return taskname;
            }
            set
            {
                taskname = value;
                OnPropertyChanged("TaskName");
            }
        }
        public string Status
        {
            get
            {
                return status == "True" ? "Выполнено" : "Не выполнено";
            }
            set 
            { 
                status = value;
                OnPropertyChanged("Status");
            }
        }
        public string DueDate
        {
            get { return duedate; }
            set
            {
                duedate = value;
                OnPropertyChanged("DueDate");
            }
        }
        public string Author
        {
            get { return author; }
            set
            {
                author = value;
                OnPropertyChanged("Author");
            }
        }
        public string Description
        {
            get { return description; }
            set
            {
                description = value;
                OnPropertyChanged("Description");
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
