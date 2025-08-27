using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Diagnostics;
using System.IO.Compression;
using System.IO;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using Websocket.Client.Models;
using Websocket.Client;
using GEntrance.Utils;

namespace GEntrance.Connection
{
    public class VisionClient
    {
        private static readonly log4net.ILog _log = Functions.GetLogger("VisionClient");
        public delegate void EventOnReceiveVisionData(string text);

        public event EventOnReceiveVisionData OnReceiveVisionData;



        private Uri _websocketUrl = new(App.VisionBaseUrl);
        private IWebsocketClient _client;
        private readonly Timer _pingTimer = new();
        public bool IsConnected { get; set; }

        public VisionClient()
        {
            _pingTimer.Interval = 5000;
            _pingTimer.Elapsed += PingTimerOnElapsed;
            InitializeWebSocketClient();
        }

        private void PingTimerOnElapsed(object sender, ElapsedEventArgs e)
        {
            Send("ping");
        }

        public void InitializeWebSocketClient()
        {
            var factory = new Func<ClientWebSocket>(() =>
            {
                var clientWebSocket = new ClientWebSocket
                {
                    Options =
                    {
                        KeepAliveInterval = TimeSpan.FromSeconds(30000),
                        // Proxy = ...
                        // ClientCertificates = ...
                    }
                };
                //client.Options.SetRequestHeader("Origin", "xxx");
                return clientWebSocket;
            });
            Task.Run(() =>
            {
                try
                {
                    _client = new WebsocketClient(_websocketUrl, factory);
                    _client.Name = "VISION";
                    _client.ReconnectTimeout = TimeSpan.FromSeconds(30);
                    _client.ErrorReconnectTimeout = TimeSpan.FromSeconds(30);
                    _client.ReconnectionHappened.Subscribe(OnReconnectionHappened);
                    _client.DisconnectionHappened.Subscribe(OnDisconnectionHappened);

                    // xử lý data nhận về từ WS
                    _client.MessageReceived.Subscribe(OnReceivedMessageEx);

                    _client.Start().Wait();
                }
                catch (Exception e)
                {
                    Trace.WriteLine(e);
                }
            }
            );
        }

        /// <summary>
        /// Xử lý sự kiện khi kết nối thành công với Vision
        /// </summary>
        /// <param name="obj"></param>
        private void OnReconnectionHappened(ReconnectionInfo obj)
        {
            _pingTimer.Start();
            IsConnected = true;
            _log.Info("====================================");
            _log.Info("              VISION CONNECTED              ");
            _log.Info("====================================");
        }

        /// <summary>
        /// Xử lý sự kiện khi mất kết nối với Vision
        /// </summary>
        /// <param name="obj"></param>
        private void OnDisconnectionHappened(DisconnectionInfo obj)
        {
            _pingTimer.Stop();
            IsConnected = false;
            _log.Info("====================================");
            _log.Info($"              VISION DISCONNECTED              {obj.CloseStatusDescription}");
            _log.Info("====================================");
        }

        private async void OnReceivedMessageEx(ResponseMessage msg)
        {
            var msgType = msg.MessageType;
            if (msgType == WebSocketMessageType.Binary)
            {
                Trace.WriteLine(msg.Binary);
            }
            else if (msgType == WebSocketMessageType.Text)
            {
                if (msg.Text == "pong")
                    return;
                if (string.IsNullOrEmpty(msg.Text))
                    return;
                OnReceiveVisionData?.Invoke(msg.Text);
            }
        }

        public void Send(string message)
        {
            if (_client == null || _client.IsRunning == false) return;
            _client.Send(message);
        }

    }
}
