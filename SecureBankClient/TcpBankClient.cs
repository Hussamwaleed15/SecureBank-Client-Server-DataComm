using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace SecureBankClient
{
    public class TcpBankClient : IDisposable
    {
        private TcpClient _client;
        private StreamReader _reader;
        private StreamWriter _writer;

        public void Connect(string serverIp, int port)
        {
            try
            {
                _client = new TcpClient(serverIp, port);
                NetworkStream stream = _client.GetStream();
                _reader = new StreamReader(stream, Encoding.UTF8);
                _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

                Console.WriteLine("Connected to SecureBank TCP Server.");
                
                // Read welcome messages
                Console.WriteLine(_reader.ReadLine());
                Console.WriteLine(_reader.ReadLine());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to TCP server: {ex.Message}");
            }
        }

        public void SendMessage(string message)
        {
            if (_client == null || !_client.Connected)
            {
                Console.WriteLine("Error: Not connected to server.");
                return;
            }

            try
            {
                _writer.WriteLine(message);
                string response = _reader.ReadLine();
                Console.WriteLine($"Server: {response}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error communicating with TCP server: {ex.Message}");
            }
        }

        public void Dispose()
        {
            _writer?.Dispose();
            _reader?.Dispose();
            _client?.Close();
        }
    }
}
