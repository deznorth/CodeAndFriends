using Spectre.Console;
using Spectre.Console.Rendering;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TerminalChat
{
    public class Client : IDisposable
    {
        private Socket _socket;

        public async Task Listen(Action<IRenderable> messageHandler)
        {
            var buffer = new byte[1024];

            try
            {
                while (true)
                {
                    int bytesRead = await _socket.ReceiveAsync(buffer, SocketFlags.None);
                    if (bytesRead == 0) // Remote closed connection
                        break;

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    messageHandler.Invoke(Message.IncomingMessage(message));
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine($"[Error] Connection lost: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                _socket.Close();
                Console.WriteLine("[Info] Client disconnected");
            }
        }

        public async Task<int> Send(string message)
        {
            byte[] data = Encoding.UTF8.GetBytes(message);
            return await _socket.SendAsync(data, SocketFlags.None);
        }

        public static async Task<Client> CreateClient(string host, int targetPort, int listenPort)
        {
            var client = new Client();

            // Get the Target's IP Address and Port to connect to
            IPHostEntry targetHostInfo = await Dns.GetHostEntryAsync(host);
            IPAddress targetIpAddress = targetHostInfo.AddressList[0];

            // Get the local IP Address
            IPHostEntry localHostInfo = await Dns.GetHostEntryAsync("localhost");
            IPAddress localIpAddress = localHostInfo.AddressList[0];

            // Create the endpoints
            IPEndPoint localEndPoint = new(localIpAddress, listenPort);
            IPEndPoint targetEndPoint = new(targetIpAddress, targetPort);

            var connectedSocket = await Task.WhenAny([
                AttemptListen(localEndPoint),
                AttemptConnect(localEndPoint, targetEndPoint)
            ]).Result;


            if (connectedSocket != null && connectedSocket.Connected)
            {
                AnsiConsole.WriteLine("Connected!");
                client._socket = connectedSocket;
            } else
            {
                AnsiConsole.WriteLine("Not Connected!");
            }

            return client;
        }

        private static async Task<Socket?> AttemptConnect(IPEndPoint localEndPoint, IPEndPoint targetEndPoint)
        {
            var socket = new Socket(
                targetEndPoint.AddressFamily,
                SocketType.Stream,
                ProtocolType.Tcp);

            var retryCount = 0;
            while (!socket.Connected && retryCount < 25)
            {
                try
                {
                    await socket.ConnectAsync(targetEndPoint);
                }
                catch (SocketException ex)
                {
                    retryCount++;
                    Thread.Sleep(1000);
                }
            }

            if (socket.Connected) return socket;
            return null;
        }

        private static async Task<Socket?> AttemptListen(IPEndPoint localEndPoint)
        {
            var socket = new Socket(
                localEndPoint.AddressFamily,
                SocketType.Stream,
                ProtocolType.Tcp);

            socket.Bind(localEndPoint);
            socket.Listen(10);
            AnsiConsole.MarkupLineInterpolated($"Listening on port [teal]{localEndPoint.Port}[/]!");

            Socket? connectedSocket = null;

            while (!connectedSocket?.Connected ?? true)
            {
                connectedSocket = await socket.AcceptAsync();
            }

            return connectedSocket;
        }

        // IDisposable stuff below
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_socket != null)
                {
                    _socket.Dispose();
                    _socket = null;
                }
            }
        }
    }
}
