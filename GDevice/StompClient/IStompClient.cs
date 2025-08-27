using System;
using System.Collections.Generic;
using WebSocketSharp;

namespace GDevice.StompClient
{
    public interface IStompClient : IDisposable
    {
        // Events
        public event EventHandler<CloseEventArgs> OnClose;
        public event EventHandler<ErrorEventArgs> OnError;
        public event EventHandler OnOpen;

        // Methods
        void Connect(IDictionary<string, string> headers);
        void Send(object body, string destination, IDictionary<string, string> headers);
        void Subscribe<T>(string topic, IDictionary<string, string> headers, EventHandler<T> handler);
        void UnSubscribe(string subId);

        // Properties
        public StompConnectionState State { get; }
    }
}
