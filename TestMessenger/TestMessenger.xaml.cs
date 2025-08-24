using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CorpPortal
{
    /// <summary>
    /// Логика взаимодействия для TestMessenger.xaml
    /// </summary>
    public partial class TestMessenger: UserControl
    {

        private TcpClient _client;
        private NetworkStream _stream;


        public TestMessenger()
        {
            InitializeComponent();

            ConnectToServer();
        }

        private void ConnectToServer()
        {
            try
            {
                _client = new TcpClient("127.0.0.1", 8888);
                _stream = _client.GetStream();

                // Запуск потока для чтения сообщений от сервера
                var thread = new System.Threading.Thread(ReceiveMessages);
                thread.IsBackground = true;
                thread.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения: " + ex.Message);
            }
        }

        private void ReceiveMessages()
        {
            byte[] buffer = new byte[256];
            int bytesRead;

            while (true)
            {
                try
                {
                    // Чтение данных от сервера
                    bytesRead = _stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break; // Сервер отключился

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    // Обновление UI из другого потока
                    Dispatcher.Invoke(() => ChatBox.Items.Add(message));
                }
                catch (Exception ex)
                {
                    Dispatcher.Invoke(() => ChatBox.Items.Add("Ошибка: " + ex.Message));
                    break;
                }
            }
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Отправка сообщения на сервер
                string message = MessageBOX.Text;
                byte[] data = Encoding.UTF8.GetBytes(message);
                _stream.Write(data, 0, data.Length);

                // Очистка поля ввода
                MessageBOX.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка отправки: " + ex.Message);
            }
        }

        /*
        protected override void OnClosed(EventArgs e)
        {
            // Закрытие соединения при закрытии окна
            _stream?.Close();
            _client?.Close();
            base.OnClosed(e);
        } 
        */
    }
}
