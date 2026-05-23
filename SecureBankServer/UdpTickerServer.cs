using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace SecureBankServer
{
    public class UdpTickerServer
    {
        private readonly int _port;
        private volatile bool _isRunning;

        public UdpTickerServer(int port)
        {
            _port = port;
        }

        public void Start()
        {
            _isRunning = true;
            Thread tickerThread = new Thread(ListenForRequests);
            tickerThread.IsBackground = true;
            tickerThread.Start();
            ServerLogger.Log($"UDP Ticker Server started on port {_port}.");
        }

        public void Stop()
        {
            _isRunning = false;
        }

        private void ListenForRequests()
        {
            using (UdpClient udpClient = new UdpClient(_port))
            {
                IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

                while (_isRunning)
                {
                    try
                    {
                        // Receive request
                        byte[] receiveBytes = udpClient.Receive(ref remoteEndPoint);
                        string request = Encoding.UTF8.GetString(receiveBytes);

                        if (request.Trim().ToUpper() == "GET_RATES")
                        {
                            ServerLogger.Log($"Received UDP GET_RATES from {remoteEndPoint}");
                            
                            // Simulate exchange rates
                            string responseData = "USD to EUR: 0.92 | USD to GBP: 0.79 | USD to JPY: 150.23";
                            byte[] sendBytes = Encoding.UTF8.GetBytes(responseData);
                            
                            // Send response without connection state overhead
                            udpClient.Send(sendBytes, sendBytes.Length, remoteEndPoint);
                            ServerLogger.Log($"Sent UDP exchange rates to {remoteEndPoint}");
                        }
                    }
                    catch (SocketException ex)
                    {
                        ServerLogger.Log($"UDP Socket Exception: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        ServerLogger.Log($"UDP Exception: {ex.Message}");
                    }
                }
            }
        }
    }
}
