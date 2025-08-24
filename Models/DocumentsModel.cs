using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CorpPortal.Models
{
    public class DocumentsModel : INotifyPropertyChanged
    {
        private string documentname;
        private string creationdate;
        private string author;
        private byte[] doc;

        public string DocumentName
        {
            get { return documentname; }
            set
            {
                documentname = value;
                OnPropertyChanged("DocumentName");
            }
        }
        public string CreationDate
        {
            get { return creationdate; }
            set
            {
                creationdate = value;
                OnPropertyChanged("CreationDate");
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
        public byte[] Doc
        {
            get { return doc; }
            set
            {
                doc = value;
                OnPropertyChanged("Doc");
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
