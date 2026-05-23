using System;
using System.IO;

namespace SecureBankServer
{
    public static class ServerLogger
    {
        private static readonly object _lock = new object();
        private const string LogFilePath = "server_log.txt";

        public static void Log(string message)
        {
            lock (_lock)
            {
                try
                {
                    string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] {message}";
                    File.AppendAllText(LogFilePath, logEntry + Environment.NewLine);
                    Console.WriteLine(logEntry);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[LOG ERROR] Failed to write to log: {ex.Message}");
                }
            }
        }
    }
}
