using System;

namespace SecureBankClient
{
    class Program
    {
        private const string ServerIp = "127.0.0.1";
        private const int TcpPort = 8000;
        private const int UdpPort = 8001;

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to SecureBank Client Application");
            
            using (TcpBankClient tcpClient = new TcpBankClient())
            {
                bool tcpConnected = false;
                UdpTickerClient udpClient = new UdpTickerClient();

                while (true)
                {
                    Console.WriteLine("\n--- Main Menu ---");
                    Console.WriteLine("1. Banking Transactions (TCP)");
                    Console.WriteLine("2. Support Chat (TCP)");
                    Console.WriteLine("3. Live Rates (UDP)");
                    Console.WriteLine("4. Exit");
                    Console.Write("Select an option (1-4): ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            if (!tcpConnected)
                            {
                                tcpClient.Connect(ServerIp, TcpPort);
                                tcpConnected = true;
                            }
                            HandleBanking(tcpClient);
                            break;
                        case "2":
                            if (!tcpConnected)
                            {
                                tcpClient.Connect(ServerIp, TcpPort);
                                tcpConnected = true;
                            }
                            HandleSupportChat(tcpClient);
                            break;
                        case "3":
                            udpClient.GetLiveRates(ServerIp, UdpPort);
                            break;
                        case "4":
                            Console.WriteLine("Exiting client. Goodbye!");
                            if (tcpConnected) tcpClient.SendMessage("exit");
                            return;
                        default:
                            Console.WriteLine("Invalid option. Please try again.");
                            break;
                    }
                }
            }
        }

        private static void HandleBanking(TcpBankClient client)
        {
            Console.WriteLine("\n--- Banking Transactions ---");
            Console.WriteLine("Commands:");
            Console.WriteLine("  DEPOSIT:amount");
            Console.WriteLine("  WITHDRAW:amount");
            Console.WriteLine("  BALANCE");
            Console.WriteLine("  Type 'back' to return to main menu");

            while (true)
            {
                Console.Write("Bank> ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input)) continue;
                if (input.ToLower() == "back") break;

                client.SendMessage(input);
            }
        }

        private static void HandleSupportChat(TcpBankClient client)
        {
            Console.WriteLine("\n--- Support Chat ---");
            Console.WriteLine("Ask about 'help', 'hours', or 'loan'.");
            Console.WriteLine("Type 'back' to return to main menu");

            while (true)
            {
                Console.Write("Chat> ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input)) continue;
                if (input.ToLower() == "back") break;

                client.SendMessage(input);
            }
        }
    }
}
