using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using Fleck;

namespace GEntrance.Connection
{
    public class TcpServer
    {
        private WebSocketServer WebSocketServer { get; set; }

        public delegate void EventReceivedMessage(TcpClient tcpClient, string message);
        public event EventReceivedMessage MessageReceived;

        public TcpServer()
        {
            Task.Run(() =>
            {
                WebSocketServer = new WebSocketServer($"ws://{IPAddress.Any}:5001");
                WebSocketServer.Start(socket =>
                {
                    socket.OnOpen = () => HandleWsOpen(socket);
                    socket.OnMessage = message => MessageMiddleWare(socket, message);
                    socket.OnClose = () => HandleWsClose(socket);
                    socket.OnError = (e) => HandleWsError(e);
                });
            });
        }

        private void HandleWsError(Exception ex)
        {
            Trace.WriteLine(ex);
        }

        private void HandleWsOpen(IWebSocketConnection socket)
        {
            Trace.WriteLine("HandleWsOpen");
        }
        private void HandleWsClose(IWebSocketConnection socket)
        {
            Trace.WriteLine("HandleWsClose");
        }

        private void MessageMiddleWare(IWebSocketConnection socket, string message)
        {
            if (message != "ping" && message != "pong")
            {
                Trace.WriteLine("Receive Message");
            }
        }


        private void HandleClientComm(object client)
        {
            if (!(client is TcpClient tcpClient)) return;
            try
            {
                byte[] data;
                var clientStream = tcpClient.GetStream();
                if (tcpClient.ReceiveBufferSize > 0)
                {
                    data = new byte[tcpClient.ReceiveBufferSize];
                    clientStream.Read(data, 0, tcpClient.ReceiveBufferSize);
                    var messageString = Encoding.ASCII.GetString(data);
                }
            }
            catch (Exception e)
            {
                Trace.WriteLine(e);
            }
            
            using (var ms = new MemoryStream())
            {
                
                // MessageReceived?.Invoke(tcpClient, messageString);
            }
        }

    }
}
