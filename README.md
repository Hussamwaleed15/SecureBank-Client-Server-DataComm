# SecureBank Transaction & Support System

A comprehensive C# .NET networking project designed to synthesize the core concepts of socket programming, transport layer protocols (TCP and UDP), application layer protocols (HTTP), and multithreaded concurrent processing.

---

## 🏗️ Architecture & Protocols

The project uses three distinct network protocols to demonstrate different data transmission requirements:

1. **Connection-Oriented (TCP) - Port 8000**
   * **Usage**: Support Chatbot.
   * **Why TCP?**: TCP guarantees accurate, ordered, and reliable delivery. While the banking module was removed from the client GUI, TCP remains strictly necessary for any text-based dialogue where dropped packets would ruin the conversation flow.

2. **Connectionless (UDP) - Port 8001**
   * **Usage**: Live Exchange Rates Ticker.
   * **Why UDP?**: UDP prioritizes speed and low overhead over reliability. Because exchange rates update constantly and only require a tiny payload (`GET_RATES`), it is highly efficient to blast lightweight packets instantly rather than establishing a formal, persistent TCP handshake.

3. **Hypertext Transfer Protocol (HTTP) - Port 8080**
   * **Usage**: Web API for viewing User Transaction Logs.
   * **Why HTTP?**: Demonstrates how application-layer protocols operate on top of TCP. By implementing a custom `HttpListener`, the server allows any standard web browser (Chrome, Edge, etc.) to request and view user-specific text files using standard URL routing (e.g., `http://localhost:8080/user1`).

4. **Explicit Multithreading (Concurrency)**
   * **Usage**: Managing simultaneous connections.
   * **Why Threads?**: Modern distributed systems cannot afford to block execution while waiting on a single client. The server utilizes dedicated `Thread` objects to handle each accepted TCP connection simultaneously, alongside long-running background threads for UDP and HTTP listeners.

---

## 📁 File Structure & Explanations

### Server Application (`SecureBankServer`)
The server acts as the centralized backbone of the system.

* **`Program.cs`**
  * *Purpose*: The main entry point of the server application.
  * *How it works*: It starts the `UdpTickerServer` and `HttpServer` on separate background threads. Then, it binds a `TcpListener` to port `8000` and enters an infinite loop. Whenever a new TCP client connects, it explicitly spins up a `new Thread()` passing the connection to the `ClientHandler`.

* **`ClientHandler.cs`**
  * *Purpose*: Manages a single TCP client's session.
  * *How it works*: It assigns the client a unique identifier (`user1`, `user2`) using a thread-safe static counter. It creates a local text file for that user (`user1.txt`) initialized with `$1000`. It then parses incoming strings via a `StreamReader` for chat keywords ("help", "hours", "loan") and returns the appropriate predefined response via a `StreamWriter`. (It also contains the legacy server-side banking logic for deposits/withdrawals).

* **`UdpTickerServer.cs`**
  * *Purpose*: Listens for connectionless UDP broadcasts.
  * *How it works*: Uses a `UdpClient` to constantly listen on port `8001`. If it receives the string `GET_RATES` from any IP address, it immediately fires back a simulated byte array of currency exchange rates using the `Send` method.

* **`HttpServer.cs`**
  * *Purpose*: Acts as a lightweight web server.
  * *How it works*: Utilizes the C# `HttpListener` class to listen on `http://localhost:8080/`. It intercepts incoming web requests, parses the URL path (e.g., `/user1`), reads the corresponding `user1.txt` file from the disk, and serves the content back to the browser wrapped in HTML.

* **`ServerLogger.cs`**
  * *Purpose*: Persistent, thread-safe auditing.
  * *How it works*: Uses an object `lock` to ensure multiple threads can safely append timestamped strings to `server_log.txt` without causing file contention crashes.

### GUI Client Application (`SecureBankClientGUI`)
A modern, rich graphical user interface built with Windows Presentation Foundation (WPF) and asynchronous socket programming.

* **`MainWindow.xaml`**
  * *Purpose*: Defines the visual layout and rich aesthetics.
  * *How it works*: Uses XML-based markup to create a dark-themed window with a `TabControl`. It provides dedicated tabs and text boxes for the "Support Chat" and the "Live Rates".

* **`MainWindow.xaml.cs`**
  * *Purpose*: The code-behind logic controlling the UI behavior.
  * *How it works*: When the window initializes, it uses `async`/`await` to connect a `TcpClient` to the server without freezing the UI. When buttons are clicked, it transmits strings over the TCP or UDP sockets and awaits the server's response, appending the results to the visual text logs.

---

## 🛠️ How to Run the Project

This system requires both the Server and the Client to be running simultaneously.

### 1. Start the Server
Open a terminal (Command Prompt or PowerShell) and run the following commands:
```powershell
cd "d:\امسح\data communication\SecureBankServer"
dotnet run
```
*Wait until you see the messages indicating the TCP, UDP, and HTTP servers are listening.*

### 2. Start the GUI Client
Open a **second, separate terminal** and run the following commands:
```powershell
cd "d:\امسح\data communication\SecureBankClientGUI"
dotnet run
```
*The modern WPF application window will appear.*

### 3. Test the HTTP API
Once the server is running and a client has connected (generating `user1.txt`), open any standard web browser and navigate to:
[http://localhost:8080/user1](http://localhost:8080/user1)
