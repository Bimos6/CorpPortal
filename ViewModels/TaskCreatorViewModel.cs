using CorpPortal.Models;
using CorpPortal.ViewModel.Commands;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace CorpPortal.ViewModels
{
    class TaskCreatorViewModel : INotifyPropertyChanged
    {
        public List<EmployeesModel> Employee { get; set; }

        private string taskname;
        private string duedate;
        private string description;
        private int user_id;

        public string TaskName
        {
            get { return taskname; }
            set
            {
                taskname = value;
                OnPropertyChanged("TaskName");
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

        public string Description
        {
            get { return description; }
            set
            {
                description = value;
                OnPropertyChanged("Description");
            }
        }

        public int User_ID
        {
            get { return user_id; }
            set
            {
                user_id = value;
                OnPropertyChanged("User_ID");
            }
        }


        public TaskCreatorViewModel()
        {
            Employee = DBconnection.EmployeeView();
        }


        void createTask()
        {
            if(
                (TaskName==null || DueDate ==null || Description==null) ||
                (TaskName == " " || DueDate == " " || Description == " ")
                )
            {
                MessageBox.Show("Заполните все поля");
            }
            else
            {
                DBconnection.CreateTask(TaskName, DueDate, Description, "0", User_ID.ToString(), Profile.UserId);
            }
        }

        private RelayCommand addCommand;
        public RelayCommand AddCommand
        {
            get
            {
                return addCommand ??
                    (addCommand = new RelayCommand(obj =>
                    {
                        createTask();
                    }));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
