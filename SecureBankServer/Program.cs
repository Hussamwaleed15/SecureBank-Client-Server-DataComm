using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace SecureBankServer
{
    class Program
    {
        private const int TcpPort = 8000;
        private const int UdpPort = 8001;
        private const int HttpPort = 8080;

        static void Main(string[] args)
        {
            ServerLogger.Log("Initializing SecureBank Server...");

            // 1. Initialize and start the UDP Ticker Server on a background thread
            UdpTickerServer udpServer = new UdpTickerServer(UdpPort);
            udpServer.Start();

            // 2. Initialize and start the HTTP Server for transaction viewing
            HttpServer httpServer = new HttpServer(HttpPort);
            httpServer.Start();

            // 2. Initialize the Primary TCP Socket to listen for incoming client connections
            TcpListener tcpListener = null;
            try
            {
                tcpListener = new TcpListener(IPAddress.Any, TcpPort);
                tcpListener.Start();
                ServerLogger.Log($"TCP Server started. Listening on port {TcpPort}...");

                // 3. Infinite loop that accepts TCP connections and invokes a new thread
                while (true)
                {
                    TcpClient client = tcpListener.AcceptTcpClient();
                    ServerLogger.Log("New TCP connection accepted.");

                    // Delegate the client session to a distinct Thread (Threaded Sockets requirement)
                    ClientHandler handler = new ClientHandler(client);
                    Thread clientThread = new Thread(handler.HandleClient);
                    clientThread.IsBackground = true;
                    clientThread.Start();
                }
            }
            catch (Exception ex)
            {
                ServerLogger.Log($"[SERVER ERROR] {ex.Message}");
            }
            finally
            {
                tcpListener?.Stop();
                udpServer.Stop();
                httpServer.Stop();
                ServerLogger.Log("Server shut down.");
            }
        }
    }
}
