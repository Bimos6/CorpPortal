using CorpPortal.Models;
using CorpPortal.ViewModel.Commands;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CorpPortal.ViewModels
{
    class EmployeesCreatorViewModel : INotifyPropertyChanged
    {
        public List<DepartmentModel> Departments { get; set; }

        private string login;
        private string password;
        private string full_name;
        private string phone;
        private int department_id;
        private int role_id;

        public string Login
        {
            get { return login; }
            set
            {
                login = value;
                OnPropertyChanged("Login");
            }
        }
        public string Password
        {
            get { return password; }
            set
            {
                password = value;
                OnPropertyChanged("Password");
            }
        }
        public string Full_name
        {
            get { return full_name; }
            set
            {
                full_name = value;
                OnPropertyChanged("Full_name");
            }
        }
        public string Phone
        {
            get { return phone; }
            set
            {
                phone = value;
                OnPropertyChanged("Phone");
            }
        }
        public int Department_ID
        {
            get { return department_id; }
            set
            {
                department_id = value;
                OnPropertyChanged("Department_ID");
            }
        }
        public int Role_ID
        {
            get { return role_id; }
            set
            {
                role_id = value;
                OnPropertyChanged("Role_ID");
            }
        }


        public EmployeesCreatorViewModel()
        {
            Departments = DBconnection.Departments();
        }


        void createEmployee()
        {
            if (
                (Login == null || Password == null || Full_name == null || Phone == null) ||
                (Login == " " || Password == " " || Full_name == " " || Phone == " ")
                )
            {
                MessageBox.Show("Заполните все поля");
            }
            else
            {
                DBconnection.AddEmployee(Login, Password, Full_name, Phone, Department_ID.ToString(), (Role_ID + 1).ToString());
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
                        createEmployee();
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
