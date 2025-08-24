using System;
using System.Collections.Generic;
using System.IO.IsolatedStorage;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpPortal.Utilities
{
    internal class Credentials
    {
        public static void SaveCredentials(string username, string password)
        {
            using (IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForAssembly())
            {
                using (IsolatedStorageFileStream stream = new IsolatedStorageFileStream("credentials.txt", FileMode.Create, storage))
                using (StreamWriter writer = new StreamWriter(stream))
                {
                    writer.WriteLine(username);
                    writer.WriteLine(password);
                }
            }
        }

        public static (string username, string password) LoadCredentials()
        {
            using (IsolatedStorageFile storage = IsolatedStorageFile.GetUserStoreForAssembly())
            {
                if (storage.FileExists("credentials.txt"))
                {
                    using (IsolatedStorageFileStream stream = new IsolatedStorageFileStream("credentials.txt", FileMode.Open, storage))
                    using (StreamReader reader = new StreamReader(stream))
                    {
                        string username = reader.ReadLine();
                        string password = reader.ReadLine();
                        return (username, password);
                    }
                }
            }
            return (null, null);
        }

    }
}
