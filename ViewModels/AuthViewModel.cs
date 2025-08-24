using CorpPortal.Utilities;
using CorpPortal.ViewModel.Commands;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace CorpPortal.ViewModels
{
    class AuthViewModel : INotifyPropertyChanged
    {
        List<string> userdata = new List<string> { };

        private string login;
        private string password;
        private bool rememberbox;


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
        public bool RememberBox
        {
            get { return rememberbox; }
            set
            {
                rememberbox = value;
                OnPropertyChanged("RememberBox");
            }
        }

        public AuthViewModel()
        {
            Window_Loaded();
        }


        public Action CloseAction { get; set; }


        private RelayCommand addCommand;
        public RelayCommand AddCommand
        {
            get
            {
                return addCommand ??
                    (addCommand = new RelayCommand(obj =>
                    {
                        userdata = DBconnection.Auth(Login, Password);


                        if (userdata.Count() != 0)
                        {
                            ProfileInfo.LoadProfile(userdata);

                            string username = Login;
                            string password = Password;

                            if (RememberBox == true)
                            {
                                Credentials.SaveCredentials(username, password);
                            }
                            else
                            {
                                Credentials.SaveCredentials("", "");
                            }

                            Home mainWindow = new Home();
                            mainWindow.Show();
                            CloseAction?.Invoke();
                        }
                        else
                        {
                            MessageBox.Show("Неправильный логин или пароль!");
                        }
                    }));
            }
        }


        private void Window_Loaded()
        {
            var (username, password) = Credentials.LoadCredentials();
            if (username != null && password != null)
            {
                Login = username;
                Password = password;
                RememberBox = true;
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
