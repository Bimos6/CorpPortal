using CorpPortal.Models;
using CorpPortal.ViewModel.Commands;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace CorpPortal.ViewModel
{
    public class TasksViewModel : INotifyPropertyChanged
    {
        private TasksModel selectedTask;

        public List<TasksModel> Tasks { get; set; }

        public TasksModel SelectedTask
        {
            get { return selectedTask; }
            set
            {
                selectedTask = value;
                OnPropertyChanged("SelectedTask");
            }
        }

        public TasksViewModel()
        {
            Tasks = DBconnection.TaskView();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        public void OnPropertyChanged([CallerMemberName] string prop = "")
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
        }
    }
}
