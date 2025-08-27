using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Security.Authentication;
using System.Text;
using System.Timers;
using WebSocketSharp;

namespace GDevice.StompClient
{
    public class StompWebsocketClient : IStompClient, IDisposable
    {
        // Fields
        private readonly WebSocket socket;
        private readonly StompMessageSerializer stompSerializer = new StompMessageSerializer();
        private readonly IDictionary<string, Subscriber> subscribers = new Dictionary<string, Subscriber>();

        // Events
        public event EventHandler<CloseEventArgs> OnClose;

        public event EventHandler<ErrorEventArgs> OnError;

        public event EventHandler OnOpen;

        public Timer PingTimer { get; set; } = new Timer();

        public string UserName { get; set; }

        // Methods
        public StompWebsocketClient(string url)
        {
            this.socket = new WebSocket(url, Array.Empty<string>());
            PingTimer.Interval = 10000;
            PingTimer.Elapsed += _pingTimer_Elapsed;
        }

        private void _pingTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (this.socket != null && this.socket.IsAlive)
            {
                this.socket.Send("\n");
            }
        }

        public void Connect(IDictionary<string, string> headers)
        {
            if (this.State != StompConnectionState.Closed)
            {
                throw new InvalidOperationException("The current state of the connection is not Closed.");
            }
            this.socket.OnMessage += new EventHandler<MessageEventArgs>(this.HandleMessage);
            this.socket.OnClose += new EventHandler<CloseEventArgs>(this.OnClose);
            this.socket.OnOpen += new EventHandler(this.OnOpen);
            this.socket.OnError += new EventHandler<ErrorEventArgs>(this.OnError);
            this.socket.SslConfiguration.EnabledSslProtocols = SslProtocols.Tls12;
            this.socket.Connect();
            StompMessage message = new StompMessage("CONNECT", headers);
            this.socket.Send(this.stompSerializer.Serialize(message));
            
            this.State = StompConnectionState.Open;
        }

        public void Disconnect()
        {
            this.socket.Close();
        }

        public void Dispose()
        {
            if (this.State != StompConnectionState.Open)
            {
                throw new InvalidOperationException("The current state of the connection is not Open.");
            }
            this.State = StompConnectionState.Closed;
            ((IDisposable)this.socket).Dispose();
        }

        private void HandleMessage(object sender, MessageEventArgs messageEventArgs)
        {
            if (messageEventArgs.Data == "\n")
            {
                this.socket.Send(messageEventArgs.Data);
                return;
            }
            if (messageEventArgs.Data.ToLower().Contains("user-name"))
            {
                var connectedData = this.stompSerializer.Deserialize(messageEventArgs.Data);
                if(connectedData.Headers != null && connectedData.Headers.ContainsKey("user-name"))
                {
                    UserName = connectedData.Headers["user-name"];
                }
                PingTimer.Start();
                
            }
            else
            {
                try
                {
                    StompMessage message = this.stompSerializer.Deserialize(messageEventArgs.Data);
                    if (message.Headers.Count == 0 || string.IsNullOrEmpty(message.Body)) return;
                    var isHasSubscription = message.Headers.TryGetValue("subscription", out var subscription);
                    if (isHasSubscription == false) return;
                    var isHasSubscriber = this.subscribers.TryGetValue(subscription, out var subscriber);
                    if (isHasSubscriber == false) return;
                    object bodyObject = JsonConvert.DeserializeObject(message.Body, subscriber.BodyType);
                    subscriber.BodyType.GetProperty("Headers").SetValue(bodyObject, message.Headers, null);
                    subscriber.Handler(sender, bodyObject);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("HandleMessage: "+ ex.Message);
                }
               
                
            }
        }

        public void Send(object body, string destination, IDictionary<string, string> headers)
        {
            if (this.State != StompConnectionState.Open)
            {
                throw new InvalidOperationException("The current state of the connection is not Open.");
            }
            string s = JsonConvert.SerializeObject(body);
            headers.Add("destination", destination);
            headers.Add("content-type", "application/json;charset=UTF-8");
            headers.Add("content-length", Encoding.UTF8.GetByteCount(s).ToString());
            StompMessage message = new StompMessage("SEND", s, headers);
            this.socket.Send(this.stompSerializer.Serialize(message));
        }

        public void Subscribe<T>(string topic, IDictionary<string, string> headers, EventHandler<T> handler)
        {
            if (this.State != StompConnectionState.Open)
            {
                throw new InvalidOperationException("The current state of the connection is not Open.");
            }
            headers.Add("destination", topic);
            StompMessage message = new StompMessage("SUBSCRIBE", headers);
            this.socket.Send(this.stompSerializer.Serialize(message));
            Subscriber subscriber = new Subscriber((sender, body) => handler(this, (T)body), typeof(T));
            if (headers.ContainsKey("id"))
            {
                if (!this.subscribers.ContainsKey(headers["id"]))
                {
                    this.subscribers.Add(headers["id"], subscriber);
                }
            }
        }

        public void UnSubscribe(string subId)
        {
            if (this.State != StompConnectionState.Open)
            {
                throw new InvalidOperationException("The current state of the connection is not Open.");
            }
            Dictionary<string, string> dictionary1 = new Dictionary<string, string>();
            dictionary1.Add("id", subId);
            IDictionary<string, string> headers = dictionary1;
            StompMessage message = new StompMessage("UNSUBSCRIBE", headers);
            this.socket.Send(this.stompSerializer.Serialize(message));
            if (this.subscribers.ContainsKey(subId))
            {
                this.subscribers.Remove(subId);
            }
        }

        // Properties
        public StompConnectionState State { get; set; } = StompConnectionState.Closed;
    }
}
