using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace GBarrier.Connection
{
    public class Server
    {
        private TcpListener tcpListener;

        private Thread listenThread;

        public string Rx_Data;

        public event EventHandler Received;

        public Server()
        {
            this.tcpListener = new TcpListener(IPAddress.Any, 5000);
            this.listenThread = new Thread(new ThreadStart(ListenForClients));
            listenThread.IsBackground = true;
            this.listenThread.Start();
        }

        private void ListenForClients()
        {
            this.tcpListener.Start();

            while (true)
            {
                TcpClient client = this.tcpListener.AcceptTcpClient();
                Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClientComm));
                clientThread.Start(client);

            }
        }

        protected virtual void IsDataReceived(EventArgs e)
        {
            if (Received != null)
                Received(this, e);
        }

        private void HandleClientComm(object client)
        {
            TcpClient tcpClient = (TcpClient)client;
            NetworkStream clientStream = tcpClient.GetStream();

            byte[] data = new byte[1024];
            using (MemoryStream ms = new MemoryStream())
            {

                int numBytesRead;
                while ((numBytesRead = clientStream.Read(data, 0, data.Length)) > 0)
                {
                    ms.Write(data, 0, numBytesRead);
                }
                Rx_Data = Encoding.ASCII.GetString(ms.ToArray(), 0, (int)ms.Length);
                IsDataReceived(EventArgs.Empty);
            }
        }
    }
}
