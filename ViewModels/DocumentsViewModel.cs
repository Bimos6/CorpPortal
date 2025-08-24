using CorpPortal.Models;
using CorpPortal.Utilities;
using CorpPortal.ViewModel.Commands;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CorpPortal.ViewModels
{
    public class DocumentsViewModel : INotifyPropertyChanged
    {
        private DocumentsModel selectedItem;

        public ICommand UploadDocumentCommand { get; set; }

        public List<DocumentsModel> Documents { get; set; }

        public DocumentsModel SelectedItem
        {
            get { return selectedItem; }
            set
            {
                selectedItem = value;
                OnPropertyChanged("SelectedItem");
            }
        }

        public DocumentsViewModel()
        {
            Documents = DBconnection.DocumentView();

            UploadDocumentCommand = new RelayCommand(UploadDocument);
        }

        private void UploadDocument(object parameter)
        {
            if (parameter is DocumentsModel selectedDocument)
            {
                SaveDocument.SaveFile(selectedDocument.DocumentName, selectedDocument.Doc);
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
