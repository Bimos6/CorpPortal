using CorpPortal.ViewModel.Commands;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CorpPortal.ViewModels
{
    class DocumentLoaderViewModel : INotifyPropertyChanged
    {
        private string documentname;
        private string txtFilePath;

        public string DocumentName
        {
            get { return documentname; }
            set
            {
                documentname = value;
                OnPropertyChanged("DocumentName");
            }
        }
        public string TxtFilePath
        {
            get { return txtFilePath; }
            set
            {
                txtFilePath = value;
                OnPropertyChanged("TxtFilePath");
            }
        }

        void loadDocument()
        {
            if ((TxtFilePath == null || DocumentName==null) ||
                (TxtFilePath == " " || DocumentName == " ")
                )
            {
                MessageBox.Show("Заполните все поля");
            }
            else
            {
                DBconnection.LoadDocument(DocumentName, Profile.UserId, TxtFilePath);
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
                        loadDocument(); 
                    }));
            }
        }

        private RelayCommand selectFile;
        public RelayCommand SelectFile
        {
            get
            {
                return selectFile ??
                    (selectFile = new RelayCommand(obj =>
                    {
                        OpenFileDialog openFileDialog = new OpenFileDialog();
                        openFileDialog.Filter = "Все файлы (*.*)|*.*"; // Фильтр для отображения всех файлов

                        if (openFileDialog.ShowDialog() == true)
                        {
                            string filePath = openFileDialog.FileName; // Получаем путь к выбранному файлу
                            TxtFilePath = filePath; // Отображаем путь в TextBlock
                        }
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
