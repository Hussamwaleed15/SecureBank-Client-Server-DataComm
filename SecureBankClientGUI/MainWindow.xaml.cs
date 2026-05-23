using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace SecureBankClientGUI
{
    public partial class MainWindow : Window
    {
        private const string ServerIp = "127.0.0.1";
        private const int TcpPort = 8000;
        private const int UdpPort = 8001;

        private TcpClient _tcpClient;
        private StreamReader _reader;
        private StreamWriter _writer;
        private bool _isConnected = false;

        public MainWindow()
        {
            InitializeComponent();
            this.Closed += MainWindow_Closed;
            ConnectTcpAsync();
        }

        private async void ConnectTcpAsync()
        {
            try
            {

                ChatLog.AppendText("Connecting to SecureBank Server...\n");
                
                _tcpClient = new TcpClient();
                await _tcpClient.ConnectAsync(ServerIp, TcpPort);
                
                NetworkStream stream = _tcpClient.GetStream();
                _reader = new StreamReader(stream, Encoding.UTF8);
                _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

                _isConnected = true;

                // Read welcome messages
                string msg1 = await _reader.ReadLineAsync();
                string msg2 = await _reader.ReadLineAsync();


                ChatLog.AppendText($"{msg1}\n{msg2}\n\n");
            }
            catch (Exception ex)
            {

                ChatLog.AppendText($"Connection failed: {ex.Message}\n");
            }
        }


        private async void SendChat_Click(object sender, RoutedEventArgs e)
        {
            await SendTcpMessageAsync(ChatInput.Text, ChatLog, "Chat");
            ChatInput.Clear();
        }

        private void ChatInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendChat_Click(sender, null);
            }
        }

        private async Task SendTcpMessageAsync(string message, System.Windows.Controls.TextBox logBox, string prefix)
        {
            if (string.IsNullOrWhiteSpace(message)) return;

            if (!_isConnected || _tcpClient == null)
            {
                logBox.AppendText("Error: Not connected to server.\n");
                return;
            }

            try
            {
                logBox.AppendText($"You> {message}\n");
                
                await _writer.WriteLineAsync(message);
                string response = await _reader.ReadLineAsync();
                
                logBox.AppendText($"Server> {response}\n\n");
                logBox.ScrollToEnd();
            }
            catch (Exception ex)
            {
                logBox.AppendText($"Communication error: {ex.Message}\n");
                _isConnected = false;
            }
        }

        private async void GetRates_Click(object sender, RoutedEventArgs e)
        {
            RatesLog.Text = "Requesting live rates...";
            
            try
            {
                string response = await Task.Run(() =>
                {
                    using (UdpClient udpClient = new UdpClient())
                    {
                        IPEndPoint serverEndpoint = new IPEndPoint(IPAddress.Parse(ServerIp), UdpPort);
                        byte[] requestBytes = Encoding.UTF8.GetBytes("GET_RATES");
                        
                        udpClient.Send(requestBytes, requestBytes.Length, serverEndpoint);
                        
                        udpClient.Client.ReceiveTimeout = 3000;
                        IPEndPoint remoteEndpoint = new IPEndPoint(IPAddress.Any, 0);
                        
                        byte[] responseBytes = udpClient.Receive(ref remoteEndpoint);
                        return Encoding.UTF8.GetString(responseBytes);
                    }
                });

                RatesLog.Text = response.Replace(" | ", "\n");
            }
            catch (Exception ex)
            {
                RatesLog.Text = $"Failed to get rates: {ex.Message}";
            }
        }

        private void MainWindow_Closed(object sender, EventArgs e)
        {
            if (_isConnected)
            {
                try { _writer?.WriteLine("exit"); } catch { }
            }
            _writer?.Dispose();
            _reader?.Dispose();
            _tcpClient?.Close();
        }
    }
}