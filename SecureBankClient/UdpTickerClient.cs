using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace SecureBankClient
{
    public class UdpTickerClient
    {
        public void GetLiveRates(string serverIp, int port)
        {
            try
            {
                using (UdpClient udpClient = new UdpClient())
                {
                    IPEndPoint serverEndpoint = new IPEndPoint(IPAddress.Parse(serverIp), port);
                    
                    // Send connectionless request
                    byte[] requestBytes = Encoding.UTF8.GetBytes("GET_RATES");
                    udpClient.Send(requestBytes, requestBytes.Length, serverEndpoint);
                    
                    Console.WriteLine("Requested live rates via UDP...");

                    // Set timeout in case server is down
                    udpClient.Client.ReceiveTimeout = 3000;

                    // Intercept the response
                    IPEndPoint remoteEndpoint = new IPEndPoint(IPAddress.Any, 0);
                    byte[] responseBytes = udpClient.Receive(ref remoteEndpoint);
                    string response = Encoding.UTF8.GetString(responseBytes);

                    Console.WriteLine($"Live Rates: {response}");
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine($"UDP Socket Error (timeout or server unavailable): {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving live rates: {ex.Message}");
            }
        }
    }
}
