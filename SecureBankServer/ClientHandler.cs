using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace SecureBankServer
{
    public class ClientHandler
    {
        private static int _globalUserCounter = 0;
        private static readonly object _counterLock = new object();

        private readonly TcpClient _tcpClient;
        private readonly string _userId;
        private readonly string _userFilePath;
        private decimal _userBalance;
        private readonly object _userLock = new object();

        public ClientHandler(TcpClient tcpClient)
        {
            _tcpClient = tcpClient;
            
            lock (_counterLock)
            {
                _globalUserCounter++;
                _userId = $"user{_globalUserCounter}";
            }

            _userFilePath = $"{_userId}.txt";
            _userBalance = 1000.00m; // Initialized with 1000$

            InitializeUserFile();
        }

        private void InitializeUserFile()
        {
            try
            {
                string initLog = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ACCOUNT CREATED. INITIAL BALANCE: ${_userBalance}\n";
                File.WriteAllText(_userFilePath, initLog);
            }
            catch (Exception ex)
            {
                ServerLogger.Log($"[SERVER ERROR] Failed to create file for {_userId}: {ex.Message}");
            }
        }

        private void LogTransaction(string transactionType, decimal amount)
        {
            try
            {
                string log = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {transactionType}: ${amount} | NEW BALANCE: ${_userBalance}\n";
                File.AppendAllText(_userFilePath, log);
            }
            catch (Exception ex)
            {
                ServerLogger.Log($"[SERVER ERROR] Failed to log transaction for {_userId}: {ex.Message}");
            }
        }

        public void HandleClient()
        {
            string clientEndpoint = _tcpClient.Client.RemoteEndPoint?.ToString() ?? "Unknown";
            ServerLogger.Log($"[TCP] Client connected: {clientEndpoint} assigned to {_userId}");

            try
            {
                using (NetworkStream stream = _tcpClient.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    writer.WriteLine($"Welcome to SecureBank! You are logged in as {_userId}.");
                    writer.WriteLine($"Your initial balance is $1000. Send requests (e.g. DEPOSIT:100, WITHDRAW:50, or chat messages).");

                    string request;
                    while ((request = reader.ReadLine()) != null)
                    {
                        if (string.IsNullOrWhiteSpace(request)) continue;

                        ServerLogger.Log($"[TCP] Received from {_userId}: {request}");
                        
                        string response = ProcessRequest(request);
                        
                        writer.WriteLine(response);
                        ServerLogger.Log($"[TCP] Sent to {_userId}: {response}");
                    }
                }
            }
            catch (Exception ex)
            {
                ServerLogger.Log($"[TCP] Error with {_userId}: {ex.Message}");
            }
            finally
            {
                _tcpClient.Close();
                ServerLogger.Log($"[TCP] {_userId} disconnected.");
            }
        }

        private string ProcessRequest(string request)
        {
            string upperRequest = request.ToUpper().Trim();

            if (upperRequest.StartsWith("DEPOSIT:"))
            {
                return HandleDeposit(upperRequest.Substring("DEPOSIT:".Length));
            }
            else if (upperRequest.StartsWith("WITHDRAW:"))
            {
                return HandleWithdraw(upperRequest.Substring("WITHDRAW:".Length));
            }
            else if (upperRequest == "BALANCE")
            {
                return HandleBalance();
            }

            return HandleSupportChat(request);
        }

        private string HandleDeposit(string amountStr)
        {
            if (decimal.TryParse(amountStr, out decimal amount) && amount > 0)
            {
                lock (_userLock)
                {
                    _userBalance += amount;
                    LogTransaction("DEPOSIT", amount);
                    return $"SUCCESS: Deposited ${amount}. New Balance: ${_userBalance}";
                }
            }
            return "ERROR: Invalid deposit amount.";
        }

        private string HandleWithdraw(string amountStr)
        {
            if (decimal.TryParse(amountStr, out decimal amount) && amount > 0)
            {
                lock (_userLock)
                {
                    if (_userBalance >= amount)
                    {
                        _userBalance -= amount;
                        LogTransaction("WITHDRAW", amount);
                        return $"SUCCESS: Withdrew ${amount}. New Balance: ${_userBalance}";
                    }
                    else
                    {
                        return "ERROR: Insufficient funds for withdrawal.";
                    }
                }
            }
            return "ERROR: Invalid withdrawal amount.";
        }

        private string HandleBalance()
        {
            lock (_userLock)
            {
                return $"Current Balance: ${_userBalance}";
            }
        }

        private string HandleSupportChat(string message)
        {
            string lowerMessage = message.ToLower();

            if (lowerMessage.Contains("help")) return "CHATBOT: I can help you with banking. Use DEPOSIT:amount or WITHDRAW:amount.";
            if (lowerMessage.Contains("hours")) return "CHATBOT: Our business hours are 9 AM to 5 PM, Monday through Friday.";
            if (lowerMessage.Contains("loan")) return "CHATBOT: We offer personal and business loans. Please visit our website to apply.";
            if (lowerMessage == "exit" || lowerMessage == "quit") return "CHATBOT: Goodbye!";
            
            return "CHATBOT: I didn't quite understand that. Please ask about 'help', 'hours', or 'loan'.";
        }
    }
}
