using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;

namespace SecureBankServer
{
    public class HttpServer
    {
        private readonly int _port;
        private HttpListener _listener;
        private volatile bool _isRunning;

        public HttpServer(int port)
        {
            _port = port;
        }

        public void Start()
        {
            _isRunning = true;
            _listener = new HttpListener();
            _listener.Prefixes.Add($"http://localhost:{_port}/");
            
            Thread httpThread = new Thread(ListenForRequests);
            httpThread.IsBackground = true;
            httpThread.Start();
            
            ServerLogger.Log($"HTTP Protocol Server started. Listening on http://localhost:{_port}/");
        }

        public void Stop()
        {
            _isRunning = false;
            _listener?.Stop();
        }

        private void ListenForRequests()
        {
            try
            {
                _listener.Start();
            }
            catch (Exception ex)
            {
                ServerLogger.Log($"[HTTP ERROR] Failed to start HTTP Listener: {ex.Message}");
                return;
            }

            while (_isRunning)
            {
                try
                {
                    HttpListenerContext context = _listener.GetContext();
                    ProcessRequest(context);
                }
                catch (HttpListenerException)
                {
                    // Listener stopped
                }
                catch (Exception ex)
                {
                    ServerLogger.Log($"[HTTP ERROR] {ex.Message}");
                }
            }
        }

        private void ProcessRequest(HttpListenerContext context)
        {
            HttpListenerRequest request = context.Request;
            HttpListenerResponse response = context.Response;

            string path = request.Url?.LocalPath.TrimStart('/') ?? "";
            
            ServerLogger.Log($"[HTTP] Received request for: /{path}");

            string responseString = "";
            int statusCode = 200;

            if (string.IsNullOrEmpty(path))
            {
                responseString = "<html><body><h1>SecureBank HTTP API</h1><p>Please request a user file, e.g., <a href='/user1'>/user1</a></p></body></html>";
                response.ContentType = "text/html";
            }
            else
            {
                // Ensure the requested file exists in the directory
                string filePath = $"{path}.txt";
                
                if (File.Exists(filePath))
                {
                    string fileContent = File.ReadAllText(filePath);
                    responseString = $"<html><body><h1>Transaction Log for {path}</h1><pre>{fileContent}</pre></body></html>";
                    response.ContentType = "text/html";
                }
                else
                {
                    responseString = "<html><body><h2>404 - User transaction file not found.</h2></body></html>";
                    response.ContentType = "text/html";
                    statusCode = 404;
                }
            }

            byte[] buffer = Encoding.UTF8.GetBytes(responseString);
            
            response.ContentLength64 = buffer.Length;
            response.StatusCode = statusCode;
            
            try
            {
                Stream output = response.OutputStream;
                output.Write(buffer, 0, buffer.Length);
                output.Close();
                ServerLogger.Log($"[HTTP] Responded with status {statusCode}");
            }
            catch (Exception ex)
            {
                ServerLogger.Log($"[HTTP ERROR] Failed to send response: {ex.Message}");
            }
        }
    }
}
